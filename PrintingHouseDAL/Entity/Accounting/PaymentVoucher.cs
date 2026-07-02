using PrintingHouseDAL.Entity.Accounting.JournalEntries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseDAL.Entity.Accounting
{
    public class PaymentVoucher : BaseEntity
    {
        public string VoucherNumber { get; set; } = string.Empty;

        public DateTime VoucherDate { get; set; }

        public int VendorId { get; set; }

        public Vendor Vendor { get; set; } = null!;

        public decimal Amount { get; set; }
        public int CashLedgerAccountId { get; set; }
        public int JournalEntryId { get; set; }

        public JournalEntry JournalEntry { get; set; } = null!;
    }
}
