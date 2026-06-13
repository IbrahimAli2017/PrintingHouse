using AutoMapper;
using PrintingHouseBLL.ViewModels;
using PrintingHouseDAL.Entity;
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
			CreateMap<Client, ClientViewModel>()
				.ForMember(dest => dest.PhoneNumbers, opts => opts.MapFrom(src => src.ClientPhoneNumbers.
				Select(X => X.PhoneNumber).ToList()
			))
				.ForMember(dest => dest.City, opts => opts.MapFrom(src => src.Address.City))
				.ForMember(dest => dest.Street, opts => opts.MapFrom(src => src.Address.Street))
				.ForMember(dest => dest.Address, opts => opts.Ignore())
				.ForMember(dest => dest.ResponsibleName, opts => opts.Ignore());

			CreateMap<CreateClientViewModel, Client>()
				.ForMember(dest => dest.Address, opts => opts.MapFrom(src => new Address
				{
					City = src.City,
					Street = src.Street,
				}));

			CreateMap<UpdatedClientViewModel, Client>()
				.AfterMap((src, dest) =>
				{
					dest.Address.City = src.City;
					dest.Address.Street = src.Street;
					dest.UpdatedAt = DateTime.Now;
				});
			CreateMap<Client, UpdatedClientViewModel>()
				//the client phone numbers already loaded in memory
			.ForMember(dest => dest.PhoneNumber1, opts => opts.MapFrom(src => src.ClientPhoneNumbers.FirstOrDefault()!.PhoneNumber))
			.ForMember(dest => dest.PhoneNumber2, opts => opts.MapFrom(src => src.ClientPhoneNumbers.ElementAtOrDefault(1)!.PhoneNumber))
			.ForMember(dest => dest.Street, opts => opts.MapFrom(src => src.Address.Street))
			.ForMember(dest => dest.City, opts => opts.MapFrom(src => src.Address.City));

			// Vendor mapping uses same ClientViewModel shape
			CreateMap<Vendor, ClientViewModel>()
			.ForMember(dest => dest.PhoneNumbers, opts => opts.MapFrom(src => src.ResponsiblePersons.Select(x => x.PhoneNumber).ToList()))
				.ForMember(dest => dest.City, opts => opts.MapFrom(src => src.Address.City))
				.ForMember(dest => dest.Street, opts => opts.MapFrom(src => src.Address.Street))
			.ForMember(dest => dest.Balance, opts => opts.MapFrom(src => src.Balance))
				.ForMember(dest => dest.Address, opts => opts.Ignore())
				// map first responsible person's Name into ResponsibleFname so ResponsibleName helper shows it
				.ForMember(dest => dest.ResponsibleFname, opts => opts.MapFrom(src => src.ResponsiblePersons.Select(r => r.Name).FirstOrDefault() ?? string.Empty))
				.ForMember(dest => dest.ResponsibleLname, opts => opts.MapFrom(src => string.Empty));
		}
	}
}

