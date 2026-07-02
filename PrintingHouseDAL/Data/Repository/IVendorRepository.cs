using PrintingHouseDAL.Entity;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace PrintingHouseDAL.Data.Repository
{
    public interface IVendorRepository
    {
        IEnumerable<Vendor> GetVendorsWithResponsiblePersons(Expression<Func<Vendor, bool>>? condition = null);
        Vendor? GetByIdWithResponsiblePersons(int id);
    }
}
