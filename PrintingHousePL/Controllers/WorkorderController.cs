using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PrintingHouseBLL.Services;
using PrintingHouseBLL.ViewModels;
using PrintingHouseBLL.ViewModels.Stock;
using PrintingHouseDAL.Data.UnitOfWork;
using PrintingHouseDAL.Entity;
using PrintingHouseDAL.Entity.Stock;
using PrintingHouseDAL.Enum;
using System.Linq;

namespace PrintingHousePL.Controllers
{
    public class WorkorderController : Controller
    {
        private readonly IWorkorderService _service;
        private readonly IUnitOfWork _uow;

        public WorkorderController(IWorkorderService service, IUnitOfWork uow)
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
                    (!string.IsNullOrEmpty(x.WorkOrderNumber) &&
                     x.WorkOrderNumber.ToLower().Contains(q))
                    ||
                    (!string.IsNullOrEmpty(x.CustomerName) &&
                     x.CustomerName.ToLower().Contains(q))
                    ||
                    (!string.IsNullOrEmpty(x.Notes) &&
                     x.Notes.ToLower().Contains(q))
                ).ToList();
            }

            ViewBag.Q = q;
            return View(list);
        }

       

        public IActionResult Create()
        {
            PopulateSelects();
            return View(new CreateWorkorderViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CreateWorkorderViewModel vm)
        {

            try
            {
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
            var vm = new CreateWorkorderViewModel
            {
                Id = existing.Id,
                WorkOrderNumber = existing.WorkOrderNumber,
                CustomerId = existing.CustomerId,
                Description = existing.Description,
                DueDate = existing.DueDate,
                Quantity = existing.Quantity,
                Title = existing.Title,
                WorkOrderDate = existing.WorkOrderDate,
                Notes = existing.Notes,
                Status = existing.Status,
                // Lines will be populated below from repository to ensure values are accurate
            };

            PopulateSelects();
            ViewBag.IsEdit = true;
            return View("Create", vm);
        }

        private void PopulateSelects()
        {
            ViewBag.Customers = _uow
       .GetRepository<Client>()
       .GetAll()
       .Select(x => new SelectListItem
       {
           Value = x.Id.ToString(),
           Text = x.Name
       })
       .ToList();
        }
        public IActionResult Details(int id)
        {
            var workOrder = _service.GetById(id);

            if (workOrder == null)
                return NotFound();

            var invoices = _uow
                .GetRepository<PurchaseInvoice>()
                .GetAll()
                .Where(x => x.WorkOrderId == id)
                .ToList();

            var stockTransactions = _uow
                .GetRepository<StockTransaction>()
                .GetAll()
                .Where(x => x.WorkOrderId == id)
                .ToList();

            var items = _uow
                .GetRepository<StockItem>()
                .GetAll()
                .ToDictionary(x => x.Id);

            var invoiceVm = invoices.Select(x => new PurchaseInvoiceViewModel
            {
                Id = x.Id,
                InvoiceNumber = x.InvoiceNumber,
                InvoiceDate = x.InvoiceDate,
                TotalAmount = x.TotalAmount,
                Notes = x.Notes
            }).ToList();
            var salesItems = _uow.GetRepository<SalesInvoiceItem>().GetAll().Where(x => x.WorkOrderId == id).ToList();


            var transactionVm = stockTransactions
                .Select(x => new StockTransactionViewModel
                {
                    Id = x.Id,
                    TransactionDate = x.TransactionDate,

                    ItemName = items.ContainsKey(x.ItemId)
                        ? items[x.ItemId].Name
                        : "",

                    Type = x.Type,

                    QuantityIn = x.QuantityIn,
                    QuantityOut = x.QuantityOut,

                    UnitCost = x.UnitCost,

                    ReferenceNo = x.ReferenceNo,

                    Notes = x.Notes
                })
                .ToList();

            decimal purchaseCost =
                invoices.Sum(x => x.TotalAmount);

            decimal materialCost = stockTransactions.Sum(x =>
            {
                if (x.Type == StockTransactionType.WorkOrderIssue)
                    return x.QuantityOut * x.UnitCost;

                if (x.Type == StockTransactionType.WorkOrderReturn)
                    return -(x.QuantityIn * x.UnitCost);

                return 0;
            });
            var totalSales = salesItems.Sum(x =>x.Quantity * x.UnitPrice);
            var totalCost =purchaseCost + materialCost;

            var grossProfit =
                totalSales - totalCost;

            var margin =
                totalSales == 0
                    ? 0
                    : grossProfit / totalSales * 100;

            decimal totalDeliveriedAmount =
                salesItems.Sum(x => x.Quantity);

            var vm = new WorkOrderDetailsViewModel
            {
                WorkOrder = workOrder,

                PurchaseInvoices = invoiceVm,

                StockTransactions = transactionVm,

                TotalPurchaseInvoices = purchaseCost,

                TotalMaterialCost = materialCost,
                SalesInvoices = salesItems.Select(x => new SalesInvoiceItemViewModel
                {
                    Id = x.Id,
                    Description = x.Description?? "",
                    Quantity = x.Quantity,
                    UnitPrice = x.UnitPrice,
                    Total = x.Quantity * x.UnitPrice
                }).ToList(),
                totalDeliveredQuantity = (int)totalDeliveriedAmount,
                TotalSales = totalSales,
                GrossProfit = grossProfit,
                MarginPercent = margin,

            };

            return View(vm);
        }

    }

}
