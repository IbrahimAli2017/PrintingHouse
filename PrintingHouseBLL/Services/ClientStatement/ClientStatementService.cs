using PrintingHouseBLL.ViewModels.ClientStatement;
using PrintingHouseDAL.Data.UnitOfWork;
using PrintingHouseDAL.Entity;
using PrintingHouseDAL.Entity.Accounting;
using PrintingHouseDAL.Entity.Accounting.JournalEntries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseBLL.Services.ClientStatement
{
    public class ClientStatementService : IClientStatementService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ClientStatementService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public ClientStatementViewModel GetStatement(int clientId)
        {
            var client =
                _unitOfWork.GetRepository<Client>()
                .GetById(clientId);

            if (client == null)
                return new ClientStatementViewModel();

            var transactions =
                new List<ClientStatementRowViewModel>();

            //---------------------------------------
            // Invoices
            //---------------------------------------

            var invoices =
                _unitOfWork.GetRepository<SalesInvoice>()
                .GetAll(x => x.CustomerId == clientId);

            foreach (var invoice in invoices)
            {
                transactions.Add(new ClientStatementRowViewModel
                {
                    Date = invoice.InvoiceDate,
                    TransactionType = "فاتورة مبيعات",
                    ReferenceNumber = invoice.InvoiceNumber,
                    Debit = invoice.TotalAmount,
                    Credit = 0
                });
            }

            //---------------------------------------
            // Receipts
            //---------------------------------------

            var receipts =
                _unitOfWork.GetRepository<ReceiptVoucher>()
                .GetAll(x => x.ClientId == clientId);

            foreach (var receipt in receipts)
            {
                transactions.Add(new ClientStatementRowViewModel
                {
                    Date = receipt.Date,
                    TransactionType = "سند قبض",
                    ReferenceNumber = receipt.VoucherNumber,
                    Debit = 0,
                    Credit = receipt.Amount
                });
            }

            //---------------------------------------
            // Sort
            //---------------------------------------

            transactions =
                transactions
                .OrderBy(x => x.Date)
                .ToList();

            //---------------------------------------
            // Running Balance
            //---------------------------------------

            decimal balance = 0;

            foreach (var item in transactions)
            {
                balance += item.Debit;
                balance -= item.Credit;

                item.Balance = balance;
            }

            return new ClientStatementViewModel
            {
                ClientId = client.Id,
                ClientName = client.Name,
                CurrentBalance = balance,
                Transactions = transactions
            };
        }
    }
}
