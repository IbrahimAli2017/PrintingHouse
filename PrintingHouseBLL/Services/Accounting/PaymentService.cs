using PrintingHouseBLL.ViewModels.Payment;
using PrintingHouseDAL.Data.UnitOfWork;
using PrintingHouseDAL.Entity;
using PrintingHouseDAL.Entity.Accounting;
using PrintingHouseDAL.Entity.Accounting.LedgerAccounts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static PrintingHouseBLL.Services.Accounting.PaymentService;

namespace PrintingHouseBLL.Services.Accounting
{
    public class PaymentService : IPaymentService
    {
            private readonly IUnitOfWork _unitOfWork;
            private readonly IJournalEntryService _journal;

            public PaymentService(IUnitOfWork unitOfWork, IJournalEntryService journal)
            {
                _unitOfWork = unitOfWork;
                _journal = journal;
            }

            // =========================
            // GET ALL
            // =========================
            public List<PaymentVoucherListViewModel> GetAll()
            {
                var vouchers = _unitOfWork.GetRepository<PaymentVoucher>().GetAll().ToList();
                var vendors = _unitOfWork.GetRepository<Vendor>().GetAll().ToList();

                return vouchers.Select(v => new PaymentVoucherListViewModel
                {
                    Id = v.Id,
                    VoucherNumber = v.VoucherNumber,
                    VoucherDate = v.VoucherDate,
                    VendorName = vendors.FirstOrDefault(x => x.Id == v.VendorId)?.Name ?? "",
                    Amount = v.Amount
                }).ToList();
            }

            // =========================
            // CREATE MODEL
            // =========================
            public CreatePaymentVoucherViewModel GetCreateModel()
            {
                return new CreatePaymentVoucherViewModel
                {
                    Date = DateTime.Today,
                };
            }

        // =========================
        // CREATE + JOURNAL POST
        // =========================
        public bool Create(CreatePaymentVoucherViewModel model)
        {
            try
            {
                // =========================
                // 1. VALIDATION
                // =========================
                if (model == null)
                    return false;

                if (model.VendorId <= 0)
                    return false;

                if (model.CashLedgerAccountId <= 0)
                    return false;

                if (model.Amount <= 0)
                    return false;

                var vendor = _unitOfWork.GetRepository<Vendor>()
                    .GetById(model.VendorId);

                if (vendor == null)
                    return false;

                var cashAccount = _unitOfWork.GetRepository<LedgerAccount>()
                    .GetById(model.CashLedgerAccountId);

                if (cashAccount == null)
                    return false;

                // =========================
                // 2. CREATE JOURNAL FIRST (IMPORTANT FIX)
                // =========================
                var tempVoucherNumber = GenerateVoucherNumber();

                var journalId = _journal.PostVendorPayment(
                    vendor.LedgerAccountId,
                    cashAccount.Id,
                    model.Amount,
                    tempVoucherNumber
                );

                if (journalId <= 0)
                    return false;

                // =========================
                // 3. CREATE VOUCHER
                // =========================
                var voucher = new PaymentVoucher
                {
                    VoucherNumber = tempVoucherNumber,
                    VoucherDate = model.Date == default ? DateTime.Today : model.Date,
                    VendorId = model.VendorId,
                    Amount = model.Amount,
                    CashLedgerAccountId = model.CashLedgerAccountId,
                    JournalEntryId = journalId
                };

                // =========================
                // 4. SAVE TO DB
                // =========================
                _unitOfWork.GetRepository<PaymentVoucher>().Add(voucher);
                _unitOfWork.Complete();

                return true;
            }
            catch (Exception ex)
            {
                // IMPORTANT: DO NOT HIDE ERRORS DURING DEBUG
                throw new Exception(ex.InnerException?.Message ?? ex.Message);
            }
        }


        // =========================
        // GET BY ID
        // =========================
        public UpdatePaymentVoucherViewModel GetById(int id)
            {
                var voucher = _unitOfWork.GetRepository<PaymentVoucher>()
                    .GetById(id);

                if (voucher == null)
                    return null;

                return new UpdatePaymentVoucherViewModel
                {
                    Id = voucher.Id,
                    VendorId = voucher.VendorId,
                    Amount = voucher.Amount,
                    CashLedgerAccountId = voucher.CashLedgerAccountId,
                    Date = voucher.VoucherDate,
                };
            }

        // =========================
        // UPDATE
        // =========================
        public bool Update(UpdatePaymentVoucherViewModel model)
        {
            try
            {
                // =========================
                // 1. VALIDATION
                // =========================
                if (model == null)
                    return false;

                if (model.Id <= 0)
                    return false;

                if (model.VendorId <= 0)
                    return false;

                if (model.CashLedgerAccountId <= 0)
                    return false;

                if (model.Amount <= 0)
                    return false;

                // =========================
                // 2. GET EXISTING VOUCHER
                // =========================
                var voucher = _unitOfWork.GetRepository<PaymentVoucher>()
                    .GetById(model.Id);

                if (voucher == null)
                    return false;

                // =========================
                // 3. VALIDATE RELATED DATA
                // =========================
                var vendor = _unitOfWork.GetRepository<Vendor>()
                    .GetById(model.VendorId);

                if (vendor == null)
                    return false;

                var cashAccount = _unitOfWork.GetRepository<LedgerAccount>()
                    .GetById(model.CashLedgerAccountId);

                if (cashAccount == null)
                    return false;

                // =========================
                // 4. UPDATE ONLY VOUCHER DATA
                // =========================
                voucher.VendorId = model.VendorId;
                voucher.Amount = model.Amount;
                voucher.CashLedgerAccountId = model.CashLedgerAccountId;
                voucher.VoucherDate = model.Date;

                // ⚠️ IMPORTANT:
                // DO NOT touch JournalEntry in update
                // Accounting rule: Journal entries are immutable

                // =========================
                // 5. SAVE
                // =========================
                _unitOfWork.Complete();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.InnerException?.Message ?? ex.Message);
            }
        }

        // =========================
        // DELETE
        // =========================
        public bool Delete(int id)
            {
                var voucher = _unitOfWork.GetRepository<PaymentVoucher>()
                    .GetById(id);

                if (voucher == null)
                    return false;

                _unitOfWork.GetRepository<PaymentVoucher>().Delete(voucher);
                _unitOfWork.Complete();

                return true;
            }
        public bool PayVendor(PaymentVoucher voucher)
        {
            try
            {
                var vendor = _unitOfWork.GetRepository<Vendor>()
                    .GetById(voucher.VendorId);

                if (vendor == null)
                    return false;

                // Save voucher first (so it exists in DB)
                _unitOfWork.GetRepository<PaymentVoucher>().Add(voucher);
                _unitOfWork.Complete();

                // POST JOURNAL ENTRY
                var journalId = _journal.PostVendorPayment(
                    vendor.LedgerAccountId,
                    voucher.CashLedgerAccountId,
                    voucher.Amount,
                    voucher.VoucherNumber
                );

                // Update voucher with JournalEntryId
                voucher.JournalEntryId = journalId;
                _unitOfWork.Complete();

                return true;
            }
            catch
            {
                return false;
            }
        }

        // =========================
        // HELPERS
        // =========================
        private string GenerateVoucherNumber()
            {
                var count = _unitOfWork.GetRepository<PaymentVoucher>()
                    .GetAll()
                    .Count() + 1;

                return $"PV-{count:D5}";
            }

          
        }
    }
