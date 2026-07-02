using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseDAL.Entity.Accounting.LedgerAccounts
{
    public enum AccountType
    {
        Asset = 1,
        Liability = 2,
        Equity = 3,
        Revenue = 4,
        Expense = 5,
        Customer = 10,
        Vendor = 11,

        Cash = 20,
        Bank = 21
    }
}
