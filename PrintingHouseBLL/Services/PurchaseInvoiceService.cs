using PrintingHouseDAL.Data.UnitOfWork;
using PrintingHouseDAL.Entity;
using PrintingHouseBLL.ViewModels;
using System.Collections.Generic;
using System.Linq;
using System;
using Microsoft.Extensions.Logging;

namespace PrintingHouseBLL.Services
{
    public class PurchaseInvoiceService : IPurchaseInvoiceService
    {
        private readonly IUnitOfWork _uow;
        private readonly Microsoft.Extensions.Logging.ILogger<PurchaseInvoiceService> _logger;

        public PurchaseInvoiceService(IUnitOfWork uow, Microsoft.Extensions.Logging.ILogger<PurchaseInvoiceService> logger)
        {
            _uow = uow;
            _logger = logger;
        }

        public IEnumerable<PurchaseInvoiceViewModel> GetAll()
        {
            try
            {
                var list = _uow.GetRepository<PurchaseInvoice>().GetAll().ToList();
                return list.Select(MapToVm);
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
                var ent = _uow.GetRepository<PurchaseInvoice>().GetById(id);
                if (ent is null) return null;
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
                TotalAmount = vm.Lines.Sum(x => x.Quantity * x.UnitPrice),
                Lines = vm.Lines.Select(l => new PurchaseInvoiceLine
                {
                    Description = l.Description,
                    Quantity = l.Quantity,
                    UnitPrice = l.UnitPrice,
                    LineTotal = l.Quantity * l.UnitPrice,
                    ServiceTypeId = l.ServiceTypeId,
                    PaperType = l.PaperType,
                    Width = l.Width,
                    Height = l.Height,
                    GSM = l.GSM,
                    UnitsCount = l.UnitsCount
                }).ToList()
            };

            _uow.GetRepository<PurchaseInvoice>().Add(ent);
            _uow.Complete();
        }

        public void Update(int id, CreatePurchaseInvoiceViewModel vm)
        {
            var ent = _uow.GetRepository<PurchaseInvoice>().GetById(id);
            if (ent is null) return;

            ent.InvoiceNumber = vm.InvoiceNumber;
            ent.SupplierId = vm.SupplierId;
            ent.InvoiceDate = vm.InvoiceDate;
            ent.InvoiceTypeId = vm.InvoiceTypeId;
            ent.Notes = vm.Notes;

            // naive approach: remove existing lines and add new ones
            foreach (var l in ent.Lines.ToList())
            {
                _uow.GetRepository<PurchaseInvoiceLine>().Delete(l);
            }

            ent.Lines = vm.Lines.Select(l => new PurchaseInvoiceLine
            {
                Description = l.Description,
                Quantity = l.Quantity,
                UnitPrice = l.UnitPrice,
                LineTotal = l.Quantity * l.UnitPrice,
                ServiceTypeId = l.ServiceTypeId,
                PaperType = l.PaperType,
                Width = l.Width,
                Height = l.Height,
                GSM = l.GSM,
                UnitsCount = l.UnitsCount
            }).ToList();

            ent.TotalAmount = ent.Lines.Sum(x => x.LineTotal);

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
                InvoiceDate = ent.InvoiceDate,
                SupplierId = ent.SupplierId,
                InvoiceTypeId = ent.InvoiceTypeId,
                TotalAmount = ent.TotalAmount,
                Notes = ent.Notes,
                Lines = ent.Lines?.Select(l => new PurchaseInvoiceLineViewModel
                {
                    Id = l.Id,
                    Description = l.Description,
                    Quantity = l.Quantity,
                    UnitPrice = l.UnitPrice,
                    LineTotal = l.LineTotal,
                    ServiceTypeId = l.ServiceTypeId,
                    PaperType = l.PaperType,
                    Width = l.Width,
                    Height = l.Height,
                    GSM = l.GSM,
                    UnitsCount = l.UnitsCount
                }).ToList() ?? new List<PurchaseInvoiceLineViewModel>()
            };
        }
    }
}
