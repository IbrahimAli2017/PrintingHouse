using PrintingHouseBLL.ViewModels.Stock;
using PrintingHouseDAL.Data.UnitOfWork;
using PrintingHouseDAL.Entity;
using PrintingHouseDAL.Entity.Stock;
using PrintingHouseDAL.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseBLL.Services.Stock
{
    public class StockTransactionService : IStockTransactionService
    {
        private readonly IUnitOfWork _uow;

        public StockTransactionService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public List<StockTransactionViewModel> GetAll()
        {
            var transactions = _uow
                .GetRepository<StockTransaction>()
                .GetAll()
                .OrderByDescending(x => x.TransactionDate)
                .ToList();

            var items = _uow
                .GetRepository<StockItem>()
                .GetAll()
                .ToDictionary(x => x.Id);

            var workOrders = _uow
                .GetRepository<WorkOrder>()
                .GetAll()
                .ToDictionary(x => x.Id);

            return transactions.Select(x => new StockTransactionViewModel
            {
                Id = x.Id,
                TransactionDate = x.TransactionDate,
                ItemName = items.ContainsKey(x.ItemId)
                    ? items[x.ItemId].Name
                    : "",

                Type = x.Type,

                QuantityIn = x.QuantityIn,
                QuantityOut = x.QuantityOut,

                UnitCost = x.UnitCost,

                ReferenceNo = x.ReferenceNo,

                WorkOrderNumber =
                    x.WorkOrderId.HasValue &&
                    workOrders.ContainsKey(x.WorkOrderId.Value)
                        ? workOrders[x.WorkOrderId.Value].WorkOrderNumber
                        : "",

                Notes = x.Notes
            }).ToList();
        }

        public List<StockTransactionViewModel> GetByItem(int itemId)
        {
            return GetAll()
                .Where(x => x.Id == itemId)
                .ToList();
        }

        public decimal GetCurrentStock(int itemId)
        {
            return _uow
                .GetRepository<StockTransaction>()
                .GetAll()
                .Where(x => x.ItemId == itemId)
                .Sum(x => x.QuantityIn - x.QuantityOut);
        }

        public void Create(CreateStockTransactionViewModel vm)
        {
            var transaction = new StockTransaction
            {
                ItemId = vm.ItemId,
                TransactionDate = vm.TransactionDate,
                Type = vm.Type,
                UnitCost = vm.UnitCost,
                WorkOrderId = vm.WorkOrderId,
                ReferenceNo = vm.ReferenceNo,
                Notes = vm.Notes
            };

            switch (vm.Type)
            {
                case StockTransactionType.OpeningBalance:
                case StockTransactionType.PurchaseReceipt:
                case StockTransactionType.WorkOrderReturn:
                case StockTransactionType.FinishedGoodsReceipt:

                    transaction.QuantityIn = vm.Quantity;
                    transaction.QuantityOut = 0;
                    break;

                case StockTransactionType.WorkOrderIssue:
                case StockTransactionType.StockAdjustment:

                    transaction.QuantityOut = vm.Quantity;
                    transaction.QuantityIn = 0;
                    break;
            }

            _uow.GetRepository<StockTransaction>()
                .Add(transaction);

            _uow.Complete();
        }
        public StockTransactionViewModel? GetById(int id)
        {
            var entity = _uow
                .GetRepository<StockTransaction>()
                .GetAll()
                .FirstOrDefault(x => x.Id == id);

            if (entity == null)
                return null;

            var item = _uow
                .GetRepository<StockItem>()
                .GetAll()
                .FirstOrDefault(x => x.Id == entity.ItemId);

            var workOrder = entity.WorkOrderId.HasValue
                ? _uow.GetRepository<WorkOrder>()
                    .GetAll()
                    .FirstOrDefault(x => x.Id == entity.WorkOrderId.Value)
                : null;

            return new StockTransactionViewModel
            {
                Id = entity.Id,
                ItemName = item?.Name ?? "",

                TransactionDate = entity.TransactionDate,
                Type = entity.Type,

                QuantityIn = entity.QuantityIn,
                QuantityOut = entity.QuantityOut,

                UnitCost = entity.UnitCost,

                WorkOrderId = entity.WorkOrderId,
                WorkOrderNumber = workOrder?.WorkOrderNumber,

                ReferenceNo = entity.ReferenceNo,
                Notes = entity.Notes
            };
        }
        public void Update(CreateStockTransactionViewModel vm)
        {
            var entity = _uow
                .GetRepository<StockTransaction>()
                .GetById(vm.Id);

            if (entity == null)
                return;

            entity.ItemId = vm.ItemId;
            entity.TransactionDate = vm.TransactionDate;
            entity.Type = vm.Type;
            entity.UnitCost = vm.UnitCost;
            entity.WorkOrderId = vm.WorkOrderId;
            entity.ReferenceNo = vm.ReferenceNo;
            entity.Notes = vm.Notes;

            entity.QuantityIn = 0;
            entity.QuantityOut = 0;

            switch (vm.Type)
            {
                case StockTransactionType.OpeningBalance:
                case StockTransactionType.PurchaseReceipt:
                case StockTransactionType.WorkOrderReturn:
                case StockTransactionType.FinishedGoodsReceipt:

                    entity.QuantityIn = vm.Quantity;
                    break;

                case StockTransactionType.WorkOrderIssue:
                case StockTransactionType.StockAdjustment:

                    entity.QuantityOut = vm.Quantity;
                    break;
            }

            _uow.GetRepository<StockTransaction>()
                .Update(entity);

            _uow.Complete();
        }
        public void Delete(int id)
        {
            var entity = _uow
                .GetRepository<StockTransaction>()
                .GetById(id);

            if (entity == null)
                return;

            _uow.GetRepository<StockTransaction>()
                .Delete(entity);

            _uow.Complete();
        }
    }

}
