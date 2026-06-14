using System;
using System.Collections.Generic;

namespace PrintingHouseBLL.ViewModels
{
    public class PurchaseInvoiceViewModel
    {
        public int Id { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public int SupplierId { get; set; }
        public DateTime InvoiceDate { get; set; }
        public int InvoiceTypeId { get; set; }
        public decimal TotalAmount { get; set; }
        public string? Notes { get; set; }
        public List<PurchaseInvoiceLineViewModel> Lines { get; set; } = new List<PurchaseInvoiceLineViewModel>();
    }

    public class PurchaseInvoiceLineViewModel
    {
        public int Id { get; set; }
        public string? Description { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }
        public int? ServiceTypeId { get; set; }
        public string? PaperType { get; set; }
        public decimal? Width { get; set; }
        public decimal? Height { get; set; }
        public decimal? GSM { get; set; }
        public int? UnitsCount { get; set; }
    }

    public class CreatePurchaseInvoiceViewModel
    {
        public int? Id { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public int SupplierId { get; set; }
        public DateTime InvoiceDate { get; set; } = DateTime.Now;
        public int InvoiceTypeId { get; set; }
        public string? Notes { get; set; }
        public List<PurchaseInvoiceLineViewModel> Lines { get; set; } = new List<PurchaseInvoiceLineViewModel>();
    }
}
