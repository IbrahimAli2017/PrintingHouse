using PrintingHouseBLL.ViewModels;
using System.Collections.Generic;

namespace PrintingHouseBLL.Services
{
    public interface IPurchaseInvoiceService
    {
        IEnumerable<PurchaseInvoiceViewModel> GetAll();
        PurchaseInvoiceViewModel? GetById(int id);
        void Create(CreatePurchaseInvoiceViewModel vm);
        void Update(int id, CreatePurchaseInvoiceViewModel vm);
        void Delete(int id);
    }
}
