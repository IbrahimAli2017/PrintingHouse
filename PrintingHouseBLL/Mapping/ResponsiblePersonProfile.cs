using AutoMapper;
using PrintingHouseBLL.ViewModels;
using PrintingHouseDAL.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrintingHouseBLL.Mapping
{
    public class ResponsiblePersonProfile : Profile
    {
        public ResponsiblePersonProfile()
        {
            CreateMap<ResponsiblePersonEntity, ResponsiblePersonViewModel>()
                .ReverseMap();
        }
    }
}
