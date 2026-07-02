using PrintingHouseBLL.ViewModels.VendorStatement;
using PrintingHouseDAL.Data.UnitOfWork;
using PrintingHouseDAL.Entity;
using PrintingHouseDAL.Entity.Accounting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseBLL.Services.Accounting
{
    public class VendorStatementService : IVendorStatementService
    {
        private readonly IUnitOfWork _unitOfWork;

        public VendorStatementService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public VendorStatementViewModel GetStatement(int vendorId)
        {
            var vendor = _unitOfWork
                .GetRepository<Vendor>()
                .GetById(vendorId);

            if (vendor == null)
                return null;

            var purchases = _unitOfWork
                .GetRepository<PurchaseInvoice>()
                .GetAll(x => x.SupplierId == vendorId)
                .ToList();

            var payments = _unitOfWork
                .GetRepository<PaymentVoucher>()
                .GetAll(x => x.VendorId == vendorId)
                .ToList();

            var transactions = new List<VendorStatementTransactionViewModel>();

            foreach (var invoice in purchases)
            {
                transactions.Add(new VendorStatementTransactionViewModel
                {
                    Date = invoice.InvoiceDate,
                    ReferenceNo = invoice.InvoiceNumber,
                    TransactionType = "فاتورة شراء",
                    Credit = invoice.TotalAmount
                });
            }

            foreach (var payment in payments)
            {
                transactions.Add(new VendorStatementTransactionViewModel
                {
                    Date = payment.VoucherDate,
                    ReferenceNo = payment.VoucherNumber,
                    TransactionType = "سند دفع",
                    Debit = payment.Amount
                });
            }

            transactions = transactions
                .OrderBy(x => x.Date)
                .ToList();

            decimal balance = 0;

            foreach (var item in transactions)
            {
                balance += item.Credit;
                balance -= item.Debit;

                item.RunningBalance = balance;
            }

            return new VendorStatementViewModel
            {
                VendorId = vendor.Id,
                VendorName = vendor.Name,
                TotalPurchases = purchases.Sum(x => x.TotalAmount),
                TotalPayments = payments.Sum(x => x.Amount),
                Balance = balance,
                Transactions = transactions
            };
        }
    }
}
