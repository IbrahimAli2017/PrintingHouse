using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseBLL.ViewModels.Payment
{
    public class UpdatePaymentVoucherViewModel
    {
        public int Id { get; set; }

        [Required]
        public int VendorId { get; set; }

        [Required]
        public decimal Amount { get; set; }

        [Required]
        public int CashLedgerAccountId { get; set; }

        [Required]
        public DateTime Date { get; set; }

        public string? Notes { get; set; }

    }
}
