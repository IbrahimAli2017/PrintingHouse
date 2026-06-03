using Microsoft.AspNetCore.Mvc;
using PrintingHouseBLL.Services;
using PrintingHouseBLL.ViewModels;

namespace PrintingHousePL.Controllers
{
	public class ClientController : Controller
	{
		private readonly IClientService _clientService;

		public ClientController(IClientService clientService)
		{
			_clientService = clientService;
		}
		public ActionResult Index()
		{
			var clients = _clientService.GetAllClients();
			return View(clients);
		}
		public ActionResult Create()
		{
			return View();
		}
		[HttpPost]
		public ActionResult Create(CreateClientViewModel clientViewModel)
		{
			if (!ModelState.IsValid)
			{
				ModelState.AddModelError("Invalid Model", "تأكد من المدخلات!!!");
				return View(clientViewModel);
			}
			var isCreate = _clientService.CreateClient(clientViewModel);
			if (isCreate)
			{
				TempData["SuccessMessage"] = "تم انشاء العميل بنجاح";
			}
			else
			{
				TempData["ErrorMessage"] = "فشل انشاء العميل , رقم التليفون او السجل التجاري موجود بالفعل";

			}

			return RedirectToAction(nameof(Index));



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
			{
				ModelState.AddModelError("Invalid Model", "تأكد من المدخلات");
				return View(updatedClientViewModel);
			}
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
		public ActionResult Delete(int id)
		{
			if (id <= 0)
			{
				TempData["ErrorMessage"] = "لا توجد بيانات لهذا العميل";
				return RedirectToAction(nameof(Index));
			}
			var clientToDelete=_clientService.GetById(id);
			if (clientToDelete is null)
			{
				TempData["ErrorMessage"] = "لا توجد بيانات لهذا العميل";
				return RedirectToAction(nameof(Index));

			}
			ViewBag.ClientName = clientToDelete.Name;
			return View();

		}
		[HttpPost]
		[ActionName(nameof(Delete))]
		public ActionResult DeleteConfirmed([FromRoute]int id)
		{
			var isDeleted=_clientService.DeleteClient(id);
			if (isDeleted)
			{
				TempData["SuccessMessage"] = "تم حذف هذا العميل بنجاح";
			}
			else
			{
				TempData["ErrorMessage"] = "حدث خطأ اثناء حذف العميل";
			}
			return RedirectToAction(nameof(Index));
			
		}
	}
}