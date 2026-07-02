using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using PrintingHouseBLL.Services;
using PrintingHouseBLL.ViewModels;
using PrintingHouseDAL.Data.UnitOfWork;
using PrintingHouseDAL.Entity;
using System.Linq;

namespace PrintingHousePL.Controllers
{
    [Authorize]
    public class PurchaseInvoiceController : Controller
    {
        private readonly IPurchaseInvoiceService _service;
        private readonly IUnitOfWork _uow;

        public PurchaseInvoiceController(IPurchaseInvoiceService service, IUnitOfWork uow)
        {
            _service = service;
            _uow = uow;
        }

        public IActionResult Index(string? q)
        {
            var list = _service.GetAll();
            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim().ToLower();

                list = list.Where(x =>
                    (!string.IsNullOrEmpty(x.InvoiceNumber) &&
                     x.InvoiceNumber.ToLower().Contains(q))
                    ||
                    (!string.IsNullOrEmpty(x.SupplierName) &&
                     x.SupplierName.ToLower().Contains(q))
                    ||
                    (!string.IsNullOrEmpty(x.Notes) &&
                     x.Notes.ToLower().Contains(q))
                ).ToList();
            }

            ViewBag.Q = q;
            return View(list);
        }

        public IActionResult Details(int id)
        {
            var vm = _service.GetById(id);
            if (vm is null) return NotFound();
            return View(vm);
        }

