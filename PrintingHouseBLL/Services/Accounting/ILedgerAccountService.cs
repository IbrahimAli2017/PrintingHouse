using PrintingHouseBLL.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseBLL.Services.Accounting
{
    public interface ILedgerAccountService
    {
        IEnumerable<LedgerAccountViewModel> GetCashAccounts();

        IEnumerable<LedgerAccountViewModel> GetBankAccounts();

        IEnumerable<LedgerAccountViewModel> GetPaymentAccounts();

        LedgerAccountViewModel? GetById(int id);
    }
}
