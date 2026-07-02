using AutoMapper;
using PrintingHouseBLL.ViewModels.ClientVm;
using PrintingHouseDAL.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseBLL.Mapping
{
    public class ClientProfile : Profile
    {
        public ClientProfile()
        {
            CreateMap<Client, ClientViewModel>()
                .ForMember(d => d.City,
                    o => o.MapFrom(s => s.Address.City))
                .ForMember(d => d.Street,
                    o => o.MapFrom(s => s.Address.Street))
                .ForMember(d => d.ResponsiblePersons,
                    o => o.MapFrom(s => s.ResponsiblePersons));

            CreateMap<CreateClientViewModel, Client>()
                .ForMember(d => d.Address,
                    o => o.MapFrom(s => new PrintingHouseDAL.Shared.Address
                    {
                        City = s.City,
                        Street = s.Street
                    }))
                .ForMember(d => d.ResponsiblePersons,
                    o => o.MapFrom(s => s.ResponsiblePersons));

            CreateMap<Client, UpdatedClientViewModel>()
                .ForMember(d => d.City,
                    o => o.MapFrom(s => s.Address.City))
                .ForMember(d => d.Street,
                    o => o.MapFrom(s => s.Address.Street))
                .ForMember(d => d.ResponsiblePersons,
                    o => o.MapFrom(s => s.ResponsiblePersons));
        }
    }
}
