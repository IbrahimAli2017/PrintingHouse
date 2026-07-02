using AutoMapper;
using PrintingHouseBLL.ViewModels;
using PrintingHouseBLL.ViewModels.ClientVm;
using PrintingHouseBLL.ViewModels.Receipt;
using PrintingHouseBLL.ViewModels.VendorVm;
using PrintingHouseDAL.Entity;
using PrintingHouseDAL.Entity.Accounting;
using PrintingHouseDAL.Entity.Accounting.LedgerAccounts;
using PrintingHouseDAL.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseBLL
{
	public class MappingProfile : Profile
	{
		public MappingProfile()
		{
            CreateMap<ResponsiblePersonEntity, ResponsiblePersonViewModel>();

            CreateMap<ResponsiblePersonViewModel, ResponsiblePersonEntity>();
            CreateMap<Client, ClientViewModel>()
				.ForMember(dest => dest.City, opts => opts.MapFrom(src => src.Address.City))
				.ForMember(dest => dest.Street, opts => opts.MapFrom(src => src.Address.Street));

			CreateMap<CreateClientViewModel, Client>()
				.ForMember(dest => dest.Address, opts => opts.MapFrom(src => new Address
				{
					City = src.City,
					Street = src.Street,
				}));

            
            CreateMap<UpdatedClientViewModel, Client>()
				.ForMember(x => x.ResponsiblePersons,
					o => o.Ignore())        // VERY IMPORTANT

				.AfterMap((src, dest) =>
				{
					dest.Address.City = src.City;
					dest.Address.Street = src.Street;
					dest.UpdatedAt = DateTime.Now;
				});
            // Vendor mapping uses same ClientViewModel shape
            CreateMap<Vendor, VendorViewModel>()
				.ForMember(dest => dest.City, opts => opts.MapFrom(src => src.Address.City))
				.ForMember(dest => dest.Street, opts => opts.MapFrom(src => src.Address.Street))
			.ForMember(dest => dest.Balance, opts => opts.MapFrom(src => src.Balance))
				.ForMember(dest => dest.Address, opts => opts.Ignore());
				// map first responsible person's Name into ResponsibleFname so ResponsibleName helper shows it
			CreateMap<LedgerAccount, LedgerAccountViewModel>();
            CreateMap<CreateReceiptVoucherViewModel, ReceiptVoucher>();

            CreateMap<UpdateReceiptVoucherViewModel, ReceiptVoucher>()
                .ReverseMap();

            CreateMap<ReceiptVoucher, ReceiptViewModel>()

				.ForMember(
					d => d.ClientName,
					o => o.MapFrom(s => s.Client.Name))

				.ForMember(
					d => d.CashAccountName,
					o => o.MapFrom(s => s.CashLedgerAccount.AccountName));

        }
	}
}

