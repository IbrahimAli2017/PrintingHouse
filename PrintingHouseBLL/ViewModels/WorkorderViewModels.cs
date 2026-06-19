using PrintingHouseBLL.ViewModels.Stock;
using PrintingHouseDAL.Entity;
using PrintingHouseDAL.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
// no MVC-specific attributes in BLL viewmodels

namespace PrintingHouseBLL.ViewModels
{

    public class WorkorderViewModel
    {

        public int Id { get; set; }

        public string WorkOrderNumber { get; set; }

        public DateTime WorkOrderDate { get; set; }

        public int CustomerId { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public string Title { get; set; }

        public string Description { get; set; }

        public DateTime? DueDate { get; set; }

        public decimal Quantity { get; set; }

        public string Notes { get; set; }
        public WorkOrderStatus Status { get; set; }
        = WorkOrderStatus.Draft;
    }

    public class CreateWorkorderViewModel
    {
        public int? Id { get; set; }

        public string WorkOrderNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "اختر العميل")]
        public int CustomerId { get; set; }

        public DateTime WorkOrderDate { get; set; } = DateTime.Today;

        public string? Notes { get; set; }


        [Required(ErrorMessage = "يجب اضافة الاسم")]
        public string Title { get; set; }

        [Required(ErrorMessage = "يجب اضافة الوصف")]
        public string Description { get; set; }

        public DateTime? DueDate { get; set; } = DateTime.Today.AddDays(7);

        public decimal Quantity { get; set; } = 1;
        public WorkOrderStatus Status { get; set; }
        = WorkOrderStatus.Draft;

    }
    public class WorkOrderDetailsViewModel
    {
        public WorkorderViewModel WorkOrder { get; set; }

        public List<PurchaseInvoiceViewModel> PurchaseInvoices { get; set; }

        public List<StockTransactionViewModel> StockTransactions { get; set; }

        public decimal TotalPurchaseInvoices { get; set; }

        public decimal TotalMaterialCost { get; set; }
        public decimal TotalSales { get; set; }

        public decimal GrossProfit { get; set; }

        public decimal MarginPercent { get; set; }

        public List<SalesInvoiceItemViewModel> SalesInvoices { get; set; }
            = new();
        public int totalDeliveredQuantity { get; set; }
    }
}
