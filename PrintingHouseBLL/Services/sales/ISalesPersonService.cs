using PrintingHouseBLL.ViewModels.Sales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseBLL.Services.sales
{
    public interface ISalesPersonService
    {
        List<SalesPersonViewModel> GetAll();

        SalesPersonViewModel? GetById(int id);

        void Create(CreateSalesPersonViewModel vm);

        void Update(CreateSalesPersonViewModel vm);

        void Delete(int id);
    }
}
