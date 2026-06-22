using PrintingHouseDAL.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseBLL.ViewModels.Sales
{
    public class CreateSalesPersonViewModel
    {
        public int? Id { get; set; }

        [Required(ErrorMessage = "الاسم مطلوب")]
        public string Name { get; set; } = string.Empty;

        public string? Phone { get; set; }

        [Required]
        public CommissionType CommissionType { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal CommissionValue { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
