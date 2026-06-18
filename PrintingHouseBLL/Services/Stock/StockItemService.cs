using PrintingHouseBLL.ViewModels.Stock;
using PrintingHouseDAL.Data.UnitOfWork;
using PrintingHouseDAL.Entity.Stock;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseBLL.Services.Stock
{
    public class StockItemService : IStockItemService
    {
        private readonly IUnitOfWork _uow;

        public StockItemService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public List<StockItemViewModel> GetAll()
        {
            var items = _uow.GetRepository<StockItem>()
                            .GetAll()
                            .ToList();

            var transactions = _uow.GetRepository<StockTransaction>()
                                   .GetAll()
                                   .ToList();

            return items.Select(item => new StockItemViewModel
            {
                Id = item.Id,
                Code = item.Code,
                Name = item.Name,
                Category = item.Category,
                Unit = item.Unit,
                Width = item.Width,
                Height = item.Height,
                GSM = item.GSM,
                Notes = item.Notes,

                CurrentStock = transactions
                    .Where(t => t.ItemId == item.Id)
                    .Sum(t => t.QuantityIn - t.QuantityOut)

            }).ToList();
        }

        public StockItemViewModel? GetById(int id)
        {
            var item = _uow.GetRepository<StockItem>()
                           .GetById(id);

            if (item == null)
                return null;

            var stock = _uow.GetRepository<StockTransaction>()
                            .GetAll()
                            .Where(x => x.ItemId == id)
                            .Sum(x => x.QuantityIn - x.QuantityOut);

            return new StockItemViewModel
            {
                Id = item.Id,
                Code = item.Code,
                Name = item.Name,
                Category = item.Category,
                Unit = item.Unit,
                Width = item.Width,
                Height = item.Height,
                GSM = item.GSM,
                Notes = item.Notes,
                CurrentStock = stock
            };
        }

        public void Create(CreateStockItemViewModel vm)
        {
            var item = new StockItem
            {
                Code = vm.Code,
                Name = vm.Name,
                Category = vm.Category,
                Unit = vm.Unit,
                Width = vm.Width,
                Height = vm.Height,
                GSM = vm.GSM,
                Notes = vm.Notes
            };

            _uow.GetRepository<StockItem>().Add(item);

            _uow.Complete();
        }

        public void Update(CreateStockItemViewModel vm)
        {
            var item = _uow.GetRepository<StockItem>()
                           .GetById(vm.Id);

            if (item == null)
                return;

            item.Code = vm.Code;
            item.Name = vm.Name;
            item.Category = vm.Category;
            item.Unit = vm.Unit;
            item.Width = vm.Width;
            item.Height = vm.Height;
            item.GSM = vm.GSM;
            item.Notes = vm.Notes;

            _uow.GetRepository<StockItem>().Update(item);

            _uow.Complete();
        }

        public void Delete(int id)
        {
            var item = _uow.GetRepository<StockItem>()
                           .GetById(id);

            if (item == null)
                return;

            _uow.GetRepository<StockItem>().Delete(item);

            _uow.Complete();
        }
    }
}
