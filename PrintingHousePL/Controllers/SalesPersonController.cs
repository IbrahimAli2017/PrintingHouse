using Microsoft.AspNetCore.Mvc;
using PrintingHouseBLL.Services.sales;
using PrintingHouseBLL.ViewModels.Sales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHousePL.Controllers
{
    public class SalesPersonController : Controller
    {
        private readonly ISalesPersonService _service;

        public SalesPersonController(
            ISalesPersonService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            return View(_service.GetAll());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(
            CreateSalesPersonViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            _service.Create(vm);

            TempData["SuccessMessage"] =
                "تم إضافة المندوب بنجاح";

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var item = _service.GetById(id);

            if (item == null)
                return NotFound();

            ViewBag.IsEdit = true;
            return View("Create",
                new CreateSalesPersonViewModel
                {
                    Id = item.Id,
                    Name = item.Name,
                    Phone = item.Phone,
                    CommissionValue =
                        item.CommissionValue,
                    CommissionType = item.CommissionType,
                    IsActive = item.IsActive
                });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(
            CreateSalesPersonViewModel vm)
        {
            if (!ModelState.IsValid)
                return View("Create", vm);

            _service.Update(vm);

            TempData["SuccessMessage"] =
                "تم تعديل المندوب";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _service.Delete(id);

            TempData["SuccessMessage"] =
                "تم حذف المندوب";

            return RedirectToAction(nameof(Index));
        }
    }
}
