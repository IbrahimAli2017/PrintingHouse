namespace PrintingHouseBLL.ViewModels.Receipt
{
    public class ReceiptViewModel
    {
        public int Id { get; set; }

        public string VoucherNumber { get; set; } = string.Empty;

        public DateTime Date { get; set; }

        public string ClientName { get; set; } = string.Empty;

        public string CashAccountName { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public string? Notes { get; set; }
    }
}