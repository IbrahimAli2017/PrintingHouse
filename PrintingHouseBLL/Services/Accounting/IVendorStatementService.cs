using PrintingHouseBLL.ViewModels.VendorStatement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseBLL.Services.Accounting
{
    public interface IVendorStatementService
    {
        VendorStatementViewModel GetStatement(int vendorId);
    }
}
