using Microsoft.Extensions.Logging;
using PrintingHouseBLL.Services.Accounting;
using PrintingHouseBLL.ViewModels;
using PrintingHouseDAL.Data.UnitOfWork;
using PrintingHouseDAL.Entity;
using PrintingHouseDAL.Entity.Accounting.LedgerAccounts;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PrintingHouseBLL.Services
{
    public class PurchaseInvoiceService : IPurchaseInvoiceService
    {
        private readonly IUnitOfWork _uow;
        private readonly Microsoft.Extensions.Logging.ILogger<PurchaseInvoiceService> _logger;
        private readonly IJournalEntryService _journalEntryService;

        public PurchaseInvoiceService(IUnitOfWork uow,IJournalEntryService journalEntryService)
        {
            _uow = uow;
            _journalEntryService = journalEntryService;
        }

        public IEnumerable<PurchaseInvoiceViewModel> GetAll()
        {
            try
            {
                var repo = _uow.GetRepository<PurchaseInvoice>();
                var list = repo.GetAll().ToList();

                // load vendors for mapping to avoid N+1 queries
                var vendorRepo = _uow.GetRepository<PrintingHouseDAL.Entity.Vendor>();
                var vendorIds = list.Select(x => x.SupplierId).Distinct().ToList();
                var vendors = vendorRepo.GetAll(v => vendorIds.Contains(v.Id)).ToDictionary(v => v.Id, v => v);
                
                var workorderRepo = _uow.GetRepository<PrintingHouseDAL.Entity.WorkOrder>();
                var workorderIds = list.Select(x => x.WorkOrderId).Distinct().ToList();
                var workorders = workorderRepo.GetAll(v => workorderIds.Contains(v.Id)).ToDictionary(v => v.Id, v => v);

                var invoiceTypeRepo = _uow.GetRepository<PrintingHouseDAL.Entity.InvoiceType>();
                var invoiceTypeIds = list.Select(x => x.InvoiceTypeId).Distinct().ToList();
                var invoiceTypes = invoiceTypeRepo.GetAll(v => invoiceTypeIds.Contains(v.Id)).ToDictionary(v => v.Id, v => v);

                foreach (var ent in list)
                {
                    if (invoiceTypes.TryGetValue(ent.InvoiceTypeId, out var x)) ent.InvoiceType = x;
                    if (vendors.TryGetValue(ent.SupplierId, out var v)) ent.Supplier = v;
                    if (ent.WorkOrderId.HasValue &&
        workorders.TryGetValue(ent.WorkOrderId.Value, out var a))
                    {
                        ent.WorkOrder = a;
                    }
                    
                }
                foreach (var ent in list)
                {
                    if (vendors.TryGetValue(ent.SupplierId, out var v)) ent.Supplier = v;
                }

                foreach (var ent in list)
                {
                    if (invoiceTypes.TryGetValue(ent.InvoiceTypeId, out var x)) ent.InvoiceType = x;
                }
                var newList = list.Select(MapToVm);


                return newList;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get purchase invoices. Ensure migrations are applied and database is reachable.");
                return Enumerable.Empty<PurchaseInvoiceViewModel>();
            }
        }

        public PurchaseInvoiceViewModel? GetById(int id)
        {
            try
            {
                var repo = _uow.GetRepository<PurchaseInvoice>();
                var ent = repo.GetById(id);
                if (ent is null) return null;

                // ensure supplier is loaded
                var vendor = _uow.GetRepository<PrintingHouseDAL.Entity.Vendor>().GetById(ent.SupplierId);
                if (vendor is not null) ent.Supplier = vendor;
                var invoiceType = _uow.GetRepository<PrintingHouseDAL.Entity.InvoiceType>().GetById(ent.InvoiceTypeId);
                if (invoiceType is not null) ent.InvoiceType = invoiceType;

                // load lines explicitly (GenericRepository.GetById doesn't include navigation collections)
                var lineRepo = _uow.GetRepository<PurchaseInvoiceItem>();
                var lines = lineRepo.GetAll(l => l.PurchaseInvoiceId == id).ToList();
                ent.Items = lines;

                return MapToVm(ent);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get purchase invoice by id {Id}", id);
                return null;
            }
        }

        public void Create(CreatePurchaseInvoiceViewModel vm)
        {
            var ent = new PurchaseInvoice
            {
                InvoiceNumber = vm.InvoiceNumber,
                SupplierId = vm.SupplierId,
                InvoiceDate = vm.InvoiceDate,
                InvoiceTypeId = vm.InvoiceTypeId,
                Notes = vm.Notes,
                WorkOrderId = vm.WorkOrderId,
                TotalAmount = vm.Items.Sum(x => x.Quantity * x.UnitPrice),
                Items = vm.Items.Select(l => new PurchaseInvoiceItem
                {
                    Description = l.Description,
                    Quantity = l.Quantity,
                    UnitPrice = l.UnitPrice,
                    Total = l.Quantity * l.UnitPrice,
                }).ToList()
            };

            // If no invoice number supplied, generate one based on max existing Id (best-effort, not gap-free under concurrency)
            if (string.IsNullOrWhiteSpace(ent.InvoiceNumber))
            {
                var repo = _uow.GetRepository<PurchaseInvoice>();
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
                ent.InvoiceNumber = $"PI-{nextId:0000}";
                repo.Add(ent);
                _uow.Complete();
            }
            else
            {
                _uow.GetRepository<PurchaseInvoice>().Add(ent);
                _uow.Complete();
            }
            var vendor = _uow.GetRepository<Vendor>()
            .GetById(vm.SupplierId);

            var expenseAccount = _uow.GetRepository<LedgerAccount>()
                .GetAll(x => x.AccountType == AccountType.Expense)
                .FirstOrDefault();

            if (vendor == null || expenseAccount == null)
                return ;

            _journalEntryService.PostPurchaseInvoice(
                vendor.LedgerAccountId,
                expenseAccount.Id,
                ent.TotalAmount,
                ent.InvoiceNumber
            );
        }

        public void Update(int id, CreatePurchaseInvoiceViewModel vm)
        {
            var ent = _uow.GetRepository<PurchaseInvoice>().GetById(id);
            if (ent is null) return;

            // preserve existing invoice number when vm does not contain it (Create view hides this field)
            if (!string.IsNullOrWhiteSpace(vm.InvoiceNumber))
            {
                ent.InvoiceNumber = vm.InvoiceNumber;
            }
            ent.SupplierId = vm.SupplierId;
            ent.InvoiceDate = vm.InvoiceDate;
            ent.InvoiceTypeId = vm.InvoiceTypeId;
            ent.Notes = vm.Notes;

            // naive approach: remove existing lines (load from repository to avoid null navigation) and add new ones
            var lineRepo = _uow.GetRepository<PurchaseInvoiceItem>();
            var existingLines = lineRepo.GetAll(l => l.PurchaseInvoiceId == id).ToList();
            foreach (var l in existingLines)
            {
                lineRepo.Delete(l);
            }

            ent.Items = vm.Items.Select(l => new PurchaseInvoiceItem
            {
                Description = l.Description,
                Quantity = l.Quantity,
                UnitPrice = l.UnitPrice,
                Total = l.Quantity * l.UnitPrice,
            }).ToList();

            ent.TotalAmount = ent.Items.Sum(x => x.Total);

            _uow.GetRepository<PurchaseInvoice>().Update(ent);
            _uow.Complete();
        }

        public void Delete(int id)
        {
            var ent = _uow.GetRepository<PurchaseInvoice>().GetById(id);
            if (ent is null) return;
            _uow.GetRepository<PurchaseInvoice>().Delete(ent);
            _uow.Complete();
        }

        private PurchaseInvoiceViewModel MapToVm(PurchaseInvoice ent)
        {
            return new PurchaseInvoiceViewModel
            {
                Id = ent.Id,
                InvoiceNumber = ent.InvoiceNumber,
                SupplierName = ent.Supplier?.Name ?? string.Empty,
                InvoiceTypeName = ent.InvoiceType?.Name??string.Empty,
                InvoiceDate = ent.InvoiceDate,
                SupplierId = ent.SupplierId,
                InvoiceTypeId = ent.InvoiceTypeId,
                TotalAmount = ent.TotalAmount,
                Notes = ent.Notes,
                WorkOrderId = ent.WorkOrderId,
                WorkOrderNumber = ent.WorkOrder != null? ent.WorkOrder.WorkOrderNumber: null,
                Items = ent.Items?.Select(l => new PurchaseInvoiceItemViewModel
                {
                    Id = l.Id,
                    Description = l.Description,
                    Quantity = l.Quantity,
                    UnitPrice = l.UnitPrice,
                    Total = l.Total,
                }).ToList() ?? new List<PurchaseInvoiceItemViewModel>()
            };
        }
    }
}
