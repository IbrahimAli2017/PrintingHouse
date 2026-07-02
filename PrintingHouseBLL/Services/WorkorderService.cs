using Microsoft.Extensions.Logging;
using PrintingHouseBLL.ViewModels;
using PrintingHouseBLL.ViewModels.Common;
using PrintingHouseDAL.Data.UnitOfWork;
using PrintingHouseDAL.Entity;
using PrintingHouseDAL.Entity.Sales;
using PrintingHouseDAL.Enum;
using System;
using System.Collections.Generic;
using System.Linq;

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

        public PagedResult<WorkorderViewModel> GetAll(
    string? q,
    int? clientId,
    WorkOrderStatus? status,
    int page,
    int pageSize)
        {
            try
            {
                var repo = _uow.GetRepository<WorkOrder>();

                var query = repo.GetAll();

                // Search
                if (!string.IsNullOrWhiteSpace(q))
                {
                    query = query.Where(x =>
                        x.WorkOrderNumber.Contains(q) ||
                        x.Title.Contains(q));
                }

                // Customer filter
                if (clientId.HasValue)
                {
                    query = query.Where(x =>
                        x.CustomerId == clientId.Value);
                }

                // Status filter
                if (status.HasValue)
                {
                    query = query.Where(x =>
                        x.Status == status.Value);
                }

                var totalRecords = query.Count();

                var list = query
                    .OrderByDescending(x => x.Id)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                // Load Customers
                var clientIds = list
                    .Select(x => x.CustomerId)
                    .Distinct()
                    .ToList();

                var clients = _uow.GetRepository<Client>()
                    .GetAll(x => clientIds.Contains(x.Id))
                    .ToDictionary(x => x.Id);

                // Load SalesPersons
                var salesIds = list
                    .Where(x => x.SalesPersonId.HasValue)
                    .Select(x => x.SalesPersonId!.Value)
                    .Distinct()
                    .ToList();

                var salesPersons = _uow.GetRepository<SalesPerson>()
                    .GetAll(x => salesIds.Contains(x.Id))
                    .ToDictionary(x => x.Id);

                foreach (var item in list)
                {
                    if (clients.TryGetValue(item.CustomerId, out var customer))
                        item.Customer = customer;

                    if (item.SalesPersonId.HasValue &&
                        salesPersons.TryGetValue(item.SalesPersonId.Value, out var sp))
                        item.SalesPerson = sp;
                }

                return new PagedResult<WorkorderViewModel>
                {
                    Items = list.Select(MapToVm).ToList(),
                    CurrentPage = page,
                    PageSize = pageSize,
                    TotalRecords = totalRecords
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve work orders.");

                return new PagedResult<WorkorderViewModel>
                {
                    Items = new List<WorkorderViewModel>(),
                    CurrentPage = page,
                    PageSize = pageSize,
                    TotalRecords = 0
                };
            }
        }
        public WorkorderViewModel? GetById(int id)
        {
            try
            {
                var repo = _uow.GetRepository<WorkOrder>();
                var ent = repo.GetById(id);
                if (ent is null) return null;
                if (ent.SalesPersonId.HasValue)
                {
                    ent.SalesPerson = _uow
                        .GetRepository<SalesPerson>()
                        .GetById(ent.SalesPersonId.Value);
                }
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
                Notes = vm.Notes??string.Empty,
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
            ent.Notes = vm.Notes??string.Empty;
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
                SalesPersonName = ent.SalesPerson?.Name,
            };
        }

    }
}
