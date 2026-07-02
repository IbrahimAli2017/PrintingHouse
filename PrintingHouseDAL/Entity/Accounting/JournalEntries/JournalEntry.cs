using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseDAL.Entity.Accounting.JournalEntries
{
    public class JournalEntry : BaseEntity
    {
        public string EntryNumber { get; set; } = string.Empty;

        public DateTime EntryDate { get; set; }

        public string? ReferenceNumber { get; set; }

        public string? Description { get; set; }

        public bool IsPosted { get; set; }

        public ICollection<JournalEntryLine> Lines { get; set; }
            = new List<JournalEntryLine>();
    }
}
