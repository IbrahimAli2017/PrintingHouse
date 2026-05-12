using PrintingHouseDAL.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseDAL.Entity
{
	public class Vendor:Person
	{
		public ICollection<VendorPhoneNumbers> VendorPhoneNumbers { get; set; }
	}
}
