using PrintingHouseDAL.Entity.Sales;
using PrintingHouseDAL.Entity.Stock;
using PrintingHouseDAL.Enum;
using PrintingHouseDAL.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseDAL.Entity
{
    public class WorkOrder  : BaseEntity
    {


        public string WorkOrderNumber { get; set; }

        public DateTime WorkOrderDate { get; set; }

        public int CustomerId { get; set; }
        public Client Customer { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public DateTime? DueDate { get; set; }

        public decimal Quantity { get; set; }
        public string Notes { get; set; } = string.Empty;
        public WorkOrderStatus Status { get; set; }
        = WorkOrderStatus.Draft;

        public ICollection<PurchaseInvoice> PurchaseInvoices { get; set; }
        = new List<PurchaseInvoice>();
        public ICollection<StockTransaction> StockTransactions { get; set; }
        = new List<StockTransaction>();
        public ICollection<SalesInvoiceItem> SalesInvoiceItems { get; set; }
        = new List<SalesInvoiceItem>();
        public int? SalesPersonId { get; set; }

        public SalesPerson? SalesPerson { get; set; }

    }
}
