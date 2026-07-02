using AutoMapper;
using PrintingHouseBLL.ViewModels.Receipt;
using PrintingHouseDAL.Data.UnitOfWork;
using PrintingHouseDAL.Entity;
using PrintingHouseDAL.Entity.Accounting;
using PrintingHouseDAL.Entity.Accounting.LedgerAccounts;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseBLL.Services.Accounting
{
    public class ReceiptService : IReceiptService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IJournalEntryService _journal;
        private readonly IMapper _mapper;
        
        public ReceiptService(IUnitOfWork unitOfWork, IJournalEntryService journal, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _journal = journal;
            _mapper = mapper;
        }

        public bool ReceiveFromClient(ReceiptVoucher voucher)
        {
            try
            {
                var client = _unitOfWork.GetRepository<Client>()
                    .GetById(voucher.ClientId);

                if (client == null)
                    return false;

                // Save voucher
                _unitOfWork.GetRepository<ReceiptVoucher>().Add(voucher);
                _unitOfWork.Complete();

                // POST JOURNAL
                _journal.PostReceipt(
                    client.LedgerAccountId,
                    voucher.CashLedgerAccountId,
                    voucher.Amount,
                    voucher.VoucherNumber
                );

                return true;
            }
            catch
            {
                return false;
            }
        }



        public bool Create(CreateReceiptVoucherViewModel model)
        {
            try
            {
                var client = _unitOfWork
                    .GetRepository<Client>()
                    .GetById(model.ClientId);

                if (client == null)
                    return false;

                if (client.LedgerAccountId <= 0)
                    throw new Exception("Client ledger account is missing.");

                if (model.CashLedgerAccountId <= 0)
                    throw new Exception("Cash/Bank account is required.");

                var receipt = new ReceiptVoucher
                {
                    VoucherNumber = GenerateVoucherNumber(),
                    Date = model.Date,
                    ClientId = model.ClientId,
                    Amount = model.Amount,
                    CashLedgerAccountId = model.CashLedgerAccountId,
                    Notes = model.Notes ?? string.Empty
                };

                // Save receipt first
                _unitOfWork
                    .GetRepository<ReceiptVoucher>()
                    .Add(receipt);

                _unitOfWork.Complete();

                // Create accounting entry
                _journal.PostReceipt(
                    client.LedgerAccountId,
                    model.CashLedgerAccountId,
                    model.Amount,
                    receipt.VoucherNumber);

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Receipt Save Error: {ex.Message}");
            }
        }
        public IEnumerable<ReceiptViewModel> GetAll()
            {
                var receipts = _unitOfWork
                    .GetRepository<ReceiptVoucher>()
                    .GetAll().ToList();

            var clientsRepo = _unitOfWork.GetRepository<Client>();
            var clientIds = receipts.Select(x => x.ClientId).Distinct().ToList();
            var clients = clientsRepo.GetAll(v => clientIds.Contains(v.Id)).ToDictionary(v => v.Id, v => v);

            var cashAccountIds = receipts.Select(x => x.CashLedgerAccountId).Distinct().ToList();
            var cashAccounts = _unitOfWork.GetRepository<LedgerAccount>()
                                .GetAll(v => cashAccountIds.Contains(v.Id)).ToDictionary(v => v.Id, v => v);
            foreach (var ent in receipts)
            {
                if (clients.TryGetValue(ent.ClientId, out var v)) ent.Client = v;
                if (cashAccounts.TryGetValue(ent.CashLedgerAccountId, out var a)) ent.CashLedgerAccount = a;

            }


            return _mapper.Map<IEnumerable<ReceiptViewModel>>(receipts);
            }

            public UpdateReceiptVoucherViewModel? GetById(int id)
            {
                var receipt = _unitOfWork
                    .GetRepository<ReceiptVoucher>()
                    .GetById(id);

                if (receipt == null)
                    return null;

                return _mapper.Map<UpdateReceiptVoucherViewModel>(receipt);
            }
        public bool Update(UpdateReceiptVoucherViewModel model)
        {
            try
            {
                var receipt = _unitOfWork
                    .GetRepository<ReceiptVoucher>()
                    .GetById(model.Id);

                if (receipt == null)
                    return false;

                receipt.Date = model.Date;
                receipt.ClientId = model.ClientId;
                receipt.CashLedgerAccountId = model.CashLedgerAccountId;
                receipt.Amount = model.Amount;
                receipt.Notes = model.Notes ?? string.Empty;

                _unitOfWork
                    .GetRepository<ReceiptVoucher>()
                    .Update(receipt);

                return _unitOfWork.Complete() > 0;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public bool Delete(int id)
            {
                try
                {
                    var receipt = _unitOfWork
                        .GetRepository<ReceiptVoucher>()
                        .GetById(id);

                    if (receipt == null)
                        return false;

                    _unitOfWork
                        .GetRepository<ReceiptVoucher>()
                        .Delete(receipt);

                    return _unitOfWork.Complete() > 0;
                }
                catch
                {
                    return false;
                }
            }

            private string GenerateVoucherNumber()
            {
                var count = _unitOfWork
                    .GetRepository<ReceiptVoucher>()
                    .GetAll()
                    .Count();

                return $"RCP-{(count + 1):D5}";
            }
        }
    

}
