using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseDAL.Entity
{
    public class PurchaseInvoiceLine : BaseEntity
    {
        public int PurchaseInvoiceId { get; set; }
        public PurchaseInvoice PurchaseInvoice { get; set; }

        // Common fields
        public string? Description { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }

        // Service-specific
        public int? ServiceTypeId { get; set; }
        public ServiceType? ServiceType { get; set; }

        // Paper-specific
        public string? PaperType { get; set; }
        public decimal? Width { get; set; }
        public decimal? Height { get; set; }
        public decimal? GSM { get; set; }
        public int? UnitsCount { get; set; }
    }
}
