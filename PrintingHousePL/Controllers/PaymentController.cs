using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PrintingHouseBLL.Services.Accounting;
using PrintingHouseBLL.ViewModels.Payment;
using PrintingHouseDAL.Data.UnitOfWork;
using PrintingHouseDAL.Entity;
using PrintingHouseDAL.Entity.Accounting.LedgerAccounts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHousePL.Controllers
{
    public class PaymentController : Controller
    {
            private readonly IPaymentService _service;
            private readonly IUnitOfWork _unitOfWork;

            public PaymentController(
                IPaymentService service,
                IUnitOfWork unitOfWork)
            {
                _service = service;
                _unitOfWork = unitOfWork;
            }

            // =========================
            // INDEX
            // =========================
            public IActionResult Index()
            {
                var model = _service.GetAll();
                return View(model);
            }

            // =========================
            // CREATE (GET)
            // =========================
            public IActionResult Create()
            {
                LoadDropdowns();
                return View();
            }

        // =========================
        // CREATE (POST)
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CreatePaymentVoucherViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = _service.Create(model);

            if (!result)
            {
                ModelState.AddModelError("", "Failed to create payment voucher");
                return View(model);
            }

            return RedirectToAction("Index");
        }
        // =========================
        // EDIT (GET)
        // =========================
        public IActionResult Edit(int id)
            {
                var model = _service.GetById(id);

                if (model == null)
                    return NotFound();

                LoadDropdowns();
                return View(model);
            }

            // =========================
            // EDIT (POST)
            // =========================
            [HttpPost]
            [ValidateAntiForgeryToken]
            public IActionResult Edit(UpdatePaymentVoucherViewModel model)
            {
                if (!ModelState.IsValid)
                {
                    LoadDropdowns();
                    return View(model);
                }

                var result = _service.Update(model);

                if (!result)
                {
                    ModelState.AddModelError("", "Failed to update payment voucher");
                    LoadDropdowns();
                    return View(model);
                }

                return RedirectToAction(nameof(Index));
            }

            // =========================
            // DELETE
            // =========================
            public IActionResult Delete(int id)
            {
                _service.Delete(id);
                return RedirectToAction(nameof(Index));
            }

            // =========================
            // DROPDOWN LOADER (PRIVATE)
            // =========================
            private void LoadDropdowns()
            {
                ViewBag.Vendors = _unitOfWork.GetRepository<Vendor>()
                    .GetAll()
                    .Select(x => new SelectListItem
                    {
                        Value = x.Id.ToString(),
                        Text = x.Name
                    }).ToList();

                ViewBag.CashAccounts = _unitOfWork.GetRepository<LedgerAccount>()
                    .GetAll()
                    .Select(x => new SelectListItem
                    {
                        Value = x.Id.ToString(),
                        Text = x.AccountName
                    }).ToList();
            }
        
    }
}
