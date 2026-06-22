using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseDAL.Enum
{
    public enum ItemCategory
    {
        [Display(Name = "ورق")]
        Paper = 1,


        [Display(Name = "غراء")]
        Glue = 2,


        [Display(Name = "سلوفان")]
        Lamination = 5,


        [Display(Name = "مستهلكات")]
        Consumable = 8,

    }
    public enum StockTransactionType
    {

        [Display(Name = "رصيد افتتاحى")]
        OpeningBalance = 1,

        [Display(Name = "اذن اضافة")]
        PurchaseReceipt = 2,

        [Display(Name = "اذن صرف لامر شغل")]
        WorkOrderIssue = 3,

        [Display(Name = "اذن مرتجع لامر شغل")]
        WorkOrderReturn = 4,

        [Display(Name = "تسوية")]
        StockAdjustment = 5,

        [Display(Name = "بيع منتج")]
        FinishedGoodsReceipt = 6,
    }
    public enum WorkOrderStatus
    {
        [Display(Name = "تحت التجهيز")]
        Draft = 1,
        [Display(Name = "تحت التنفيذ")]
        InProduction = 2,
        [Display(Name = "منتهى")]
        Completed = 3,
        [Display(Name = "تم التسليم")]
        Delivered = 4,
        [Display(Name = "ملغى")]
        Cancelled = 5
    }

}
