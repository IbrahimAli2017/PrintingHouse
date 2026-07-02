using PrintingHouseDAL.Entity.Accounting.LedgerAccounts;
using PrintingHouseDAL.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseDAL.Entity
{
	public class Client:OrganizationEntity
	{
        public ICollection<ResponsiblePersonEntity> ResponsiblePersons { get; set; }
        = new List<ResponsiblePersonEntity>();

        public int LedgerAccountId { get; set; }

        public LedgerAccount LedgerAccount { get; set; } = null!;

        public ICollection<SalesInvoice> SalesInvoices { get; set; }
            = new List<SalesInvoice>();

    }
}
