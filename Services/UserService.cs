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

namespace Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IMapper _mapper;

        public UserService(IUserRepository userRepository, UserManager<IdentityUser> userManager, IMapper mapper)
        {
            _userRepository = userRepository;
            _userManager = userManager;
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
    }
}
