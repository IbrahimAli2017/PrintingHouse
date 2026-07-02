using PrintingHouseDAL.Entity.Accounting.LedgerAccounts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseDAL.Entity.Accounting.JournalEntries
{
    public class JournalEntryLine : BaseEntity
    {
        public int JournalEntryId { get; set; }

        public JournalEntry JournalEntry { get; set; } = null!;

        public int LedgerAccountId { get; set; }

        public LedgerAccount LedgerAccount { get; set; } = null!;

        public decimal Debit { get; set; }

        public decimal Credit { get; set; }

        public string? Remarks { get; set; }
    }
}
