using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseBLL.ViewModels.VendorStatement
{
    public class VendorStatementViewModel
    {
        public int VendorId { get; set; }

        public string VendorName { get; set; } = string.Empty;

        public decimal TotalPurchases { get; set; }

        public decimal TotalPayments { get; set; }

        public decimal Balance { get; set; }

        public List<VendorStatementTransactionViewModel> Transactions { get; set; }
            = new();
    }
}
