using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MeetingRoomAPI.Data;
using MeetingRoomAPI.DTOs;
using MeetingRoomAPI.Models;

namespace MeetingRoomAPI.Services
{
    public class UserService : IUserService
    {
        private readonly UserManager<User> _userManager;

        public UserService(UserManager<User> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IEnumerable<UserDTO>> GetAllUsersAsync()
        {
            var users = await _userManager.Users
                .Select(u => new UserDTO
                {
                    ID = u.Id,
                    Username = u.UserName!,
                    Email = u.Email!,
                    PhoneNumber = u.PhoneNumber,
                    Role = u.Role,
                    ProfileInfo = u.ProfileInfo
                })
                .ToListAsync();

            return users;
        }

        public async Task<UserDTO?> GetUserByIdAsync(string id) // Changed from int to string
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return null;

            return new UserDTO
            {
                ID = user.Id,
                Username = user.UserName!,
                Email = user.Email!,
                PhoneNumber = user.PhoneNumber,
                Role = user.Role,
                ProfileInfo = user.ProfileInfo
            };
        }

        public async Task<UserDTO> CreateUserAsync(CreateUserDTO createUserDto)
        {
            var user = new User
            {
                UserName = createUserDto.Username,
                Email = createUserDto.Email,
                PhoneNumber = createUserDto.PhoneNumber,
                Role = createUserDto.Role,
                ProfileInfo = createUserDto.ProfileInfo
            };

            var result = await _userManager.CreateAsync(user, createUserDto.Password);
            if (!result.Succeeded)
            {
                throw new Exception(string.Join(", ", result.Errors.Select(e => e.Description)));
            }

            return new UserDTO
            {
                ID = user.Id,
                Username = user.UserName!,
                Email = user.Email!,
                PhoneNumber = user.PhoneNumber,
                Role = user.Role,
                ProfileInfo = user.ProfileInfo
            };
        }

        public async Task<UserDTO?> UpdateUserAsync(string id, UpdateUserDTO updateUserDto) // Changed from int to string
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return null;

            user.UserName = updateUserDto.Username;
            user.Email = updateUserDto.Email;
            user.PhoneNumber = updateUserDto.PhoneNumber;
            user.Role = updateUserDto.Role;
            user.ProfileInfo = updateUserDto.ProfileInfo;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                throw new Exception(string.Join(", ", result.Errors.Select(e => e.Description)));
            }

            return new UserDTO
            {
                ID = user.Id,
                Username = user.UserName!,
                Email = user.Email!,
                PhoneNumber = user.PhoneNumber,
                Role = user.Role,
                ProfileInfo = user.ProfileInfo
            };
        }

        public async Task<bool> DeleteUserAsync(string id) // Changed from int to string
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return false;

            var result = await _userManager.DeleteAsync(user);
            return result.Succeeded;
        }
    }
}