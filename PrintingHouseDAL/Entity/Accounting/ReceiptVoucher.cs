using PrintingHouseDAL.Entity.Accounting.JournalEntries;
using PrintingHouseDAL.Entity.Accounting.LedgerAccounts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseDAL.Entity.Accounting
{
    public class ReceiptVoucher : BaseEntity
    {
        public string VoucherNumber { get; set; } = string.Empty;

        public DateTime Date { get; set; }

        public int ClientId { get; set; }

        public Client Client { get; set; } = null!;

        public decimal Amount { get; set; }
        public int CashLedgerAccountId { get; set; }
        public LedgerAccount CashLedgerAccount { get; set; } = null!;

        public int? JournalEntryId { get; set; }

        public JournalEntry? JournalEntry { get; set; } = null!;

        public String Notes { get; set; } = string.Empty;
    }
}
