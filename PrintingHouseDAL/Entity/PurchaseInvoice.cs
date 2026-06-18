using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseDAL.Entity
{
    public class PurchaseInvoice : BaseEntity
    {

        public string InvoiceNumber { get; set; } = string.Empty;

        public int SupplierId { get; set; }
        public Vendor Supplier { get; set; }

        public DateTime InvoiceDate { get; set; }

        public int InvoiceTypeId { get; set; }
        public InvoiceType InvoiceType { get; set; }

        public decimal TotalAmount { get; set; }

        public string? Notes { get; set; }

        public ICollection<PurchaseInvoiceItem> Items { get; set; }
        public int? WorkOrderId { get; set; }

        public WorkOrder? WorkOrder { get; set; }
    }
}
