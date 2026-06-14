using Microsoft.AspNetCore.Mvc;
using PrintingHouseDAL.Data.UnitOfWork;
using PrintingHouseDAL.Entity;

namespace PrintingHousePL.Controllers
{
    public class ServiceTypeController : Controller
    {
        private readonly IUnitOfWork _uow;
        private readonly ILogger<ServiceTypeController> _logger;

        public ServiceTypeController(IUnitOfWork uow, ILogger<ServiceTypeController> logger)
        {
            _uow = uow;
            _logger = logger;
        }

        public IActionResult Index()
        {
            var list = _uow.GetRepository<ServiceType>().GetAll();
            return View(list);
        }

        public IActionResult Create()
        {
            return View(new ServiceType());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ServiceType model)
        {
            if (!ModelState.IsValid) return View(model);
            try
            {
                _uow.GetRepository<ServiceType>().Add(model);
                _uow.Complete();
                TempData["SuccessMessage"] = "تم اضافة نوع الخدمة";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create ServiceType");
                ModelState.AddModelError(string.Empty, "حدث خطأ اثناء الحفظ");
                return View(model);
            }
        }

        public IActionResult Edit(int id)
        {
            var ent = _uow.GetRepository<ServiceType>().GetById(id);
            if (ent is null) return NotFound();
            return View(ent);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, ServiceType model)
        {
            if (!ModelState.IsValid) return View(model);
            var ent = _uow.GetRepository<ServiceType>().GetById(id);
            if (ent is null) return NotFound();
            ent.Name = model.Name;
            ent.Description = model.Description;
            _uow.GetRepository<ServiceType>().Update(ent);
            _uow.Complete();
            TempData["SuccessMessage"] = "تم تعديل نوع الخدمة";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var ent = _uow.GetRepository<ServiceType>().GetById(id);
            if (ent is null) return NotFound();
            return View(ent);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                var ent = _uow.GetRepository<ServiceType>().GetById(id);
                if (ent is null) return NotFound();
                _uow.GetRepository<ServiceType>().Delete(ent);
                _uow.Complete();
                TempData["SuccessMessage"] = "تم حذف نوع الخدمة";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete ServiceType");
                TempData["ErrorMessage"] = "حدث خطأ اثناء الحذف";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
