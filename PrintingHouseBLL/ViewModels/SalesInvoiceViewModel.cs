using PrintingHouseDAL.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseBLL.ViewModels
{
    public class CreateSalesInvoiceViewModel
    {
        public int Id { get; set; }

        [Required]
        public string InvoiceNumber { get; set; }

        [Required]
        public DateTime InvoiceDate { get; set; }
            = DateTime.Today;

        [Required]
        public int CustomerId { get; set; }

        public string? Notes { get; set; }

        public List<CreateSalesInvoiceItemViewModel> Items { get; set; }
            = new();
    }
    public class CreateSalesInvoiceItemViewModel
    {
        public int Id { get; set; }

        public int? WorkOrderId { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        public decimal Quantity { get; set; }

        [Required]
        public decimal UnitPrice { get; set; }

        public decimal Total =>
            Quantity * UnitPrice;
    }
    public class SalesInvoiceViewModel
    {
        public int Id { get; set; }

        public string InvoiceNumber { get; set; }

        public DateTime InvoiceDate { get; set; }

        public int CustomerId { get; set; }

        public string CustomerName { get; set; }

        public decimal TotalAmount { get; set; }

        public string? Notes { get; set; }
    }
    public class SalesInvoiceDetailsViewModel
    {
        public int Id { get; set; }

        public string InvoiceNumber { get; set; }

        public DateTime InvoiceDate { get; set; }

        public int CustomerId { get; set; }

        public string CustomerName { get; set; }

        public decimal TotalAmount { get; set; }

        public string? Notes { get; set; }

        public List<SalesInvoiceItemViewModel> Items { get; set; }
            = new();
    }
    public class SalesInvoiceItemViewModel
    {
        public int Id { get; set; }

        public int? WorkOrderId { get; set; }

        public SalesInvoice? SalesInvoiceInfo { get; set; }

        public string? WorkOrderNumber { get; set; }

        public string Description { get; set; }

        public decimal Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal Total { get; set; }
    }
}
