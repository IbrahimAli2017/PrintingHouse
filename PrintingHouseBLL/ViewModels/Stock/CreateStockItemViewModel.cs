using PrintingHouseDAL.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseBLL.ViewModels.Stock
{
    public class CreateStockItemViewModel
    {
        public int Id { get; set; }

        [Required]
        public string Code { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public ItemCategory Category { get; set; }

        [Required]
        public string Unit { get; set; }

        public decimal? Width { get; set; }

        public decimal? Height { get; set; }

        public decimal? GSM { get; set; }

        public string? Notes { get; set; }
    }
}
