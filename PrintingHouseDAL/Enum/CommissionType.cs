using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseDAL.Enum
{
    public enum CommissionType
    {
        [Display(Name = "نسبة مئوية")]
        Percentage = 1,

        [Display(Name = "مبلغ ثابت")]
        FixedAmount = 2,
        [Display(Name = "نسبة مئوية للربح")]
        ProfitPercentage = 3,


    }
}
