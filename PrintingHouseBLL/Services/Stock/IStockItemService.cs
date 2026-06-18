using PrintingHouseBLL.ViewModels.Stock;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseBLL.Services.Stock
{
    public interface IStockItemService
    {
        List<StockItemViewModel> GetAll();

        StockItemViewModel? GetById(int id);

        void Create(CreateStockItemViewModel vm);

        void Update(CreateStockItemViewModel vm);

        void Delete(int id);
    }
}
