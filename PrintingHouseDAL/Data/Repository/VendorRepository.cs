using Microsoft.EntityFrameworkCore;
using PrintingHouseDAL.Data.Context;
using PrintingHouseDAL.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace PrintingHouseDAL.Data.Repository
{
    public class VendorRepository : IVendorRepository
    {
        private readonly SystemDbContext _dbContext;

        public VendorRepository(SystemDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IEnumerable<Vendor> GetVendorsWithResponsiblePersons(Expression<Func<Vendor, bool>>? condition = null)
        {
            if (condition is null) return _dbContext.Vendors.Include(x => x.ResponsiblePersons).ToList();
            return _dbContext.Vendors.Include(x => x.ResponsiblePersons).Where(condition).ToList();
        }

        public Vendor? GetByIdWithResponsiblePersons(int id)
        {
            return _dbContext.Set<Vendor>().Include(x => x.ResponsiblePersons).FirstOrDefault(x => x.Id == id);
        }
    }
}
