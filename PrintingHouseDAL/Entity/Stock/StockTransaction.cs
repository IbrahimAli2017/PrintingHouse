using PrintingHouseDAL.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseDAL.Entity.Stock
{
    public class StockTransaction : BaseEntity
    {
        public int ItemId { get; set; }
        public StockItem Item { get; set; }

        public DateTime TransactionDate { get; set; }

        public StockTransactionType Type { get; set; }

        public decimal QuantityIn { get; set; }

        public decimal QuantityOut { get; set; }

        public decimal UnitCost { get; set; }

        public string? ReferenceNo { get; set; }

        public int? WorkOrderId { get; set; }

        public WorkOrder? WorkOrder { get; set; }

        public string? Notes { get; set; }
    }
}
