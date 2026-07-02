using PrintingHouseDAL.Entity.Accounting.JournalEntries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseDAL.Entity.Accounting.LedgerAccounts
{
    public class LedgerAccount : BaseEntity
    {
        public string AccountCode { get; set; } = string.Empty;

        public string AccountName { get; set; } = string.Empty;

        public AccountType AccountType { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<JournalEntryLine> JournalEntryLines { get; set; }
            = new List<JournalEntryLine>();
    }
}
