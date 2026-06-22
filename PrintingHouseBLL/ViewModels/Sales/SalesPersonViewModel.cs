using PrintingHouseDAL.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseBLL.ViewModels.Sales
{
    public class SalesPersonViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string? Phone { get; set; }

        public CommissionType CommissionType { get; set; }

        public decimal CommissionValue { get; set; }

        public bool IsActive { get; set; }

        public string CommissionText =>
            CommissionType == CommissionType.FixedAmount
            ? $"{CommissionValue:N2} جنيه"
            : $"{CommissionValue:N2}%";
    }
}
