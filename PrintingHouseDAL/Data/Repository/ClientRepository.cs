using Microsoft.EntityFrameworkCore;
using PrintingHouseDAL.Data.Context;
using PrintingHouseDAL.Entity;
using System.Linq.Expressions;

namespace PrintingHouseDAL.Data.Repository
{
    public class ClientRepository : IClientRepository
    {
        private readonly SystemDbContext _dbContext;

        public ClientRepository(SystemDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public Client? GetByIdWithResponsiblePersons(int id)
        {
            return _dbContext.Clients
                .Include(c => c.ResponsiblePersons)
                .FirstOrDefault(c => c.Id == id);
        }

        public IEnumerable<Client> GetClientsWithResponsiblePersons(
            Expression<Func<Client, bool>>? condition = null)
        {
            var query = _dbContext.Clients
                .Include(c => c.ResponsiblePersons);

            return condition == null
                ? query.ToList()
                : query.Where(condition).ToList();
        }
    }
}