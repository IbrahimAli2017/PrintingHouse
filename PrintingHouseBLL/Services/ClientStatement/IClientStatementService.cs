using PrintingHouseBLL.ViewModels.ClientStatement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseBLL.Services.ClientStatement
{
    public interface IClientStatementService
    {
        ClientStatementViewModel GetStatement(int clientId);
    }
}
