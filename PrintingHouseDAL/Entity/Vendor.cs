using PrintingHouseDAL.Entity.Accounting.LedgerAccounts;
using PrintingHouseDAL.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseDAL.Entity
{
	public class Vendor:OrganizationEntity
	{
		public Double Balance { get; set; } = 0.0;
        public ICollection<ResponsiblePersonEntity> ResponsiblePersons{ get; set; }
        public int LedgerAccountId { get; set; }

        public LedgerAccount LedgerAccount { get; set; } = null!;

        public ICollection<PurchaseInvoice> PurchaseInvoices { get; set; }
            = new List<PurchaseInvoice>();
    }
}
