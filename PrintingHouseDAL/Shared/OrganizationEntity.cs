using PrintingHouseDAL.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseDAL.Shared
{
	public abstract class OrganizationEntity:BaseEntity
	{
		public string Name { get; set; } = null!;

		public string? CommercialRegister { get; set; }
		public Address Address { get; set; } = null!;

		
		
	}
}
