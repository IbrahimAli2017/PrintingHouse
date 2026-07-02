using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PrintingHouseBLL.Services;
using PrintingHouseBLL.Services.Accounting;
using PrintingHouseBLL.ViewModels.Common;
using PrintingHouseBLL.ViewModels.Receipt;

namespace PrintingHousePL.Controllers
{
    public class ReceiptController : Controller
    {
        private readonly IReceiptService _receiptService;
        private readonly IClientService _clientService;
        private readonly ILedgerAccountService _ledgerService;

        public ReceiptController(
            IReceiptService receiptService,
            IClientService clientService,
            ILedgerAccountService ledgerService)
        {
            _receiptService = receiptService;
            _clientService = clientService;
            _ledgerService = ledgerService;
        }
        public IActionResult Index(int page = 1)
        {
            var receipts = _receiptService.GetAll();

            var result = new PagedResult<ReceiptViewModel>
            {
                CurrentPage = page,
                PageSize = 10,
                TotalRecords = receipts.Count(),
                Items = receipts
                    .Skip((page - 1) * 10)
                    .Take(10)
                    .ToList()
            };

            return View(result);
        }

        [HttpGet]
        public IActionResult Create()
        {
            LoadDropdowns();


            return View(new CreateReceiptVoucherViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CreateReceiptVoucherViewModel model)
        {
            if (!ModelState.IsValid)
            {
                LoadDropdowns();
                return View(model);
            }

            var result = _receiptService.Create(model);

            if (!result)
            {
                ModelState.AddModelError("", "فشل حفظ سند القبض");

                LoadDropdowns();

                return View(model);
            }

            TempData["SuccessMessage"] =
                "تم حفظ سند القبض بنجاح";

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            _receiptService.Delete(id);

            TempData["SuccessMessage"] =
                "تم حذف السند";

            return RedirectToAction(nameof(Index));
        }

        private void LoadDropdowns()
        {
            ViewBag.Clients =
                _clientService.GetAllClients()
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.Name
                });

            ViewBag.CashAccounts =
                _ledgerService.GetCashAccounts()
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = x.AccountName
                });
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var receipt = _receiptService.GetById(id);

            if (receipt == null)
                return NotFound();

            LoadDropdowns();

            return View(receipt);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(UpdateReceiptVoucherViewModel model)
        {
            if (model.Id == 0)
            {
                ModelState.AddModelError("", "Id = 0");
                LoadDropdowns();
                return View(model);
            }
            if (!ModelState.IsValid)
            {
                LoadDropdowns();
                return View(model);
            }

            var result = _receiptService.Update(model);

            if (!result)
            {
                ModelState.AddModelError("", "فشل تحديث السند");

                LoadDropdowns();

                return View(model);
            }

            TempData["SuccessMessage"] =
                "تم تحديث سند القبض بنجاح";

            return RedirectToAction(nameof(Index));
        }
    }
}