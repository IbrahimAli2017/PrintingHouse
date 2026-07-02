using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseBLL.ViewModels.VendorStatement
{
    public class VendorStatementTransactionViewModel
    {
        public DateTime Date { get; set; }

        public string ReferenceNo { get; set; } = string.Empty;

        public string TransactionType { get; set; } = string.Empty;

        public decimal Debit { get; set; }

        public decimal Credit { get; set; }

        public decimal RunningBalance { get; set; }
    }
}
