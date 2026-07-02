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
		private readonly IVendorRepository _vendorRepository;
        private readonly IClientRepository _clientRepository;
        private readonly Dictionary<Type, object> _repositories = new Dictionary<Type, object>();

        public UnitOfWork(
		    SystemDbContext dbContext,
			IVendorRepository vendorRepository,
			IClientRepository clientRepository)
        {
            _dbContext = dbContext;
            _vendorRepository = vendorRepository;
            _clientRepository = clientRepository;
        }
        public IVendorRepository VendorRepository => _vendorRepository;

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
