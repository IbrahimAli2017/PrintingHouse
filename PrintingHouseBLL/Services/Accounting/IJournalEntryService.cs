using PrintingHouseDAL.Entity.Accounting.JournalEntries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseBLL.Services.Accounting
{
    public interface IJournalEntryService
    {
        bool Post(JournalEntry entry);

        bool PostSalesInvoice(int clientLedgerId, int revenueLedgerId, decimal amount, string invoiceNo);

        int PostReceipt(int clientLedgerId, int cashLedgerId, decimal amount, string receiptNo);

        bool PostPurchaseInvoice(int vendorLedgerId, int expenseLedgerId, decimal amount, string invoiceNo);

        int PostVendorPayment(int vendorLedgerId, int cashLedgerId, decimal amount, string paymentNo);
    }
}
