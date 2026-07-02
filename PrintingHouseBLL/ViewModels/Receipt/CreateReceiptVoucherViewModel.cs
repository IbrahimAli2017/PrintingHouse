using System.ComponentModel.DataAnnotations;

namespace PrintingHouseBLL.ViewModels.Receipt
{
    public class CreateReceiptVoucherViewModel
    {
        public int Id { get; set; }


        [Required]
        public DateTime Date { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "العميل مطلوب")]
        public int ClientId { get; set; }

        [Required(ErrorMessage = "المبلغ مطلوب")]
        [Range(0.01, double.MaxValue)]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "الحساب النقدي مطلوب")]
        public int CashLedgerAccountId { get; set; }

        public string? Notes { get; set; }
    }
}