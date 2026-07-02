using PrintingHouseBLL.ViewModels;
using PrintingHouseBLL.ViewModels.Common;
using PrintingHouseDAL.Enum;
using System.Collections.Generic;

namespace PrintingHouseBLL.Services
{
    public interface IWorkorderService
    {
        PagedResult<WorkorderViewModel> GetAll(
            string? q,
            int? clientId,
            WorkOrderStatus? status,
            int page,
            int pageSize);
        WorkorderViewModel? GetById(int id);
        void Create(CreateWorkorderViewModel vm);
        void Update(int id, CreateWorkorderViewModel vm);
        void Delete(int id);
    }
}