        public IActionResult Create()
        {
            PopulateSelects();
            return View(new CreatePurchaseInvoiceViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CreatePurchaseInvoiceViewModel vm)
        {
            // InvoiceNumber is generated server-side; remove any ModelState entries that mention it
            var keysToRemove = ModelState.Keys.Where(k => string.Equals(k, "InvoiceNumber", System.StringComparison.OrdinalIgnoreCase)
                                                          || k.EndsWith(".InvoiceNumber", System.StringComparison.OrdinalIgnoreCase)).ToList();
            foreach (var k in keysToRemove) ModelState.Remove(k);
            // If model binding didn't bind lines (client-side JS), try to parse them from the form as a fallback
            if ((vm.Items == null || vm.Items.Count == 0) && Request.HasFormContentType)
            {
                try
                {
                    var form = Request.Form;
                    // collect keys like Lines[0].Description
                    var lineDict = new Dictionary<int, Dictionary<string, string>>();
                    foreach (var key in form.Keys)
                    {
                        if (!key.StartsWith("Items[")) continue;
                        var rest = key.Substring("Items[".Length);
                        var endIdx = rest.IndexOf(']');
                        if (endIdx <= 0) continue;
                        if (!int.TryParse(rest.Substring(0, endIdx), out var idx)) continue;
                        var prop = rest.Substring(endIdx + 2); // skip ].
                        if (!lineDict.TryGetValue(idx, out var map)) { map = new Dictionary<string, string>(); lineDict[idx] = map; }
                        map[prop] = form[key];
                    }

                    if (lineDict.Any())
                    {
                        vm.Items = lineDict.OrderBy(k => k.Key).Select(k =>
                        {
                            var map = k.Value;

                            decimal.TryParse(map.GetValueOrDefault("Quantity"), out var qty);
                            decimal.TryParse(map.GetValueOrDefault("UnitPrice"), out var price);

                            return new PurchaseInvoiceItemViewModel
                            {
                                Description = map.GetValueOrDefault("Description"),
                                Quantity = qty,
                                UnitPrice = price,
                                Total = qty * price
                            };
                        }).ToList();

                        // IMPORTANT
                        ModelState.Clear();
                        TryValidateModel(vm);
                    }
                }
                catch { /* ignore fallback parsing errors */ }
            }

            if (!ModelState.IsValid)
            {
                // collect model state errors for easier debugging
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                if (errors.Any())
                {
                    TempData["ErrorMessage"] = string.Join(" | ", errors);
                }

                PopulateSelects();
                return View(vm);
            }

            try
            {
                foreach (var item in vm.Items)
                {
                    item.Total = item.Quantity * item.UnitPrice;
                }
                _service.Create(vm);
                TempData["SuccessMessage"] = "تم حفظ الفاتورة بنجاح";
                return RedirectToAction(nameof(Index));
            }
            catch (System.Exception ex)
            {
                // Surface exception message so developer can see reason in UI (remove or secure in production)
                TempData["ErrorMessage"] = "حصل خطأ أثناء حفظ الفاتورة. " + ex.Message;
                PopulateSelects();
                return View(vm);
            }
        }

        public IActionResult Edit(int id)
        {
            var existing = _service.GetById(id);
            if (existing is null) return NotFound();
            var vm = new CreatePurchaseInvoiceViewModel
            {
                Id = existing.Id,
                InvoiceNumber = existing.InvoiceNumber,
                WorkOrderId = existing.WorkOrderId,
                SupplierId = existing.SupplierId,
                InvoiceDate = existing.InvoiceDate,
                InvoiceTypeId = existing.InvoiceTypeId,
                Notes = existing.Notes,
                // Lines will be populated below from repository to ensure values are accurate
            };

            // load lines explicitly from repository and map
            var items = _uow.GetRepository<PurchaseInvoiceItem>().GetAll()
                        .Where(l => l.PurchaseInvoiceId == id)
                        .Select(l => new PrintingHouseBLL.ViewModels.PurchaseInvoiceItemViewModel
                        {
                            Id = l.Id,
                            Description = l.Description,
                            Quantity = l.Quantity,
                            UnitPrice = l.UnitPrice,
                            Total = l.Total
                        }).ToList();

            vm.Items = items;

            PopulateSelects();
            ViewBag.IsEdit = true;
            return View("Create", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, CreatePurchaseInvoiceViewModel vm)
        {
            // InvoiceNumber is generated server-side; ensure it's not required by model validation
            var keysToRemove = ModelState.Keys.Where(k => string.Equals(k, "InvoiceNumber", System.StringComparison.OrdinalIgnoreCase)
                                                          || k.EndsWith(".InvoiceNumber", System.StringComparison.OrdinalIgnoreCase)).ToList();
            foreach (var k in keysToRemove) ModelState.Remove(k);

            if (!ModelState.IsValid)
            {
                PopulateSelects();
                ViewBag.IsEdit = true;
                return View("Create", vm);
            }

            _service.Update(id, vm);
            TempData["SuccessMessage"] = "تم تعديل الفاتورة";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var vm = _service.GetById(id);
            if (vm is null) return NotFound();
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                var repo = _uow.GetRepository<PurchaseInvoice>();
                var ent = repo.GetById(id);
                if (ent is null)
                {
                    TempData["ErrorMessage"] = "الفاتورة غير موجودة";
                    return RedirectToAction(nameof(Index));
                }

                repo.Delete(ent);
                _uow.Complete();
                TempData["SuccessMessage"] = "تم حذف الفاتورة";
            }
            catch (System.Exception ex)
            {
                // log in future; show message for now
                TempData["ErrorMessage"] = "حدث خطأ أثناء الحذف: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        private void PopulateSelects()
        {
            var vendors = _uow.GetRepository<Vendor>().GetAll().Select(v => new SelectListItem(v.Name, v.Id.ToString())).ToList();
            ViewBag.Vendors = vendors;

            var invoiceTypes = _uow.GetRepository<InvoiceType>().GetAll().Select(x => new SelectListItem(x.Name, x.Id.ToString())).ToList();
            ViewBag.InvoiceTypes = invoiceTypes;

            var serviceTypes = _uow.GetRepository<ServiceType>().GetAll().Select(x => new SelectListItem(x.Name, x.Id.ToString())).ToList();
           ViewBag.serviceTypes = serviceTypes;
            ViewBag.WorkOrders = _uow.GetRepository<WorkOrder>()
                .GetAll()
                .Select(x => new SelectListItem{Value = x.Id.ToString(),Text = $"{x.WorkOrderNumber} - {x.Title}"}).ToList();
            
        }
    }
}
