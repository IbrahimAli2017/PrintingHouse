using PrintingHouseBLL.ViewModels.Sales;
using PrintingHouseDAL.Data.UnitOfWork;
using PrintingHouseDAL.Entity.Sales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseBLL.Services.sales
{
    public class SalesPersonService : ISalesPersonService
    {
        private readonly IUnitOfWork _uow;

        public SalesPersonService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public List<SalesPersonViewModel> GetAll()
        {
            return _uow
                .GetRepository<SalesPerson>()
                .GetAll()
                .Select(x => new SalesPersonViewModel
                {
                    Id = x.Id,
                    Name = x.Name,
                    Phone = x.Phone,
                    CommissionValue = x.CommissionValue,
                    CommissionType = x.CommissionType,
                    IsActive = x.IsActive
                })
                .ToList();
        }

        public SalesPersonViewModel? GetById(int id)
        {
            return GetAll()
                .FirstOrDefault(x => x.Id == id);
        }

        public void Create(CreateSalesPersonViewModel vm)
        {
            var entity = new SalesPerson
            {
                Name = vm.Name,
                Phone = vm.Phone,
                CommissionValue = vm.CommissionValue,
                CommissionType = vm.CommissionType,
                IsActive = vm.IsActive
            };

            _uow.GetRepository<SalesPerson>()
                .Add(entity);

            _uow.Complete();
        }

        public void Update(CreateSalesPersonViewModel vm)
        {
            var entity = _uow
                .GetRepository<SalesPerson>()
                .GetById(vm.Id.Value);

            if (entity == null)
                return;

            entity.Name = vm.Name;
            entity.Phone = vm.Phone;
            entity.CommissionValue = vm.CommissionValue;
            entity.CommissionType = vm.CommissionType;
            entity.IsActive = vm.IsActive;
            entity.UpdatedAt = DateTime.Now;

            _uow.GetRepository<SalesPerson>()
                .Update(entity);

            _uow.Complete();
        }

        public void Delete(int id)
        {
            var entity = _uow
                .GetRepository<SalesPerson>()
                .GetById(id);

            if (entity == null)
                return;

            _uow.GetRepository<SalesPerson>()
                .Delete(entity);

            _uow.Complete();
        }
    }
}
