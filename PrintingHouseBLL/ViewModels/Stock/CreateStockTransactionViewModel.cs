using PrintingHouseDAL.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseBLL.ViewModels.Stock
{
    public class CreateStockTransactionViewModel
    {
        public int Id { get; set; }

        [Required]
        public int ItemId { get; set; }

        [Required]
        public StockTransactionType Type { get; set; }

        [Required]
        public DateTime TransactionDate { get; set; }
            = DateTime.Today;

        [Required]
        public decimal Quantity { get; set; }

        [Required]
        public decimal UnitCost { get; set; }

        public int? WorkOrderId { get; set; }

        public string? ReferenceNo { get; set; }

        public string? Notes { get; set; }
        
    }
}
