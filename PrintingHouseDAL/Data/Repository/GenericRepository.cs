using Microsoft.EntityFrameworkCore.Query;
using PrintingHouseDAL.Data.Context;
using PrintingHouseDAL.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseDAL.Data.Repository
{
	internal class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity, new()
	{
		private readonly SystemDbContext _systemDbContext;

		public GenericRepository(SystemDbContext systemDbContext)
		{
			_systemDbContext = systemDbContext;
		}
		public void Add(TEntity entity)=>_systemDbContext.Set<TEntity>().Add(entity);
		

		public void Delete(TEntity entity)=>_systemDbContext.Set<TEntity>().Remove(entity);
		

		public IEnumerable<TEntity> GetAll(Expression<Func<TEntity, bool>>? condition = null)
		{
			if(condition is  not null) return _systemDbContext.Set<TEntity>().Where(condition).ToList();

			return _systemDbContext.Set<TEntity>().ToList();
		}
		
		public TEntity? GetById(int id)=> _systemDbContext.Set<TEntity>().Find(id);


		public void Update(TEntity entity) => _systemDbContext.Set<TEntity>().Update(entity);
	}
}
