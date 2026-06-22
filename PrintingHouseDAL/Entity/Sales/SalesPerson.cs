using PrintingHouseDAL.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseDAL.Entity.Sales
{
    public class SalesPerson:BaseEntity
    {

        public string Name { get; set; } = string.Empty;

        public string? Phone { get; set; }

        /// <summary>
        /// Percentage or Fixed Amount
        /// </summary>
        public CommissionType CommissionType { get; set; }
            = CommissionType.Percentage;

        /// <summary>
        /// 5 = 5%
        /// 500 = 500 EGP
        /// </summary>
        public decimal CommissionValue { get; set; }

        public bool IsActive { get; set; } = true;

    }
}
