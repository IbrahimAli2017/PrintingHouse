using Microsoft.EntityFrameworkCore;
using PrintingHouseDAL.Data.Context;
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
	public class ClientRepository : IClientRepository
	{
		private readonly SystemDbContext _dbContext;

		public ClientRepository(SystemDbContext dbContext)
		{
			_dbContext = dbContext;
		}
		public IEnumerable<Client> GetAllWithPhoneNumbers(Expression<Func<Client, bool>>? condition = null)
		{
			if (condition is null) return _dbContext.Set<Client>().Include(X => X.ClientPhoneNumbers).ToList();
			return _dbContext.Set<Client>().Include(X => X.ClientPhoneNumbers).Where(condition).ToList();
		}

		public Client? GetByIdWithPhoneNumbers(int id)
		{
			var client = _dbContext.Set<Client>().Include(X => X.ClientPhoneNumbers).Where(X => X.Id == id).FirstOrDefault();
			return client;
		}
	}
}
