using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseBLL.ViewModels.ClientStatement
{
    public class ClientStatementViewModel
    {
        public int ClientId { get; set; }

        public string ClientName { get; set; } = string.Empty;

        public decimal CurrentBalance { get; set; }

        public List<ClientStatementRowViewModel> Transactions { get; set; }
            = new();
    }
}
