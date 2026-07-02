using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseBLL.ViewModels.Receipt
{
    public class UpdateReceiptVoucherViewModel
    {
        public int Id { get; set; }

        public string VoucherNumber { get; set; } = string.Empty;

        public DateTime Date { get; set; }

        public int ClientId { get; set; }

        public decimal Amount { get; set; }

        public int CashLedgerAccountId { get; set; }

        public string? Notes { get; set; }
    }
}
