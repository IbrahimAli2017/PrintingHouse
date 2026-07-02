using PrintingHouseBLL.Services.Accounting;
using PrintingHouseBLL.ViewModels;
using PrintingHouseDAL.Data.UnitOfWork;
using PrintingHouseDAL.Entity;
using PrintingHouseDAL.Entity.Accounting.LedgerAccounts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseBLL.Services
{
    public class SalesInvoiceService : ISalesInvoiceService
    {
        private readonly IUnitOfWork _uow;
        private readonly IJournalEntryService _journalEntryService;

        public SalesInvoiceService(
            IUnitOfWork unitOfWork,
            IJournalEntryService journalEntryService)
        {
            _uow = unitOfWork;
            _journalEntryService = journalEntryService;
        }

        public List<SalesInvoiceViewModel> GetAll()
        {
            var invoices = _uow
                .GetRepository<SalesInvoice>()
                .GetAll()
                .OrderByDescending(x => x.InvoiceDate)
                .ToList();

            var customers = _uow
                .GetRepository<Client>()
                .GetAll()
                .ToDictionary(x => x.Id);

            return invoices.Select(x => new SalesInvoiceViewModel
            {
                Id = x.Id,
                InvoiceNumber = x.InvoiceNumber,
                InvoiceDate = x.InvoiceDate,
                CustomerId = x.CustomerId,
                CustomerName = customers.ContainsKey(x.CustomerId)
                    ? customers[x.CustomerId].Name
                    : "",
                TotalAmount = x.TotalAmount,
                Notes = x.Notes
            }).ToList();
        }

        public SalesInvoiceDetailsViewModel? GetById(int id)
        {
            var invoice = _uow
                .GetRepository<SalesInvoice>()
                .GetAll()
                .FirstOrDefault(x => x.Id == id);

            if (invoice == null)
                return null;

            var customer = _uow
                .GetRepository<Client>()
                .GetById(invoice.CustomerId);

            var workOrders = _uow
                .GetRepository<WorkOrder>()
                .GetAll()
                .ToDictionary(x => x.Id);

            var items = _uow
                .GetRepository<SalesInvoiceItem>()
                .GetAll()
                .Where(x => x.SalesInvoiceId == invoice.Id)
                .ToList();

            return new SalesInvoiceDetailsViewModel
            {
                Id = invoice.Id,
                InvoiceNumber = invoice.InvoiceNumber,
                InvoiceDate = invoice.InvoiceDate,
                CustomerId = invoice.CustomerId,
                CustomerName = customer?.Name ?? "",
                TotalAmount = invoice.TotalAmount,
                Notes = invoice.Notes,
                Items = items.Select(x => new SalesInvoiceItemViewModel
                {
                    Id = x.Id,
                    WorkOrderId = x.WorkOrderId,
                    WorkOrderNumber =
                        x.WorkOrderId.HasValue &&
                        workOrders.ContainsKey(x.WorkOrderId.Value)
                            ? workOrders[x.WorkOrderId.Value].WorkOrderNumber
                            : "",

                    Description = x.Description,
                    Quantity = x.Quantity,
                    UnitPrice = x.UnitPrice,
                    Total = x.Quantity * x.UnitPrice
                }).ToList()
            };
        }

        public void Create(CreateSalesInvoiceViewModel vm)
        {
            
            var invoice = new SalesInvoice
            {
                InvoiceNumber = vm.InvoiceNumber,
                InvoiceDate = vm.InvoiceDate,
                CustomerId = vm.CustomerId,
                Notes = vm.Notes,
                TotalAmount = vm.Items.Sum(x => x.Quantity * x.UnitPrice)
            };

            _uow
                .GetRepository<SalesInvoice>()
                .Add(invoice);

            _uow.Complete();

            foreach (var item in vm.Items)
            {
                var invoiceItem = new SalesInvoiceItem
                {
                    SalesInvoiceId = invoice.Id,
                    WorkOrderId = item.WorkOrderId,
                    Description = item.Description,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                };

                _uow
                    .GetRepository<SalesInvoiceItem>()
                    .Add(invoiceItem);
            }

            _uow.Complete();
            var client = _uow.GetRepository<Client>()
                .GetById(vm.CustomerId);
            var revenueAccount = _uow.GetRepository<LedgerAccount>()
                .GetAll(x => x.AccountType == AccountType.Revenue)
                .FirstOrDefault();
            // 3. Post Journal Entry
            _journalEntryService.PostSalesInvoice(
                client.LedgerAccountId,
                revenueAccount.Id,
                invoice.TotalAmount,
                invoice.InvoiceNumber
            );

        }

        public void Update(CreateSalesInvoiceViewModel vm)
        {
            var invoice = _uow
                .GetRepository<SalesInvoice>()
                .GetById(vm.Id);

            if (invoice == null)
                return;

            invoice.InvoiceNumber = vm.InvoiceNumber;
            invoice.InvoiceDate = vm.InvoiceDate;
            invoice.CustomerId = vm.CustomerId;
            invoice.Notes = vm.Notes;
            invoice.TotalAmount =
                vm.Items.Sum(x => x.Quantity * x.UnitPrice);

            _uow
                .GetRepository<SalesInvoice>()
                .Update(invoice);

            var oldItems = _uow
                .GetRepository<SalesInvoiceItem>()
                .GetAll()
                .Where(x => x.SalesInvoiceId == invoice.Id)
                .ToList();

            foreach (var item in oldItems)
            {
                _uow
                    .GetRepository<SalesInvoiceItem>()
                    .Delete(item);
            }

            foreach (var item in vm.Items)
            {
                _uow
                    .GetRepository<SalesInvoiceItem>()
                    .Add(new SalesInvoiceItem
                    {
                        SalesInvoiceId = invoice.Id,
                        WorkOrderId = item.WorkOrderId,
                        Description = item.Description,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice
                    });
            }

            _uow.Complete();
        }

        public void Delete(int id)
        {
            var invoice = _uow
                .GetRepository<SalesInvoice>()
                .GetById(id);

            if (invoice == null)
                return;

            var items = _uow
                .GetRepository<SalesInvoiceItem>()
                .GetAll()
                .Where(x => x.SalesInvoiceId == id)
                .ToList();

            foreach (var item in items)
            {
                _uow
                    .GetRepository<SalesInvoiceItem>()
                    .Delete(item);
            }

            _uow
                .GetRepository<SalesInvoice>()
                .Delete(invoice);

            _uow.Complete();
        }
        public SalesInvoiceItemViewModel? GetSalesInvoiceItem(int id)
        {
            var item = _uow
                .GetRepository<SalesInvoiceItem>()
                .GetById(id);
            if (item == null)
                return null;
            var workOrder = item.WorkOrderId.HasValue
                ? _uow.GetRepository<WorkOrder>().GetById(item.WorkOrderId.Value)
                : null;
            var invoice = _uow.GetRepository<SalesInvoice>().GetById(item.SalesInvoiceId);
            return new SalesInvoiceItemViewModel
            {
                Id = item.Id,
                WorkOrderId = item.WorkOrderId,
                WorkOrderNumber = workOrder?.WorkOrderNumber ?? "",
                Description = item.Description,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                Total = item.Quantity * item.UnitPrice,
                SalesInvoiceInfo = invoice

            };
        }
    }
}
