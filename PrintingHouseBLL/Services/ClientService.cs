using AutoMapper;
using PrintingHouseBLL.ViewModels;
using PrintingHouseDAL.Data.UnitOfWork;
using PrintingHouseDAL.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseBLL.Services
{
	public class ClientService : IClientService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;

		public ClientService(IUnitOfWork unitOfWork, IMapper mapper)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
		}

		public bool CreateClient(CreateClientViewModel clientViewModel)
		{
			if (clientViewModel is null) return false;
			if (isPhoneNumberExist(clientViewModel.PhoneNumber1) ||
				isPhoneNumberExist(clientViewModel.PhoneNumber2 ?? "") || isCommercialRegisterExist(clientViewModel.CommercialRegister))
				return false;
			try
			{
				var client = _mapper.Map<Client>(clientViewModel);

				client.ClientPhoneNumbers = new List<ClientPhoneNumbers>()
				{
					new ClientPhoneNumbers()
					{
						PhoneNumber=clientViewModel.PhoneNumber1
					}
				};

				if (!string.IsNullOrEmpty(clientViewModel.PhoneNumber2))
				{

					client.ClientPhoneNumbers.Add(new ClientPhoneNumbers()
					{ PhoneNumber = clientViewModel.PhoneNumber2 });

				}

				_unitOfWork.GetRepository<Client>().Add(client);

				return _unitOfWork.Complete() > 0;

			}
			catch (Exception)
			{

				return false;
			}



		}

		public bool DeleteClient(int id)
		{
			try
			{
				var client = _unitOfWork.ClientRepository.GetByIdWithPhoneNumbers(id);
				if (client == null) return false;

				var phoneNumbers = _unitOfWork.GetRepository<ClientPhoneNumbers>().GetAll(X => X.ClientId == id);
				if (phoneNumbers.Any())
				{
					foreach (var phoneNumber in phoneNumbers)
					{
						_unitOfWork.GetRepository<ClientPhoneNumbers>().Delete(phoneNumber);
					}
				}
				

				_unitOfWork.GetRepository<Client>().Delete(client);
				return _unitOfWork.Complete() > 0;
			}
			catch (Exception)
			{

				return false;
			}

		}

		public IEnumerable<ClientViewModel> GetAllClients()
		{
			try
			{
				var clients = _unitOfWork.ClientRepository.GetAllWithPhoneNumbers();
				if (clients is null || !clients.Any()) return [];

				var clientsToView = _mapper.Map<IEnumerable<ClientViewModel>>(clients);

				return clientsToView;
			}
			catch (Exception)
			{

				return [];
			}



		}

		public ClientViewModel? GetById(int id)
		{
			var client = _unitOfWork.GetRepository<Client>().GetById(id);
			if (client is null) return null;
			return _mapper.Map<ClientViewModel>(client);
		}

		public UpdatedClientViewModel? GetClientToUpdate(int id)
		{
			var clientToUpdate = _unitOfWork.ClientRepository.GetByIdWithPhoneNumbers(id);
			if(clientToUpdate is null) return null;
			return _mapper.Map<UpdatedClientViewModel>(clientToUpdate);
		}
		public bool UpdateClient(int id, UpdatedClientViewModel clientToUpdate)
		{
			if (clientToUpdate == null) return false;
			try
			{

				var phoneNumbersExist =
					_unitOfWork.GetRepository<ClientPhoneNumbers>()
					.GetAll(x => (x.PhoneNumber == clientToUpdate.PhoneNumber1 ||
						  x.PhoneNumber == clientToUpdate.PhoneNumber2) && x.ClientId != id)
					.Any();
				var CommercialRegisterExist = _unitOfWork.GetRepository<Client>().GetAll(X=>X.CommercialRegister==clientToUpdate.CommercialRegister && X.Id!=id).Any();
				if (CommercialRegisterExist || phoneNumbersExist) return false;
				var client = _unitOfWork.ClientRepository.GetByIdWithPhoneNumbers(id);
				if (client is null) return false;
				_mapper.Map(clientToUpdate, client);

				client.ClientPhoneNumbers = new List<ClientPhoneNumbers>()
				{
					new ClientPhoneNumbers()
					{
						PhoneNumber=clientToUpdate.PhoneNumber1
					}
				};

				if (!string.IsNullOrEmpty(clientToUpdate.PhoneNumber2))
				{

					client.ClientPhoneNumbers.Add(new ClientPhoneNumbers()
					{ PhoneNumber = clientToUpdate.PhoneNumber2 });
				}
				_unitOfWork.GetRepository<Client>().Update(client);
				return _unitOfWork.Complete() > 0;
			}
			catch (Exception)
			{

				return false;
			}
		}



		#region Helper Methods
		private bool isCommercialRegisterExist(string commercialRegister) =>
			_unitOfWork.GetRepository<Client>().
			GetAll(X => X.CommercialRegister == commercialRegister).Any();
		private bool isPhoneNumberExist(string phoneNumber)
		{
			if (string.IsNullOrEmpty(phoneNumber)) return false;
			return _unitOfWork.GetRepository<ClientPhoneNumbers>().GetAll(X => X.PhoneNumber == phoneNumber).Any();
		}
		#endregion

	}
}
