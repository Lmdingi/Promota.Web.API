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
            CreateMap<EventModel, Event>().ReverseMap();
            CreateMap<RefreshTokenModel, RefreshToken>().ReverseMap();
            CreateMap<UserModel, User>().ReverseMap();
            CreateMap<EmailModel, EmailTemplate>().ReverseMap();
            CreateMap<MediaModel, Media>().ReverseMap();
            CreateMap<EventLocationModel, EventLocation>().ReverseMap();

            CreateMap<UserModel, IdentityUser>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());
            CreateMap<IdentityUser, UserModel>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());

        }
    }
}
