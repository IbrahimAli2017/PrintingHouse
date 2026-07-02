using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using PrintingHouseBLL.Services;
using PrintingHouseBLL.ViewModels;
using PrintingHouseDAL.Data.UnitOfWork;
using PrintingHouseDAL.Entity;

namespace PrintingHousePL.Controllers
{
    [Authorize]
    public class SalesInvoiceController : Controller
    {
        private readonly ISalesInvoiceService _service;
        private readonly IUnitOfWork _uow;

        public SalesInvoiceController(
            ISalesInvoiceService service,
            IUnitOfWork uow)
        {
            _service = service;
            _uow = uow;
        }

        public IActionResult Index(string q)
        {
            var list = _service.GetAll();

            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.ToLower();

                list = list.Where(x =>
                    x.InvoiceNumber.ToLower().Contains(q)
                    ||
                    x.CustomerName.ToLower().Contains(q)
                ).ToList();
            }

            ViewBag.SearchQuery = q;

            return View(list);
        }

        public IActionResult Details(int id)
        {
            var vm = _service.GetById(id);

            if (vm == null)
                return NotFound();

            return View(vm);
        }

        public IActionResult Create()
        {
            PopulateDropdowns();

            return View(new CreateSalesInvoiceViewModel
            {
                InvoiceDate = DateTime.Today
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CreateSalesInvoiceViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                PopulateDropdowns();
                return View(vm);
            }

            try
            {
                _service.Create(vm);

                TempData["SuccessMessage"] =
                    "تم إنشاء فاتورة البيع بنجاح";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;

                PopulateDropdowns();

                return View(vm);
            }
        }

        public IActionResult Edit(int id)
        {
            var invoice = _service.GetById(id);

            if (invoice == null)
                return NotFound();

            var vm = new CreateSalesInvoiceViewModel
            {
                Id = invoice.Id,
                InvoiceNumber = invoice.InvoiceNumber,
                InvoiceDate = invoice.InvoiceDate,
                CustomerId = invoice.CustomerId,
                Notes = invoice.Notes,

                Items = invoice.Items
                    .Select(x => new CreateSalesInvoiceItemViewModel
                    {
                        Id = x.Id,
                        WorkOrderId = x.WorkOrderId,
                        Description = x.Description,
                        Quantity = x.Quantity,
                        UnitPrice = x.UnitPrice
                    })
                    .ToList()
            };

            PopulateDropdowns();

            ViewBag.IsEdit = true;

            return View("Create", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(CreateSalesInvoiceViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                PopulateDropdowns();
                ViewBag.IsEdit = true;
                return View("Create", vm);
            }

            try
            {
                _service.Update(vm);

                TempData["SuccessMessage"] =
                    "تم تعديل فاتورة البيع بنجاح";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;

                PopulateDropdowns();

                ViewBag.IsEdit = true;

                return View("Create", vm);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                _service.Delete(id);

                TempData["SuccessMessage"] =
                    "تم حذف فاتورة البيع بنجاح";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] =
                    ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        private void PopulateDropdowns()
        {
            ViewBag.Customers =
                _uow.GetRepository<Client>()
                .GetAll()
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.Name
                })
                .ToList();

            ViewBag.WorkOrders =
                _uow.GetRepository<WorkOrder>()
                .GetAll()
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.WorkOrderNumber
                })
                .ToList();
        }
    }
}