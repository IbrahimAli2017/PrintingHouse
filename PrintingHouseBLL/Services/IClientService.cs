using PrintingHouseBLL.ViewModels.ClientVm;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseBLL.Services
{
    public interface IClientService
    {
        IEnumerable<ClientViewModel> GetAllClients();

        IEnumerable<ClientViewModel> SearchClients(string? query);

        ClientViewModel? GetById(int id);

        UpdatedClientViewModel? GetClientToUpdate(int id);

        bool CreateClient(CreateClientViewModel clientViewModel);

        bool UpdateClient(int id, UpdatedClientViewModel updatedClientViewModel);

        bool DeleteClient(int id);

        bool CommercialRegisterExists(string? commercialRegister);

        bool PhoneNumberExists(string phoneNumber);
    }
}
