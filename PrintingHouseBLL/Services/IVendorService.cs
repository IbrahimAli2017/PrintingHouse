using System;
using System.Collections.Generic;
using PrintingHouseBLL.ViewModels.ClientVm;
using PrintingHouseBLL.ViewModels.VendorVm;

namespace PrintingHouseBLL.Services
{
    public interface IVendorService
    {
        IEnumerable<VendorViewModel> GetAllVendors();
        IEnumerable<VendorViewModel> SearchVendors(string? query);
        bool CreateVendor(CreateVendorViewModel vendorViewModel);
        bool CommercialRegisterExists(string? commercialRegister);
        bool PhoneNumberExists(string phoneNumber);
        bool DeleteVendor(int id);
        UpdatedVendorViewModel? GetVendorToUpdate(int id);
        bool UpdateVendor(int id, UpdatedVendorViewModel updatedVendorViewModel);
    }
}
