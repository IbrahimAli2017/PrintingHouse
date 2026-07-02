using AutoMapper;
using PrintingHouseBLL.ViewModels;
using PrintingHouseBLL.ViewModels.ClientVm;
using PrintingHouseDAL.Data.UnitOfWork;
using PrintingHouseDAL.Entity;
using PrintingHouseDAL.Entity.Accounting.LedgerAccounts;
using PrintingHouseDAL.Shared;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PrintingHouseBLL.Services
{
    public class ClientService : IClientService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ClientService(
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        #region Get Methods

        public IEnumerable<ClientViewModel> GetAllClients()
        {
            var clients = _unitOfWork.ClientRepository
                .GetClientsWithResponsiblePersons();

            if (clients == null || !clients.Any())
                return Enumerable.Empty<ClientViewModel>();

            return _mapper.Map<IEnumerable<ClientViewModel>>(clients);
        }

        public IEnumerable<ClientViewModel> SearchClients(string? query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return GetAllClients();

            query = query.Trim();

            var clients = _unitOfWork.ClientRepository
                .GetClientsWithResponsiblePersons()
                .Where(c =>
                       (!string.IsNullOrWhiteSpace(c.Name) &&
                        c.Name.Contains(query, StringComparison.OrdinalIgnoreCase))

                    || (!string.IsNullOrWhiteSpace(c.CommercialRegister) &&
                        c.CommercialRegister.Contains(query, StringComparison.OrdinalIgnoreCase))

                    || (c.Address != null &&
                       (
                           (!string.IsNullOrWhiteSpace(c.Address.City) &&
                            c.Address.City.Contains(query, StringComparison.OrdinalIgnoreCase))

                        || (!string.IsNullOrWhiteSpace(c.Address.Street) &&
                            c.Address.Street.Contains(query, StringComparison.OrdinalIgnoreCase))
                       ))

                    || (c.ResponsiblePersons != null &&
                        c.ResponsiblePersons.Any(r =>

                            (!string.IsNullOrWhiteSpace(r.Name) &&
                             r.Name.Contains(query, StringComparison.OrdinalIgnoreCase))

                            ||

                            (!string.IsNullOrWhiteSpace(r.PhoneNumber) &&
                             r.PhoneNumber.Contains(query))

                            ||

                            (!string.IsNullOrWhiteSpace(r.Email) &&
                             r.Email.Contains(query, StringComparison.OrdinalIgnoreCase))
                        ))
                );

            return _mapper.Map<IEnumerable<ClientViewModel>>(clients);
        }

        public ClientViewModel? GetById(int id)
        {
            var client = _unitOfWork.ClientRepository
                .GetByIdWithResponsiblePersons(id);

            if (client == null)
                return null;

            return _mapper.Map<ClientViewModel>(client);
        }

        public UpdatedClientViewModel? GetClientToUpdate(int id)
        {
            var client = _unitOfWork.ClientRepository
                .GetByIdWithResponsiblePersons(id);
            // Delete old responsible persons
            var oldPersons = _unitOfWork.GetRepository<ResponsiblePersonEntity>()
                .GetAll(x => x.ClientId == client.Id)
                .ToList();

            foreach (var person in oldPersons)
            {
                _unitOfWork.GetRepository<ResponsiblePersonEntity>().Delete(person);

            }
            if (client == null)
                return null;

            return new UpdatedClientViewModel
            {
                Id = client.Id,
                Name = client.Name,
                CommercialRegister = client.CommercialRegister,
                City = client.Address?.City ?? string.Empty,
                Street = client.Address?.Street ?? string.Empty,

                ResponsiblePersons = client.ResponsiblePersons
                    .Select(r => new ResponsiblePersonViewModel
                    {
                        Id = r.Id,
                        Name = r.Name,
                        PhoneNumber = r.PhoneNumber,
                        Description = r.Description,
                        Email = r.Email
                    })
                    .ToList()
            };
        }

        #endregion
        #region Create & Update

        public bool CreateClient(CreateClientViewModel clientViewModel)
        {
            if (clientViewModel == null)
                return false;

            if (clientViewModel.ResponsiblePersons == null || !clientViewModel.ResponsiblePersons.Any())
                return false;

            if (clientViewModel.ResponsiblePersons.Any(x =>
                string.IsNullOrWhiteSpace(x.Name) ||
                string.IsNullOrWhiteSpace(x.PhoneNumber)))
                return false;


            if (!string.IsNullOrWhiteSpace(clientViewModel.CommercialRegister) &&
                isCommercialRegisterExist(clientViewModel.CommercialRegister.Trim()))
                return false;

            try
            {
                var client = new Client
                {
                    Name = clientViewModel.Name,
                    CommercialRegister = string.IsNullOrWhiteSpace(clientViewModel.CommercialRegister)
                        ? null
                        : clientViewModel.CommercialRegister.Trim(),

                    Address = new Address
                    (
                        clientViewModel.City,
                        clientViewModel.Street
                    ),

                    ResponsiblePersons = clientViewModel.ResponsiblePersons
                        .Select(x => new ResponsiblePersonEntity
                        {
                            Name = x.Name,
                            PhoneNumber = x.PhoneNumber,
                            Description = x.Description,
                            Email = x.Email,
                        })
                        .ToList()
                };

                var ledger = CreateClientLedger(client);
                client.LedgerAccount = ledger;

                _unitOfWork.GetRepository<Client>().Add(client);

                return _unitOfWork.Complete() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error while creating client: " + ex.Message, ex);
            }
        }
        public bool UpdateClient(int id, UpdatedClientViewModel model)
        {
            try
            {
                var client = _unitOfWork.ClientRepository
                    .GetByIdWithResponsiblePersons(id);

                if (client == null)
                    return false;

                // Update client
                client.Name = model.Name;
                client.CommercialRegister = model.CommercialRegister;
                client.Address.City = model.City;
                client.Address.Street = model.Street;

                // Remove deleted persons
                var deletedPersons = client.ResponsiblePersons
                    .Where(x => !model.ResponsiblePersons.Any(r => r.Id == x.Id))
                    .ToList();

                foreach (var person in deletedPersons)
                {
                    client.ResponsiblePersons.Remove(person);
                }

                // Update existing and add new
                foreach (var item in model.ResponsiblePersons)
                {
                    if (item.Id == 0)
                    {
                        client.ResponsiblePersons.Add(new ResponsiblePersonEntity
                        {
                            Name = item.Name,
                            PhoneNumber = item.PhoneNumber,
                            Email = item.Email,
                            Description = item.Description
                        });
                    }
                    else
                    {
                        var existing = client.ResponsiblePersons
                            .FirstOrDefault(x => x.Id == item.Id);

                        if (existing != null)
                        {
                            existing.Name = item.Name;
                            existing.PhoneNumber = item.PhoneNumber;
                            existing.Email = item.Email;
                            existing.Description = item.Description;
                        }
                    }
                }

                _unitOfWork.GetRepository<Client>().Update(client);

                return _unitOfWork.Complete() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return false;
            }
        }

        #endregion
        #region Delete

        public bool DeleteClient(int id)
        {
            try
            {
                var client = _unitOfWork.ClientRepository
                    .GetByIdWithResponsiblePersons(id);

                if (client == null)
                    return false;

                var responsibleRepo =
                    _unitOfWork.GetRepository<ResponsiblePersonEntity>();

                foreach (var person in client.ResponsiblePersons.ToList())
                {
                    responsibleRepo.Delete(person);
                }

                _unitOfWork.GetRepository<Client>().Delete(client);

                return _unitOfWork.Complete() > 0;
            }
            catch
            {
                return false;
            }
        }

        #endregion

        #region Public Validation

        public bool CommercialRegisterExists(string? commercialRegister)
        {
            return isCommercialRegisterExist(commercialRegister ?? string.Empty);
        }

        public bool PhoneNumberExists(string phoneNumber)
        {
            return isPhoneNumberExist(phoneNumber);
        }

        #endregion

        #region Ledger

        private LedgerAccount CreateClientLedger(Client client)
        {
            return new LedgerAccount
            {
                AccountCode = GenerateClientCode(),
                AccountName = client.Name,
                AccountType = AccountType.Customer,
                IsActive = true
            };
        }

        private string GenerateClientCode()
        {
            var count = _unitOfWork
                .GetRepository<LedgerAccount>()
                .GetAll(x => x.AccountType == AccountType.Customer)
                .Count();

            return $"C{count + 1:D5}";
        }

        #endregion

        #region Private Helpers

        private bool isCommercialRegisterExist(string commercialRegister)
        {
            if (string.IsNullOrWhiteSpace(commercialRegister))
                return false;

            return _unitOfWork
                .GetRepository<Client>()
                .GetAll(x => x.CommercialRegister == commercialRegister)
                .Any();
        }

        private bool isPhoneNumberExist(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                return false;

            return _unitOfWork
                .GetRepository<ResponsiblePersonEntity>()
                .GetAll(x => x.PhoneNumber == phoneNumber)
                .Any();
        }

        #endregion
    }
}