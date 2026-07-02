using AutoMapper;
using PrintingHouseBLL.ViewModels;
using PrintingHouseBLL.ViewModels.VendorVm;
using PrintingHouseDAL.Data.UnitOfWork;
using PrintingHouseDAL.Entity;
using PrintingHouseDAL.Entity.Accounting.LedgerAccounts;
using PrintingHouseDAL.Shared;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PrintingHouseBLL.Services
{
    public class VendorService : IVendorService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public VendorService(
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        #region Get Methods

        public IEnumerable<VendorViewModel> GetAllVendors()
        {
            var vendors = _unitOfWork.VendorRepository
                .GetVendorsWithResponsiblePersons();

            if (vendors == null || !vendors.Any())
                return Enumerable.Empty<VendorViewModel>();

            return _mapper.Map<IEnumerable<VendorViewModel>>(vendors);
        }

        public IEnumerable<VendorViewModel> SearchVendors(string? query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return GetAllVendors();

            query = query.Trim();

            var vendors = _unitOfWork.VendorRepository
                .GetVendorsWithResponsiblePersons()
                .Where(v =>
                       (!string.IsNullOrWhiteSpace(v.Name) &&
                        v.Name.Contains(query, StringComparison.OrdinalIgnoreCase))

                    || (!string.IsNullOrWhiteSpace(v.CommercialRegister) &&
                        v.CommercialRegister.Contains(query, StringComparison.OrdinalIgnoreCase))

                    || (v.Address != null &&
                       (
                           (!string.IsNullOrWhiteSpace(v.Address.City) &&
                            v.Address.City.Contains(query, StringComparison.OrdinalIgnoreCase))

                        || (!string.IsNullOrWhiteSpace(v.Address.Street) &&
                            v.Address.Street.Contains(query, StringComparison.OrdinalIgnoreCase))
                       ))

                    || (v.ResponsiblePersons != null &&
                        v.ResponsiblePersons.Any(r =>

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

            return _mapper.Map<IEnumerable<VendorViewModel>>(vendors);
        }

        public VendorViewModel? GetById(int id)
        {
            var vendor = _unitOfWork.VendorRepository
                .GetByIdWithResponsiblePersons(id);

            if (vendor == null)
                return null;

            return _mapper.Map<VendorViewModel>(vendor);
        }

        public UpdatedVendorViewModel? GetVendorToUpdate(int id)
        {
            var vendor = _unitOfWork.VendorRepository
                .GetByIdWithResponsiblePersons(id);

            if (vendor == null)
                return null;

            return new UpdatedVendorViewModel
            {
                Id = vendor.Id,
                Name = vendor.Name,
                CommercialRegister = vendor.CommercialRegister,
                City = vendor.Address?.City ?? string.Empty,
                Street = vendor.Address?.Street ?? string.Empty,

                ResponsiblePersons = vendor.ResponsiblePersons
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

        public bool CreateVendor(CreateVendorViewModel vendorViewModel)
        {
            if (vendorViewModel == null)
                return false;

            if (vendorViewModel.ResponsiblePersons == null ||
                !vendorViewModel.ResponsiblePersons.Any())
                return false;

            if (vendorViewModel.ResponsiblePersons.Any(x =>
                string.IsNullOrWhiteSpace(x.Name) ||
                string.IsNullOrWhiteSpace(x.PhoneNumber)))
                return false;

            if (vendorViewModel.ResponsiblePersons.Any(x =>
                isPhoneNumberExist(x.PhoneNumber)))
                return false;

            if (isCommercialRegisterExist(vendorViewModel.CommercialRegister ?? string.Empty))
                return false;

            try
            {
                var vendor = new Vendor
                {
                    Name = vendorViewModel.Name,
                    CommercialRegister = vendorViewModel.CommercialRegister ?? string.Empty,

                    Address = new Address
                    {
                        City = vendorViewModel.City,
                        Street = vendorViewModel.Street
                    },

                    ResponsiblePersons = vendorViewModel.ResponsiblePersons
                        .Select(x => new ResponsiblePersonEntity
                        {
                            Name = x.Name,
                            PhoneNumber = x.PhoneNumber,
                            Description = x.Description,
                            Email = x.Email
                        })
                        .ToList()
                };

                vendor.LedgerAccount = CreateVendorLedger(vendor);

                _unitOfWork.GetRepository<Vendor>().Add(vendor);

                return _unitOfWork.Complete() > 0;
            }
            catch
            {
                return false;
            }
        }

        public bool UpdateVendor(int id, UpdatedVendorViewModel updatedVendorViewModel)
        {
            if (updatedVendorViewModel == null)
                return false;

            try
            {
                var vendor = _unitOfWork.VendorRepository
                    .GetByIdWithResponsiblePersons(id);

                if (vendor == null)
                    return false;

                var commercialExists =
                    !string.IsNullOrWhiteSpace(updatedVendorViewModel.CommercialRegister)
                    &&
                    _unitOfWork.GetRepository<Vendor>()
                        .GetAll(x =>
                            x.CommercialRegister == updatedVendorViewModel.CommercialRegister &&
                            x.Id != id)
                        .Any();

                if (commercialExists)
                    return false;

                var duplicatePhone =
                    updatedVendorViewModel.ResponsiblePersons.Any(r =>
                        isPhoneNumberExist(r.PhoneNumber) &&
                        !vendor.ResponsiblePersons.Any(v =>
                            v.PhoneNumber == r.PhoneNumber));

                if (duplicatePhone)
                    return false;

                vendor.Name = updatedVendorViewModel.Name;
                vendor.CommercialRegister =
                    updatedVendorViewModel.CommercialRegister ?? string.Empty;

                vendor.Address ??= new Address();

                vendor.Address.City = updatedVendorViewModel.City;
                vendor.Address.Street = updatedVendorViewModel.Street;

                var responsibleRepo =
                    _unitOfWork.GetRepository<ResponsiblePersonEntity>();

                foreach (var person in vendor.ResponsiblePersons.ToList())
                {
                    responsibleRepo.Delete(person);
                }

                vendor.ResponsiblePersons =
                    updatedVendorViewModel.ResponsiblePersons
                    .Select(x => new ResponsiblePersonEntity
                    {
                        Name = x.Name,
                        PhoneNumber = x.PhoneNumber,
                        Description = x.Description,
                        Email = x.Email,
                        VendorId = vendor.Id
                    })
                    .ToList();

                _unitOfWork.GetRepository<Vendor>().Update(vendor);

                return _unitOfWork.Complete() > 0;
            }
            catch
            {
                return false;
            }
        }

        #endregion
        #region Delete

        public bool DeleteVendor(int id)
        {
            try
            {
                var vendor = _unitOfWork.VendorRepository
                    .GetByIdWithResponsiblePersons(id);

                if (vendor == null)
                    return false;

                var responsibleRepo =
                    _unitOfWork.GetRepository<ResponsiblePersonEntity>();

                foreach (var person in vendor.ResponsiblePersons.ToList())
                {
                    responsibleRepo.Delete(person);
                }

                _unitOfWork.GetRepository<Vendor>().Delete(vendor);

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

        private LedgerAccount CreateVendorLedger(Vendor vendor)
        {
            return new LedgerAccount
            {
                AccountCode = GenerateVendorCode(),
                AccountName = vendor.Name,
                AccountType = AccountType.Vendor,
                IsActive = true
            };
        }

        private string GenerateVendorCode()
        {
            var count = _unitOfWork
                .GetRepository<LedgerAccount>()
                .GetAll(x => x.AccountType == AccountType.Vendor)
                .Count();

            return $"V{count + 1:D5}";
        }

        #endregion

        #region Private Helpers

        private bool isCommercialRegisterExist(string commercialRegister)
        {
            if (string.IsNullOrWhiteSpace(commercialRegister))
                return false;

            return _unitOfWork
                .GetRepository<Vendor>()
                .GetAll(x => x.CommercialRegister == commercialRegister)
                .Any();
        }

        private bool isPhoneNumberExist(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                return false;

            // If VendorPhoneNumbers has been removed from the project,
            // keep only the ResponsiblePersonEntity check below.

            return _unitOfWork
                       .GetRepository<ResponsiblePersonEntity>()
                       .GetAll(x => x.PhoneNumber == phoneNumber)
                       .Any();
        }

        #endregion
    }
}