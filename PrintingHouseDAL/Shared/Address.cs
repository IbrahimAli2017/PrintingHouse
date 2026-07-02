using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseDAL.Shared
{
	[Owned]
	public class Address
	{
        public Address() { }
        public Address(string city, string street)
        {
            City = city;
            Street = street;
        }

        public string City { get; set; }
		public string Street { get; set; }
	}
}
