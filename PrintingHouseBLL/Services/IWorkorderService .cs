using PrintingHouseBLL.ViewModels;
using System.Collections.Generic;

namespace PrintingHouseBLL.Services
{
    public interface IWorkorderService
    {
        IEnumerable<WorkorderViewModel> GetAll();
        WorkorderViewModel? GetById(int id);
        void Create(CreateWorkorderViewModel vm);
        void Update(int id, CreateWorkorderViewModel vm);
        void Delete(int id);
    }
}
