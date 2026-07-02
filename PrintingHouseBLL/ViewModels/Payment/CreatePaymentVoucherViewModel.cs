using System;
using System.ComponentModel.DataAnnotations;

namespace PrintingHouseBLL.ViewModels.Payment
{
    public class CreatePaymentVoucherViewModel
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int VendorId { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Amount { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int CashLedgerAccountId { get; set; }

        public DateTime Date { get; set; } = DateTime.Today;

        public string? Notes { get; set; }
    }
}