using PrintingHouseBLL.ViewModels.Stock;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseBLL.Services.Stock
{
    public interface IStockTransactionService
    {
        List<StockTransactionViewModel> GetAll();

        List<StockTransactionViewModel> GetByItem(int itemId);

        void Create(CreateStockTransactionViewModel vm);
        public StockTransactionViewModel GetById(int id);

        public void Update(CreateStockTransactionViewModel vm);

        public void Delete(int id);

        decimal GetCurrentStock(int itemId);
    }
}
