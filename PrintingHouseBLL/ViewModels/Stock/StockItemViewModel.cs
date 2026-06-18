using PrintingHouseDAL.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseBLL.ViewModels.Stock
{
    public class StockItemViewModel
    {
        public int Id { get; set; }

        public string Code { get; set; }

        public string Name { get; set; }

        public ItemCategory Category { get; set; }

        public string Unit { get; set; }

        public decimal? Width { get; set; }

        public decimal? Height { get; set; }

        public decimal? GSM { get; set; }

        public decimal CurrentStock { get; set; }

        public string? Notes { get; set; }
    }
}
