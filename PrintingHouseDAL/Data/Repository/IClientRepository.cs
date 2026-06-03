using PrintingHouseDAL.Entity;
using PrintingHouseDAL.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseDAL.Data.Repository
{
	public interface IClientRepository 
	{
		public IEnumerable<Client> GetAllWithPhoneNumbers(Expression<Func<Client,bool>>? condition=null);
		public Client? GetByIdWithPhoneNumbers(int id);
	}
}
