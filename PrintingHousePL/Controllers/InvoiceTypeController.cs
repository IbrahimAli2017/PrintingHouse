using Microsoft.AspNetCore.Mvc;
using PrintingHouseDAL.Data.UnitOfWork;
using PrintingHouseDAL.Entity;
using PrintingHouseDAL.Data.Repository;

namespace PrintingHousePL.Controllers
{
    public class InvoiceTypeController : Controller
    {
        private readonly IUnitOfWork _uow;
        private readonly Microsoft.Extensions.Logging.ILogger<InvoiceTypeController> _logger;

        public InvoiceTypeController(IUnitOfWork uow, Microsoft.Extensions.Logging.ILogger<InvoiceTypeController> logger)
        {
            _uow = uow;
            _logger = logger;
        }

        public IActionResult Index()
        {
            try
            {
                var list = _uow.GetRepository<InvoiceType>().GetAll();
                return View(list);
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Failed to read InvoiceTypes. Ensure migrations are applied.");
                ViewBag.ErrorMessage = "Database table for Invoice Types is not available. Run migrations (dotnet ef database update).";
                return View(Enumerable.Empty<InvoiceType>());
            }
        }

        public IActionResult Edit(int id)
        {
            var ent = _uow.GetRepository<InvoiceType>().GetById(id);
            if (ent is null) return NotFound();
            return View(ent);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, InvoiceType model)
        {
            if (!ModelState.IsValid) return View(model);
            var ent = _uow.GetRepository<InvoiceType>().GetById(id);
            if (ent is null) return NotFound();
            ent.Name = model.Name;
            ent.Description = model.Description;
            _uow.GetRepository<InvoiceType>().Update(ent);
            _uow.Complete();
            TempData["SuccessMessage"] = "تم تعديل نوع الفاتورة";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var ent = _uow.GetRepository<InvoiceType>().GetById(id);
            if (ent is null) return NotFound();
            return View(ent);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                var ent = _uow.GetRepository<InvoiceType>().GetById(id);
                if (ent is null) return NotFound();
                _uow.GetRepository<InvoiceType>().Delete(ent);
                _uow.Complete();
                TempData["SuccessMessage"] = "تم حذف نوع الفاتورة";
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Failed to delete InvoiceType");
                TempData["ErrorMessage"] = "حدث خطأ اثناء الحذف";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
