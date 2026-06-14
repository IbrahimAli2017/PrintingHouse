using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PrintingHouseBLL.Services;
using PrintingHouseBLL.ViewModels;
using PrintingHouseDAL.Data.UnitOfWork;
using PrintingHouseDAL.Entity;
using System.Linq;

namespace PrintingHousePL.Controllers
{
    public class PurchaseInvoiceController : Controller
    {
        private readonly IPurchaseInvoiceService _service;
        private readonly IUnitOfWork _uow;

        public PurchaseInvoiceController(IPurchaseInvoiceService service, IUnitOfWork uow)
        {
            _service = service;
            _uow = uow;
        }

        public IActionResult Index()
        {
            var list = _service.GetAll();
            return View(list);
        }

        public IActionResult Details(int id)
        {
            var vm = _service.GetById(id);
            if (vm is null) return NotFound();
            return View(vm);
        }

        public IActionResult Create()
        {
            PopulateSelects();
            return View(new CreatePurchaseInvoiceViewModel());
        }

        [HttpPost]
        public IActionResult Create(CreatePurchaseInvoiceViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                PopulateSelects();
                return View(vm);
            }

            _service.Create(vm);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var existing = _service.GetById(id);
            if (existing is null) return NotFound();

            var vm = new CreatePurchaseInvoiceViewModel
            {
                InvoiceNumber = existing.InvoiceNumber,
                SupplierId = existing.SupplierId,
                InvoiceDate = existing.InvoiceDate,
                InvoiceTypeId = existing.InvoiceTypeId,
                Notes = existing.Notes,
                Lines = existing.Lines
            };

            PopulateSelects();
            return View(vm);
        }

        [HttpPost]
        public IActionResult Edit(int id, CreatePurchaseInvoiceViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                PopulateSelects();
                return View(vm);
            }

            _service.Update(id, vm);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var vm = _service.GetById(id);
            if (vm is null) return NotFound();
            return View(vm);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            _service.Delete(id);
            return RedirectToAction(nameof(Index));
        }

        private void PopulateSelects()
        {
            var vendors = _uow.GetRepository<Vendor>().GetAll().Select(v => new SelectListItem(v.Name, v.Id.ToString())).ToList();
            ViewBag.Vendors = vendors;

            var invoiceTypes = _uow.GetRepository<InvoiceType>().GetAll().Select(x => new SelectListItem(x.Name, x.Id.ToString())).ToList();
            ViewBag.InvoiceTypes = invoiceTypes;

            var serviceTypes = _uow.GetRepository<ServiceType>().GetAll().Select(x => new SelectListItem(x.Name, x.Id.ToString())).ToList();
            ViewBag.ServiceTypes = serviceTypes;
        }
    }
}
