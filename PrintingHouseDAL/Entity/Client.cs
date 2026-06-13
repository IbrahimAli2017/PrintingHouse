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
		public string ResponsibleFname { get; set; } = null!;
		public string ResponsibleLname { get; set; } = null!;
		
		//Navigation Property
		public ICollection<ClientPhoneNumbers> ClientPhoneNumbers { get; set; }

	}
}
