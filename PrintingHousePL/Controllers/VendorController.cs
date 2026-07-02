using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using PrintingHouseBLL.Services;
using PrintingHouseBLL.ViewModels.VendorVm;

namespace PrintingHousePL.Controllers
{
    [Authorize]
    public class VendorController : Controller
    {
        private readonly IVendorService _vendorService;
        private readonly ILogger<VendorController> _logger;

        public VendorController(IVendorService vendorService, ILogger<VendorController> logger)
        {
            _vendorService = vendorService;
            _logger = logger;
        }

        public ActionResult Edit(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "لا توجد بيانات لهذا المورد";
                return RedirectToAction(nameof(Index));
            }
            var model = _vendorService.GetVendorToUpdate(id);
            if (model is null)
            {
                TempData["ErrorMessage"] = "هذا المورد غير موجود";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([FromRoute] int id, UpdatedVendorViewModel updatedVendorViewModel)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("Invalid Model", "تأكد من المدخلات");
                return View(updatedVendorViewModel);
            }

            var updated = _vendorService.UpdateVendor(id, updatedVendorViewModel);
            if (updated)
            {
                TempData["SuccessMessage"] = "تم تعديل المورد بنجاح";
            }
            else
            {
                TempData["ErrorMessage"] = "حدث خطأ اثناء تعديل المورد";
            }
            return RedirectToAction(nameof(Index));
        }

        public ActionResult Index(string? q)
        {
            var vendors = string.IsNullOrWhiteSpace(q) ? _vendorService.GetAllVendors() : _vendorService.SearchVendors(q);
            ViewBag.SearchQuery = q;
            return View(vendors);
        }
        public ActionResult Create()
        {
            return View();
        }

        public ActionResult Delete(int id)
        {
            var vendor = _vendorService.GetAllVendors().FirstOrDefault(v => v.Id == id);
            if (vendor == null) return NotFound();
            return View(vendor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                var success = _vendorService.DeleteVendor(id);
                if (success)
                {
                    TempData["SuccessMessage"] = "تم حذف المورد بنجاح";
                    return RedirectToAction(nameof(Index));
                }
                TempData["ErrorMessage"] = "فشل حذف المورد";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting vendor");
                TempData["ErrorMessage"] = "حدث خطأ اثناء حذف المورد";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        public ActionResult Create(CreateVendorViewModel vendorViewModel)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("Invalid Model", "تأكد من المدخلات!!!");
                return View(vendorViewModel);
            }
            // Trim inputs to avoid whitespace-only values and remove empty entries
            vendorViewModel.Name = vendorViewModel.Name?.Trim();
            vendorViewModel.City = vendorViewModel.City?.Trim();
            vendorViewModel.Street = vendorViewModel.Street?.Trim();
            vendorViewModel.CommercialRegister = vendorViewModel.CommercialRegister?.Trim();
            if (vendorViewModel.ResponsiblePersons != null)
            {
                // trim each field
                foreach (var p in vendorViewModel.ResponsiblePersons)
                {
                    p.Name = p.Name?.Trim();
                    p.PhoneNumber = p.PhoneNumber?.Trim();
                    p.Description = p.Description?.Trim();
                }

                // remove entries that are completely empty (both name and phone empty)
                vendorViewModel.ResponsiblePersons = vendorViewModel.ResponsiblePersons
                    .Where(p => !string.IsNullOrWhiteSpace(p.Name) || !string.IsNullOrWhiteSpace(p.PhoneNumber))
                    .ToList();
            }

            // Ensure at least one responsible person with both name and phone
            if (vendorViewModel.ResponsiblePersons == null || !vendorViewModel.ResponsiblePersons.Any(p => !string.IsNullOrWhiteSpace(p.Name) && !string.IsNullOrWhiteSpace(p.PhoneNumber)))
            {
                ModelState.AddModelError(string.Empty, "يجب اضافة شخص مسؤول واحد على الاقل (الاسم ورقم الهاتف مطلوبة)");
                return View(vendorViewModel);
            }

            // Check commercial register (only if non-empty after trim)
            if (!string.IsNullOrWhiteSpace(vendorViewModel.CommercialRegister) && _vendorService.CommercialRegisterExists(vendorViewModel.CommercialRegister))
            {
                TempData["ErrorMessage"] = "السجل التجاري موجود";
                return View(vendorViewModel);
            }

            // Check phone numbers
            var anyPhoneExists = vendorViewModel.ResponsiblePersons?.Any(p => _vendorService.PhoneNumberExists(p.PhoneNumber)) ?? false;
            if (anyPhoneExists)
            {
                TempData["ErrorMessage"] = "رقم التليفون موجود بالفعل";
                return View(vendorViewModel);
            }

            try
            {
                var isCreate = _vendorService.CreateVendor(vendorViewModel);
                if (isCreate)
                {
                    TempData["SuccessMessage"] = "تم انشاء المورد بنجاح";
                    return RedirectToAction(nameof(Index));
                }

                TempData["ErrorMessage"] = "فشل انشاء المورد";
                return View(vendorViewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating vendor");
                ModelState.AddModelError(string.Empty, "حدث خطأ اثناء انشاء المورد: " + ex.Message);
                return View(vendorViewModel);
            }
        }
    }
}
