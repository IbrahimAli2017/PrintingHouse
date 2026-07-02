using PrintingHouseDAL.Entity.Accounting.JournalEntries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseDAL.Entity
{
    public class SalesInvoice : BaseEntity
    {
        public string InvoiceNumber { get; set; }

        public DateTime InvoiceDate { get; set; }

        public int CustomerId { get; set; }
        public Client Customer { get; set; }

        public decimal TotalAmount { get; set; }

        public string? Notes { get; set; }

        public ICollection<SalesInvoiceItem> Items { get; set; }
            = new List<SalesInvoiceItem>();


        public int? JournalEntryId { get; set; }

        public JournalEntry? JournalEntry { get; set; }
    }
    public class SalesInvoiceItem : BaseEntity
    {
        public int SalesInvoiceId { get; set; }
        public SalesInvoice SalesInvoice { get; set; }

        public int? WorkOrderId { get; set; }
        public WorkOrder? WorkOrder { get; set; }

        public string Description { get; set; }

        public decimal Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal Total =>
            Quantity * UnitPrice;
    }
}
