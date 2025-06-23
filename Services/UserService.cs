using AutoMapper;
using Azure.Core;
using DataAccess.Interfaces;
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

        public async Task<string?> GetUserIdByIdentityIdAsync(string identityId)
        {
            var userId = await _userRepository.GetUserIdByIdentityUserIdAsync(identityId);

            return userId;
        }

        public async Task<UserInfomation> GetUserInformationByUserIdAsync(string userId)
        {
            var identityUserId = await _userRepository.GetIdentityUserIdByUserIdAsync(userId);

            if (string.IsNullOrWhiteSpace(identityUserId))
            {
                throw new InvalidOperationException("User not found");
            }

            var identityUser = await _userManager.FindByIdAsync(identityUserId);

            if (identityUser == null)
            {
                throw new InvalidOperationException("User not found");
            }

            var user = _mapper.Map<UserInfomation>(identityUser);

            return user;
        }
    }
}
