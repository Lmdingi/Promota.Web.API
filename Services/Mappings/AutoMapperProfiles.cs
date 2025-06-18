using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Services.Models;
using Services.Models.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EventData = DataAccess.Models.Entity.Event;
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
            CreateMap<Event, EventData>().ReverseMap();
            CreateMap<RefreshToken, RefreshTokenData>().ReverseMap();
        }

        // methods
    }
}
