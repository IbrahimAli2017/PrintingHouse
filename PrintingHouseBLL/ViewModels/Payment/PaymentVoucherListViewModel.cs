using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseBLL.ViewModels.Payment
{
    public class PaymentVoucherListViewModel
    {
        public int Id { get; set; }

        public string VoucherNumber { get; set; } = string.Empty;

        public DateTime VoucherDate { get; set; }

        public string VendorName { get; set; } = string.Empty;

        public decimal Amount { get; set; }
    }
}
