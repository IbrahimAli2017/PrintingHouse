using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PrintingHouseBLL.Services.Stock;
using PrintingHouseBLL.ViewModels.Stock;
using PrintingHouseDAL.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHousePL.Controllers
{
    public class StockItemController : Controller
    {
        private readonly IStockItemService _service;

        public StockItemController(IStockItemService service)
        {
            _service = service;
        }

        public IActionResult Index(string? q)
        {
            var items = _service.GetAll();

            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim().ToLower();

                items = items.Where(x =>
                    x.Name.ToLower().Contains(q)
                    ||
                    x.Code.ToLower().Contains(q)
                ).ToList();
            }

            ViewBag.Q = q;

            return View(items);
        }

        public IActionResult Create()
        {
            LoadCategories();

            return View(new CreateStockItemViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CreateStockItemViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                LoadCategories();
                return View(vm);
            }

            _service.Create(vm);

            TempData["SuccessMessage"] = "تم إضافة الصنف بنجاح";

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var item = _service.GetById(id);

            if (item == null)
                return NotFound();

            LoadCategories();

            return View("Create", new CreateStockItemViewModel
            {
                Id = item.Id,
                Code = item.Code,
                Name = item.Name,
                Category = item.Category,
                Unit = item.Unit,
                Width = item.Width,
                Height = item.Height,
                GSM = item.GSM,
                Notes = item.Notes
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(CreateStockItemViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                LoadCategories();
                return View("Create", vm);
            }

            _service.Update(vm);

            TempData["SuccessMessage"] = "تم تعديل الصنف بنجاح";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _service.Delete(id);

            TempData["SuccessMessage"] = "تم حذف الصنف";

            return RedirectToAction(nameof(Index));
        }

        private void LoadCategories()
        {
            ViewBag.Categories = Enum.GetValues(typeof(ItemCategory))
                .Cast<ItemCategory>()
                .Select(x => new SelectListItem
                {
                    Value = ((int)x).ToString(),
                    Text = x.ToString()
                })
                .ToList();
        }
    }
}
