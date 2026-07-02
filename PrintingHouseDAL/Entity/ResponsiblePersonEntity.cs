using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseDAL.Entity
{
	public class ResponsiblePersonEntity:BaseEntity
	{
		public string Name { get; set; } = null!;
		public string? Description { get; set; } = null!;
		public string? Email { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
		public int? VendorId { get; set; }
		//Navigation Property
		public Vendor? Vendor { get; set; } = null!;

        public Client? Client { get; set; } = null!;
		public int? ClientId { get; set; }
	}
}
