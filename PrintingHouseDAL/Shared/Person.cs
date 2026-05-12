using PrintingHouseDAL.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseDAL.Shared
{
	public abstract class Person:BaseEntity
	{
		public string Name { get; set; } = null!;
	
		public string CommercialRegister { get; set; } = null!;
		public Address Address { get; set; } = null!;

		
		
	}
}
