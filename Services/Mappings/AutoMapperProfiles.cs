using AutoMapper;
using DataAccess.Models.Entity;
using Microsoft.AspNetCore.Identity;
using Services.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Mappings
{
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            CreateMap<EventInformation, Event>().ReverseMap();
            CreateMap<RefreshTokenInformaition, RefreshToken>().ReverseMap();
            CreateMap<UserInfomation, IdentityUser>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());
            CreateMap<IdentityUser, UserInfomation>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());
        }
    }
}
