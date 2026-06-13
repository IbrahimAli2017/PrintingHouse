using System;
using PrintingHouseBLL.ViewModels;
using System.Collections.Generic;

namespace PrintingHouseBLL.Services
{
    public interface IVendorService
    {
        IEnumerable<ClientViewModel> GetAllVendors();
        IEnumerable<ClientViewModel> SearchVendors(string? query);
        bool CreateVendor(CreateVendorViewModel vendorViewModel);
        bool CommercialRegisterExists(string? commercialRegister);
        bool PhoneNumberExists(string phoneNumber);
        bool DeleteVendor(int id);
        UpdatedVendorViewModel? GetVendorToUpdate(int id);
        bool UpdateVendor(int id, UpdatedVendorViewModel updatedVendorViewModel);
    }
}
