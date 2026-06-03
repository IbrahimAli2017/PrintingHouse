using PrintingHouseBLL.ViewModels;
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
		 bool CreateClient(CreateClientViewModel clientViewModel);
		 ClientViewModel? GetById(int id);
		 UpdatedClientViewModel? GetClientToUpdate(int id);
		
		 bool UpdateClient(int id, UpdatedClientViewModel clientToUpdate);
		bool DeleteClient(int id);
	}
}
