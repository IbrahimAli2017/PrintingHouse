using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
// no MVC-specific attributes in BLL viewmodels

namespace PrintingHouseBLL.ViewModels
{

    public class PurchaseInvoiceViewModel
    {
        public int Id { get; set; }
        public string? InvoiceNumber { get; set; } = null;
        public string SupplierName { get; set; } = string.Empty;
        public string InvoiceTypeName { get; set; } = string.Empty;
        public int SupplierId { get; set; }
        public DateTime InvoiceDate { get; set; }
        public int InvoiceTypeId { get; set; }
        public decimal TotalAmount { get; set; }
        public int? WorkOrderId { get; set; }
        public string? WorkOrderNumber { get; set; }
        public string? Notes { get; set; }
        [Required(ErrorMessage = "أضف بند واحدًا على الأقل")]
        [MinLength(1, ErrorMessage = "أضف بند واحدًا على الأقل")]
        public List<PurchaseInvoiceItemViewModel> Items { get; set; } = new();
    }

    public class PurchaseInvoiceItemViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "الوصف مطلوب")]
        public string? Description { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "الكمية يجب أن تكون أكبر من صفر")]
        public decimal Quantity { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "سعر الوحدة يجب أن يكون أكبر من صفر")]
        public decimal UnitPrice { get; set; }

        public decimal Total { get; set; }
    }

    public class CreatePurchaseInvoiceViewModel
    {
        public int? Id { get; set; }

        public string InvoiceNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "اختر المورد")]
        public int SupplierId { get; set; }

        [Required(ErrorMessage = "اختر نوع الفاتورة")]
        public int InvoiceTypeId { get; set; }
        public int? WorkOrderId { get; set; }

        public DateTime InvoiceDate { get; set; } = DateTime.Today;
        public int? ServiceTypeId { get; set; }
        public string? Notes { get; set; }

        [MinLength(1, ErrorMessage = "يجب إضافة بند واحد على الأقل")]
        public List<PurchaseInvoiceItemViewModel> Items { get; set; } = new();

    }
}
