using PrintingHouseDAL.Data.UnitOfWork;
using PrintingHouseDAL.Entity;
using PrintingHouseBLL.ViewModels;
using System.Collections.Generic;
using System.Linq;
using System;
using Microsoft.Extensions.Logging;

namespace PrintingHouseBLL.Services
{
    public class WorkorderService : IWorkorderService
    {
        private readonly IUnitOfWork _uow;
        private readonly Microsoft.Extensions.Logging.ILogger<WorkorderService> _logger;

        public WorkorderService(IUnitOfWork uow, Microsoft.Extensions.Logging.ILogger<WorkorderService> logger)
        {
            _uow = uow;
            _logger = logger;
        }

        public IEnumerable<WorkorderViewModel> GetAll()
        {
            try
            {
                var repo = _uow.GetRepository<WorkOrder>();
                var list = repo.GetAll().ToList();

                var clientsRepo = _uow.GetRepository<Client>();
                var clientIds = list.Select(x => x.CustomerId).Distinct().ToList();
                var clients = clientsRepo.GetAll(v => clientIds.Contains(v.Id)).ToDictionary(v => v.Id, v => v);


                foreach (var ent in list)
                {
                    if (clients.TryGetValue(ent.CustomerId, out var v)) ent.Customer = v;
                }

                return list.Select(MapToVm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get purchase invoices. Ensure migrations are applied and database is reachable.");
                return Enumerable.Empty<WorkorderViewModel>();
            }
        }

        public WorkorderViewModel? GetById(int id)
        {
            try
            {
                var repo = _uow.GetRepository<WorkOrder>();
                var ent = repo.GetById(id);
                if (ent is null) return null;

                // ensure supplier is loaded
                var client = _uow.GetRepository<Client>().GetById(ent.CustomerId);
                if (client is not null) ent.Customer = client;

                return MapToVm(ent);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get purchase invoice by id {Id}", id);
                return null;
            }
        }

        public void Create(CreateWorkorderViewModel vm)
        {
            var ent = new WorkOrder
            {
                CustomerId = vm.CustomerId,
                Description = vm.Description,
                DueDate = vm.DueDate,
                Quantity = vm.Quantity,
                Title = vm.Title,
                WorkOrderDate = vm.WorkOrderDate,
                WorkOrderNumber = vm.WorkOrderNumber,
                Notes = vm.Notes,
                Status = vm.Status,
                SalesPersonId = vm.SalesPersonId
            };

            // If no invoice number supplied, generate one based on max existing Id (best-effort, not gap-free under concurrency)
            if (string.IsNullOrWhiteSpace(ent.WorkOrderNumber))
            {
                var repo = _uow.GetRepository<WorkOrder>();
                var maxId = 0;
                try
                {
                    var all = repo.GetAll();
                    if (all != null && all.Any()) maxId = all.Max(x => x.Id);
                }
                catch
                {
                    // ignore read errors and leave maxId = 0
                }

                var nextId = maxId + 1;
                ent.WorkOrderNumber = $"WO-{nextId:0000}";
                repo.Add(ent);
                _uow.Complete();
            }
            else
            {
                _uow.GetRepository<WorkOrder>().Add(ent);
                _uow.Complete();
            }
        }

        public void Update(int id, CreateWorkorderViewModel vm)
        {
            var ent = _uow.GetRepository<WorkOrder>().GetById(id);
            if (ent is null) return;

            // preserve existing invoice number when vm does not contain it (Create view hides this field)
            if (!string.IsNullOrWhiteSpace(vm.WorkOrderNumber))
            {
                ent.WorkOrderNumber = vm.WorkOrderNumber;
            }
            ent.Quantity = vm.Quantity;
            ent.Notes = vm.Notes;
            ent.Title = vm.Title;
            ent.DueDate = vm.DueDate;
            ent.CustomerId = vm.CustomerId;
            ent.WorkOrderDate = vm.WorkOrderDate;
            ent.Description = vm.Description;
            ent.Status = vm.Status;
            ent.SalesPersonId = vm.SalesPersonId;
            



            _uow.GetRepository<WorkOrder>().Update(ent);
            _uow.Complete();
        }

        public void Delete(int id)
        {
            var ent = _uow.GetRepository<WorkOrder>().GetById(id);
            if (ent is null) return;
            _uow.GetRepository<WorkOrder>().Delete(ent);
            _uow.Complete();
        }

        private WorkorderViewModel MapToVm(WorkOrder ent)
        {
            return new WorkorderViewModel
            {
                Id = ent.Id,
                CustomerId = ent.CustomerId,
                CustomerName = ent.Customer?.Name?? string.Empty,
                Description = ent.Description,
                DueDate = ent.DueDate,
                Quantity = ent.Quantity,
                Title = ent.Title,
                WorkOrderDate = ent.WorkOrderDate,
                WorkOrderNumber= ent.WorkOrderNumber,
                Notes = ent.Notes,
                Status = ent.Status,
                SalesPersonId = ent.SalesPersonId,
            };
        }

    }
}
