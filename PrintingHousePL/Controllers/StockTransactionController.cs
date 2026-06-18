using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PrintingHouseBLL.Services.Stock;
using PrintingHouseBLL.ViewModels.Stock;
using PrintingHouseDAL.Data.UnitOfWork;
using PrintingHouseDAL.Entity;
using PrintingHouseDAL.Entity.Stock;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHousePL.Controllers
{
    public class StockTransactionController : Controller
    {
        private readonly IStockTransactionService _service;
        private readonly IUnitOfWork _uow;

        public StockTransactionController(
            IStockTransactionService service,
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
                        x.ItemName.ToLower().Contains(q)
                        ||
                        (!string.IsNullOrEmpty(x.ReferenceNo)
                            && x.ReferenceNo.ToLower().Contains(q))
                        ||
                        (!string.IsNullOrEmpty(x.WorkOrderNumber)
                            && x.WorkOrderNumber.ToLower().Contains(q))
                    )
                    .ToList();
            }

            ViewBag.Q = q;

            return View(list);
        }

        public IActionResult Create()
        {
            PopulateSelects();

            return View(
                new CreateStockTransactionViewModel
                {
                    TransactionDate = DateTime.Today
                });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(
            CreateStockTransactionViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                PopulateSelects();

                return View(vm);
            }

            _service.Create(vm);

            TempData["SuccessMessage"] =
                "تم حفظ الحركة بنجاح";

            return RedirectToAction(nameof(Index));
        }
        public IActionResult Edit(int id)
        {
            var item = _service.GetById(id);

            if (item == null)
                return NotFound();

            var vm = new CreateStockTransactionViewModel
            {
                Id = item.Id,
                Type = item.Type,
                TransactionDate = item.TransactionDate,
                Quantity = item.QuantityIn>0?item.QuantityIn:item.QuantityOut,
                UnitCost = item.UnitCost,
                WorkOrderId = item.WorkOrderId,
                ReferenceNo = item.ReferenceNo,
                Notes = item.Notes
            };

            PopulateSelects();

            ViewBag.IsEdit = true;

            return View("Create", vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(CreateStockTransactionViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                PopulateSelects();
                ViewBag.IsEdit = true;

                return View("Create", vm);
            }

            _service.Update(vm);

            TempData["SuccessMessage"] =
                "تم تعديل الحركة بنجاح";

            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _service.Delete(id);

            TempData["SuccessMessage"] =
                "تم حذف الحركة بنجاح";

            return RedirectToAction(nameof(Index));
        }
        private void PopulateSelects()
        {
            ViewBag.Items =
                _uow.GetRepository<StockItem>()
                .GetAll()
                .Select(x =>
                    new SelectListItem(
                        x.Name,
                        x.Id.ToString()))
                .ToList();

            ViewBag.WorkOrders =
                _uow.GetRepository<WorkOrder>()
                .GetAll()
                .Select(x =>
                    new SelectListItem(
                        x.WorkOrderNumber,
                        x.Id.ToString()))
                .ToList();
        }
    }
}
