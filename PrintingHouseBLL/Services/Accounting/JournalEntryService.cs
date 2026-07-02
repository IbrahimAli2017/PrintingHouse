using PrintingHouseDAL.Data.UnitOfWork;
using PrintingHouseDAL.Entity.Accounting.JournalEntries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseBLL.Services.Accounting
{
    public class JournalEntryService : IJournalEntryService
    {
        private readonly IUnitOfWork _unitOfWork;

        public JournalEntryService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // ================= CORE METHOD =================
        public bool Post(JournalEntry entry)
        {
            try
            {
                if (entry == null || !entry.Lines.Any())
                    return false;

                var debit = entry.Lines.Sum(x => x.Debit);
                var credit = entry.Lines.Sum(x => x.Credit);

                if (debit != credit)
                    throw new Exception($"Unbalanced Entry: Debit={debit}, Credit={credit}");

                _unitOfWork.GetRepository<JournalEntry>().Add(entry);

                return _unitOfWork.Complete() > 0;
            }
            catch
            {
                return false;
            }
        }

        // ================= SALES INVOICE =================
        public bool PostSalesInvoice(int clientLedgerId, int revenueLedgerId, decimal amount, string invoiceNo)
        {
            var entry = new JournalEntry
            {
                EntryNumber = invoiceNo,
                EntryDate = DateTime.Now,
                Description = $"Sales Invoice {invoiceNo}",
                IsPosted = true
            };

            entry.Lines.Add(new JournalEntryLine
            {
                LedgerAccountId = clientLedgerId,
                Debit = amount
            });

            entry.Lines.Add(new JournalEntryLine
            {
                LedgerAccountId = revenueLedgerId,
                Credit = amount
            });

            return Post(entry);
        }

        // ================= RECEIPT =================
        public int PostReceipt(
    int clientLedgerId,
    int cashLedgerId,
    decimal amount,
    string receiptNo)
        {
            var entry = new JournalEntry
            {
                EntryNumber = receiptNo,
                EntryDate = DateTime.Now,
                Description = $"Customer Receipt {receiptNo}",
                IsPosted = true
            };

            entry.Lines.Add(new JournalEntryLine
            {
                LedgerAccountId = cashLedgerId,
                Debit = amount
            });

            entry.Lines.Add(new JournalEntryLine
            {
                LedgerAccountId = clientLedgerId,
                Credit = amount
            });

            _unitOfWork.GetRepository<JournalEntry>()
                       .Add(entry);

            _unitOfWork.Complete();

            return entry.Id;
        }
        // ================= PURCHASE INVOICE =================
        public bool PostPurchaseInvoice(int vendorLedgerId, int expenseLedgerId, decimal amount, string invoiceNo)
        {
            var entry = new JournalEntry
            {
                EntryNumber = invoiceNo,
                EntryDate = DateTime.Now,
                Description = $"Purchase Invoice {invoiceNo}",
                IsPosted = true
            };

            entry.Lines.Add(new JournalEntryLine
            {
                LedgerAccountId = expenseLedgerId,
                Debit = amount
            });

            entry.Lines.Add(new JournalEntryLine
            {
                LedgerAccountId = vendorLedgerId,
                Credit = amount
            });

            return Post(entry);
        }

        // ================= VENDOR PAYMENT =================
        public int PostVendorPayment(int vendorLedgerId, int cashLedgerId, decimal amount, string paymentNo)
        {
            var entry = new JournalEntry
            {
                EntryNumber = paymentNo,
                EntryDate = DateTime.Now,
                Description = $"Vendor Payment {paymentNo}",
                IsPosted = true
            };

            entry.Lines.Add(new JournalEntryLine
            {
                LedgerAccountId = vendorLedgerId,
                Debit = amount
            });

            entry.Lines.Add(new JournalEntryLine
            {
                LedgerAccountId = cashLedgerId,
                Credit = amount
            });
            _unitOfWork.GetRepository<JournalEntry>()
                       .Add(entry);

            _unitOfWork.Complete();
            return entry.Id;
        }
    }
}
