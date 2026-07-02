using PrintingHouseDAL.Data.Repository;
using PrintingHouseDAL.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseDAL.Data.UnitOfWork
{
	public interface IUnitOfWork
	{

		int Complete();

		public IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity:BaseEntity,new();

		public IVendorRepository VendorRepository { get; }
        IClientRepository ClientRepository { get; }

    }
}