using AutoMapper;
using DataAccess.Domain;
using Services.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Mappings
{
    public class AutoMapperProfiles : Profile
    {
        // props

        // fields

        // ctors
        public AutoMapperProfiles()
        {
            CreateMap<EventInformationDto, EventInformation>().ReverseMap();
        }

        // methods
    }
}
