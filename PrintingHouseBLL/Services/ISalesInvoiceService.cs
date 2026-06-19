using PrintingHouseBLL.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseBLL.Services
{
    public interface ISalesInvoiceService
    {
        List<SalesInvoiceViewModel> GetAll();

        SalesInvoiceDetailsViewModel? GetById(int id);

        void Create(CreateSalesInvoiceViewModel vm);

        void Update(CreateSalesInvoiceViewModel vm);

        void Delete(int id);

        SalesInvoiceItemViewModel? GetSalesInvoiceItem(int id);
    }
}
