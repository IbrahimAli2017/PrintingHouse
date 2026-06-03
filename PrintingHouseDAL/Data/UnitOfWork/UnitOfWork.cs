using PrintingHouseDAL.Data.Context;
using PrintingHouseDAL.Data.Repository;
using PrintingHouseDAL.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseDAL.Data.UnitOfWork
{
	public class UnitOfWork : IUnitOfWork
	{
		private readonly SystemDbContext _dbContext;
		private readonly IClientRepository _clientRepository;
		private readonly Dictionary<Type, object> _repositories = [];
		public UnitOfWork(SystemDbContext dbContext,IClientRepository clientRepository)
		{
			_dbContext = dbContext;
			_clientRepository = clientRepository;
		}

		public IClientRepository ClientRepository => _clientRepository;

		public int Complete()
		{
			return _dbContext.SaveChanges();
		}

		public IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity, new()
		{
			var EntityType = typeof(TEntity);
			if (_repositories.TryGetValue(EntityType, out var repository))
			
				return (IGenericRepository<TEntity>)repository;

			var newRepo = new GenericRepository<TEntity>(_dbContext);
			_repositories[EntityType]= newRepo;

			return newRepo;
			
		}
	}
}
