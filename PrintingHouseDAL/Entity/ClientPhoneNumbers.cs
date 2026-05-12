using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseDAL.Entity
{
	public class ClientPhoneNumbers:BaseEntity
	{
		//Foreign Key
		public string PhoneNumber { get; set; }
		public int ClientId { get; set; }

		//Navigational Property
		public Client Client { get; set; }

	}
}
