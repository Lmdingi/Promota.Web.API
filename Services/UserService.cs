using AutoMapper;
using Azure.Core;
using DataAccess.Interfaces;
using DataAccess.Models.Entity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Services.Interfaces;
using Services.Models;
using Services.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IEventRepository _eventRepository;
        private readonly IMapper _mapper;

        public UserService(IUserRepository userRepository, UserManager<IdentityUser> userManager, IEventRepository eventRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _userManager = userManager;
            _eventRepository = eventRepository;
            _mapper = mapper;
        }

        public async Task<bool> AddUserAsync(UserModel userModel, string email)
        {
            var identityUser = await _userManager.FindByEmailAsync(email);           

            if (identityUser == null)
            {
                throw new InvalidOperationException("User not found");
            }            

            var userEntity = _mapper.Map<User>(userModel);
            userEntity.IdentityUserId = identityUser.Id;

            var mediaId = Guid.NewGuid().ToString();
            var locationId = Guid.NewGuid().ToString();

            userEntity.Media = new();
            userEntity.Media.Id = mediaId;
            userEntity.MediaId = mediaId;

            userEntity.Location = new();
            userEntity.LocationId = locationId;
            userEntity.Location.Id = locationId;

            userEntity.FirstName = FixStringCase(userEntity.FirstName);
            userEntity.LastName = FixStringCase(userEntity.LastName);

            var isAdded = await _userRepository.AddUserAsync(userEntity);

            return isAdded;
        }

        public async Task<bool> AddUserByEmailAsync(string email)
        {
            var identityUser = await _userManager.FindByEmailAsync(email);

            if (identityUser == null)
            {
                throw new InvalidOperationException("User not found");
            }

            var isAdded = await _userRepository.AddUserByIdentityUserIdAsync(identityUser.Id);

            return isAdded;
        }

        public async Task<UserModel> GetCreatorByIdAsync(string creatorId)
        {
            var creator = new UserModel();         

            var identityuserId = await _userRepository.GetIdentityUserIdByUserId(creatorId);
            var identityuser = await _userManager.FindByIdAsync(identityuserId);

            if(identityuser == null)
            {
                return creator;
            }

            creator = _mapper.Map<UserModel>(identityuser);
            creator.Id = creatorId;

            return creator;
        }

        public async Task<UserModel> GetUserProfileByUserIdAsync(string userId)
        {
            var user = await _userRepository.GetUserByUserId(userId);


            var identityUser = await _userManager.FindByIdAsync(user.IdentityUserId);

            if (identityUser == null)
            {
                throw new InvalidOperationException("User not found");
            }

            var profile = _mapper.Map<UserModel>(user);
            profile.UserName = identityUser.UserName;
            profile.Email = identityUser.Email;
            profile.EventsPromotions = await _eventRepository.GetUserEventsCountAsync(userId);


            return profile;
        }

        public async Task<bool> UpdateUserProfileAsync(UserModel userModel)
        {
            var profile = await _userRepository.GetUserByUserId(userModel.Id);
            var identityUser = await _userManager.FindByIdAsync(profile.IdentityUserId);

            identityUser.UserName = userModel.UserName;

            var result = await _userManager.UpdateAsync(identityUser);

            var media = _mapper.Map<Media>(userModel.Media);
            var location = _mapper.Map<Location>(userModel.Location);

            profile.Media.ProfilePicUrl = media.ProfilePicUrl;

            profile.Location.Address = location.Address;
            profile.Location.City = location.City;
            profile.Location.Province = location.Province;
            profile.Location.Country = location.Country;

            //profile.Media.Id = profile.MediaId;
            //profile.Location.Id = profile.LocationId;

            //profile.IdentityUserId = identityUser.Id;

            profile.FirstName = FixStringCase(userModel.FirstName);
            profile.LastName = FixStringCase(userModel.LastName);            

            var updated = await _userRepository.UpdateUserProfileAsync(profile);

            return updated;
        }

        //public async Task<UserModel> GetUserByEventIdAsync(string eventId)
        //{
        //    // get infor from identity user
        //    var identityUserId = await _userRepository.GetCreatorIdByEventIdAsync(eventId);

        //    if (string.IsNullOrWhiteSpace(identityUserId))
        //    {
        //        throw new InvalidOperationException("User not found");
        //    }

        //    var identityUser = await _userManager.FindByIdAsync(identityUserId);

        //    if (identityUser == null)
        //    {
        //        throw new InvalidOperationException("User not found");
        //    }

        //    var user = _mapper.Map<UserModel>(identityUser);

        //    return user;
        //}


        private static string FixStringCase(string value)
        {

            string trimmed = value.Trim();
            string result = char.ToUpper(trimmed[0]) + trimmed.Substring(1).ToLower();

            return result.Trim();
        }
    }
}
