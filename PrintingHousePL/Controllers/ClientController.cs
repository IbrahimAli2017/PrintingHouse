using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using PrintingHouseBLL.Services;
using PrintingHouseBLL.ViewModels.ClientVm;

namespace PrintingHousePL.Controllers
{
	[Authorize]
	public class ClientController : Controller
	{
		private readonly IClientService _clientService;

		public ClientController(IClientService clientService)
		{
			_clientService = clientService;
		}
        public ActionResult Index(string? q)
        {
            var clients = string.IsNullOrWhiteSpace(q)
                ? _clientService.GetAllClients()
                : _clientService.SearchClients(q);

            ViewBag.SearchQuery = q;

            return View(clients);
        }
        public ActionResult Create()
		{
			return View();
		}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CreateClientViewModel clientViewModel)
        {
            if (!ModelState.IsValid)
                return View(clientViewModel);

            clientViewModel.Name = clientViewModel.Name?.Trim();
            clientViewModel.City = clientViewModel.City?.Trim();
            clientViewModel.Street = clientViewModel.Street?.Trim();
            clientViewModel.CommercialRegister =
                clientViewModel.CommercialRegister?.Trim();

            if (clientViewModel.ResponsiblePersons != null)
            {
                foreach (var person in clientViewModel.ResponsiblePersons)
                {
                    person.Name = person.Name?.Trim();
                    person.PhoneNumber = person.PhoneNumber?.Trim();
                    person.Email = person.Email?.Trim();
                    person.Description = person.Description?.Trim();
                }

                clientViewModel.ResponsiblePersons =
                    clientViewModel.ResponsiblePersons
                    .Where(x =>
                        !string.IsNullOrWhiteSpace(x.Name) ||
                        !string.IsNullOrWhiteSpace(x.PhoneNumber))
                    .ToList();
            }

            if (clientViewModel.ResponsiblePersons == null ||
                !clientViewModel.ResponsiblePersons.Any())
            {
                ModelState.AddModelError(
                    string.Empty,
                    "يجب إضافة شخص مسؤول واحد على الأقل");

                return View(clientViewModel);
            }

            if (_clientService.CommercialRegisterExists(clientViewModel.CommercialRegister))
            {
                TempData["ErrorMessage"] = "السجل التجاري موجود بالفعل";
                return View(clientViewModel);
            }

            if (clientViewModel.ResponsiblePersons.Any(x =>
                _clientService.PhoneNumberExists(x.PhoneNumber)))
            {
                TempData["ErrorMessage"] = "رقم الهاتف موجود بالفعل";
                return View(clientViewModel);
            }

            if (_clientService.CreateClient(clientViewModel))
            {
                TempData["SuccessMessage"] = "تم إنشاء العميل بنجاح";
                return RedirectToAction(nameof(Index));
            }

            TempData["ErrorMessage"] =
                "فشل إنشاء العميل";

            return View(clientViewModel);
        }

        public ActionResult Edit(int id)
		{
			if (id <= 0)
			{
				TempData["ErrorMessage"] = "لا توجد بيانات لهذا العميل";
				return RedirectToAction(nameof(Index));
			}
			var clientToUpdate = _clientService.GetClientToUpdate(id);
			if (clientToUpdate is null)
			{
				TempData["ErrorMessage"] = "هذا العميل غير موجود لدينا";
				return RedirectToAction(nameof(Index));
			}
			return View(clientToUpdate);
		}

		[HttpPost]
		public ActionResult Edit([FromRoute] int id, UpdatedClientViewModel updatedClientViewModel)
		{
            if (!ModelState.IsValid)
                return View(updatedClientViewModel);

            var isUpdated = _clientService.UpdateClient(id, updatedClientViewModel);
			if (isUpdated)
			{
				TempData["SuccessMessage"] = "تم تعديل العميل بنجاح";

			}
			else
			{
				TempData["ErrorMessage"] = "حدث خطأ اثناء تعديل العميل , راجع رقم التليفون او السجل التجاري";
			}
			return RedirectToAction(nameof(Index));
		}
        public IActionResult Delete(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "لا توجد بيانات لهذا العميل";
                return RedirectToAction(nameof(Index));
            }

            var clientToDelete = _clientService.GetById(id);

            if (clientToDelete == null)
            {
                TempData["ErrorMessage"] = "لا توجد بيانات لهذا العميل";
                return RedirectToAction(nameof(Index));
            }

            return View(clientToDelete);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var isDeleted = _clientService.DeleteClient(id);

            if (isDeleted)
            {
                TempData["SuccessMessage"] = "تم حذف هذا العميل بنجاح";
            }
            else
            {
                TempData["ErrorMessage"] = "حدث خطأ أثناء حذف العميل";
            }

            return RedirectToAction(nameof(Index));
        }
    
	}
}