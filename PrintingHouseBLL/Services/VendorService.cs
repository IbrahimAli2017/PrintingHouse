using AutoMapper;
using PrintingHouseBLL.ViewModels;
using PrintingHouseDAL.Data.UnitOfWork;
using System.Collections.Generic;
using System.Linq;
using PrintingHouseDAL.Entity;
using System;

namespace PrintingHouseBLL.Services
{
    public class VendorService : IVendorService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public VendorService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public UpdatedVendorViewModel? GetVendorToUpdate(int id)
        {
            var vendor = _unitOfWork.VendorRepository.GetByIdWithPhoneNumbers(id);
            if (vendor is null) return null;
            var vm = new UpdatedVendorViewModel
            {
                Id = vendor.Id,
                Name = vendor.Name,
                CommercialRegister = vendor.CommercialRegister,
                City = vendor.Address?.City ?? string.Empty,
                Street = vendor.Address?.Street ?? string.Empty,
                ResponsiblePersons = vendor.ResponsiblePersons?.Select(r => new ResponsiblePersonViewModel
                {
                    Name = r.Name,
                    Phone = r.PhoneNumber,
                    Description = r.Description
                }).ToList() ?? new List<ResponsiblePersonViewModel>()
            };
            return vm;
        }

        public bool UpdateVendor(int id, UpdatedVendorViewModel updatedVendorViewModel)
        {
            if (updatedVendorViewModel == null) return false;
            try
            {
                var vendor = _unitOfWork.VendorRepository.GetByIdWithPhoneNumbers(id);
                if (vendor is null) return false;

                // check duplicate phone numbers and commercial register
                var phoneExists = updatedVendorViewModel.ResponsiblePersons.Any(r => isPhoneNumberExist(r.Phone) && !vendor.ResponsiblePersons.Any(vp => vp.PhoneNumber == r.Phone));
                if (phoneExists) return false;
                var commExists = !string.IsNullOrEmpty(updatedVendorViewModel.CommercialRegister) && _unitOfWork.GetRepository<Vendor>().GetAll(x => x.CommercialRegister == updatedVendorViewModel.CommercialRegister && x.Id != id).Any();
                if (commExists) return false;

                vendor.Name = updatedVendorViewModel.Name;
                vendor.CommercialRegister = updatedVendorViewModel.CommercialRegister ?? string.Empty;
                if (vendor.Address == null) vendor.Address = new PrintingHouseDAL.Shared.Address();
                vendor.Address.City = updatedVendorViewModel.City;
                vendor.Address.Street = updatedVendorViewModel.Street;

                // replace responsible persons
                var repo = _unitOfWork.GetRepository<ResponsiblePersonEntity>();
                var existing = vendor.ResponsiblePersons?.ToList() ?? new List<ResponsiblePersonEntity>();
                foreach (var ex in existing)
                {
                    repo.Delete(ex);
                }

                vendor.ResponsiblePersons = updatedVendorViewModel.ResponsiblePersons.Select(r => new ResponsiblePersonEntity
                {
                    Name = r.Name,
                    PhoneNumber = r.Phone,
                    Description = r.Description ?? string.Empty
                }).ToList();

                _unitOfWork.GetRepository<Vendor>().Update(vendor);
                return _unitOfWork.Complete() > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public IEnumerable<ClientViewModel> GetAllVendors()
        {
            var vendors = _unitOfWork.VendorRepository.GetVendorsWithResponsiblePersons();
            if (vendors is null || !vendors.Any()) return System.Array.Empty<ClientViewModel>();
            return _mapper.Map<IEnumerable<ClientViewModel>>(vendors);
        }

        public IEnumerable<ClientViewModel> SearchVendors(string? query)
        {
            if (string.IsNullOrWhiteSpace(query)) return GetAllVendors();
            query = query.Trim();

            var vendors = _unitOfWork.VendorRepository.GetVendorsWithResponsiblePersons()
                .Where(v => (!string.IsNullOrEmpty(v.Name) && v.Name.Contains(query, StringComparison.OrdinalIgnoreCase))
                         || (!string.IsNullOrEmpty(v.CommercialRegister) && v.CommercialRegister.Contains(query, StringComparison.OrdinalIgnoreCase))
                         || (v.ResponsiblePersons != null && v.ResponsiblePersons.Any(r => (!string.IsNullOrEmpty(r.Name) && r.Name.Contains(query, StringComparison.OrdinalIgnoreCase)) || (!string.IsNullOrEmpty(r.PhoneNumber) && r.PhoneNumber.Contains(query))))
                         || (v.Address != null && ((!string.IsNullOrEmpty(v.Address.City) && v.Address.City.Contains(query, StringComparison.OrdinalIgnoreCase)) || (!string.IsNullOrEmpty(v.Address.Street) && v.Address.Street.Contains(query, StringComparison.OrdinalIgnoreCase))))
                );

            if (vendors is null || !vendors.Any()) return System.Array.Empty<ClientViewModel>();
            return _mapper.Map<IEnumerable<ClientViewModel>>(vendors);
        }

        public bool CreateVendor(CreateVendorViewModel vendorViewModel)
        {
            if (vendorViewModel is null) return false;
            // Validate responsible persons list
            if (vendorViewModel.ResponsiblePersons == null || !vendorViewModel.ResponsiblePersons.Any()) return false;
            if (vendorViewModel.ResponsiblePersons.Any(p => string.IsNullOrWhiteSpace(p.Name) || string.IsNullOrWhiteSpace(p.Phone))) return false;
            if (vendorViewModel.ResponsiblePersons.Any(p => isPhoneNumberExist(p.Phone))) return false;
            if (isCommercialRegisterExist(vendorViewModel.CommercialRegister ?? "")) return false;
            try
            {
                var vendor = new Vendor
                {
                    Name = vendorViewModel.Name,
                    CommercialRegister = vendorViewModel.CommercialRegister ?? string.Empty,
                    Address = new PrintingHouseDAL.Shared.Address
                    {
                        City = vendorViewModel.City,
                        Street = vendorViewModel.Street
                    },
                    ResponsiblePersons = vendorViewModel.ResponsiblePersons.Select(r => new ResponsiblePersonEntity
                    {
                        Name = r.Name,
                        Description = r.Description ?? string.Empty,
                        PhoneNumber = r.Phone
                    }).ToList()
                };

                _unitOfWork.GetRepository<Vendor>().Add(vendor);
                return _unitOfWork.Complete() > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool CommercialRegisterExists(string? commercialRegister) => isCommercialRegisterExist(commercialRegister ?? "");
        public bool PhoneNumberExists(string phoneNumber) => isPhoneNumberExist(phoneNumber);

        public bool DeleteVendor(int id)
        {
            try
            {
                var vendor = _unitOfWork.VendorRepository.GetByIdWithPhoneNumbers(id);
                if (vendor == null) return false;

                // Remove responsible persons first (if cascade not configured)
                if (vendor.ResponsiblePersons != null && vendor.ResponsiblePersons.Any())
                {
                    foreach (var rp in vendor.ResponsiblePersons.ToList())
                    {
                        _unitOfWork.GetRepository<ResponsiblePersonEntity>().Delete(rp);
                    }
                }

                _unitOfWork.GetRepository<Vendor>().Delete(vendor);
                return _unitOfWork.Complete() > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }

        // helper methods reused from client service
        private bool isCommercialRegisterExist(string commercialRegister)
        {
            if (string.IsNullOrEmpty(commercialRegister)) return false;
            return _unitOfWork.GetRepository<Vendor>().GetAll(X => X.CommercialRegister == commercialRegister).Any();
        }
        private bool isPhoneNumberExist(string phoneNumber)
        {
            if (string.IsNullOrEmpty(phoneNumber)) return false;
            return _unitOfWork.GetRepository<VendorPhoneNumbers>().GetAll(X => X.PhoneNumber == phoneNumber).Any()
                || _unitOfWork.GetRepository<ResponsiblePersonEntity>().GetAll(x => x.PhoneNumber == phoneNumber).Any();
        }
    }
}
