using PrintingHouseDAL.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseBLL.ViewModels.Stock
{
    public class StockTransactionViewModel
    {
        public int Id { get; set; }

        public DateTime TransactionDate { get; set; }

        public string ItemName { get; set; }

        public StockTransactionType Type { get; set; }

        public decimal QuantityIn { get; set; }

        public decimal QuantityOut { get; set; }

        public decimal UnitCost { get; set; }

        public decimal TotalCost =>
            (QuantityIn > 0 ? QuantityIn : QuantityOut) * UnitCost;

        public string? ReferenceNo { get; set; }

        public string? WorkOrderNumber { get; set; }
        public int? WorkOrderId { get; set; }

        public string? Notes { get; set; }
        public string TypeName
        {
            get
            {
                var member = Type.GetType()
                    .GetMember(Type.ToString())
                    .FirstOrDefault();

                var display = member?
                    .GetCustomAttribute<DisplayAttribute>();

                return display?.Name ?? Type.ToString();
            }
        }
    }
}
