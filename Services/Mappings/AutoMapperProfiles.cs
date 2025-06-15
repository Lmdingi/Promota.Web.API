using AutoMapper;
using DataAccess.Models.Domain;
using Microsoft.AspNetCore.Identity;
using Services.Models;
using Services.Models.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RefreshTokenData = DataAccess.Models.Entity.RefreshToken;

namespace Services.Mappings
{
    public class AutoMapperProfiles : Profile
    {
        // props

        // fields

        // ctors
        public AutoMapperProfiles()
        {
            CreateMap<EventInformationDto, EventInformationDomain>().ReverseMap(); // rm
            CreateMap<RefreshToken, RefreshTokenData>().ReverseMap();
        }

        // methods
    }
}
