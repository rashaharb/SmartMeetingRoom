using Microsoft.AspNetCore.Identity;
using MeetingRoomAPI.DTOs;
using MeetingRoomAPI.Models;

namespace MeetingRoomAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<User> _userManager;
        private readonly IJwtService _jwtService;

        public AuthService(UserManager<User> userManager, IJwtService jwtService)
        {
            _userManager = userManager;
            _jwtService = jwtService;
        }

        public async Task<AuthResponseDTO> RegisterAsync(RegisterDTO registerDto)
        {
            var existingUser = await _userManager.FindByEmailAsync(registerDto.Email);
            if (existingUser != null)
            {
                return new AuthResponseDTO { IsSuccess = false, Message = "User already exists" };
            }

            var user = new User
            {
                UserName = registerDto.Username,
                Email = registerDto.Email,
                PhoneNumber = registerDto.PhoneNumber,
                ProfileInfo = registerDto.ProfileInfo,
                Role = registerDto.Role
            };

            var result = await _userManager.CreateAsync(user, registerDto.Password);
            if (!result.Succeeded)
            {
                return new AuthResponseDTO
                {
                    IsSuccess = false,
                    Message = string.Join(", ", result.Errors.Select(e => e.Description))
                };
            }

            // Add role
            await _userManager.AddToRoleAsync(user, registerDto.Role);

            return await _jwtService.GenerateTokenAsync(user);
        }

        public async Task<AuthResponseDTO> LoginAsync(LoginDTO loginDto)
        {
            var user = await _userManager.FindByEmailAsync(loginDto.Email);
            if (user == null)
            {
                return new AuthResponseDTO { IsSuccess = false, Message = "Invalid credentials" };
            }

            var isPasswordValid = await _userManager.CheckPasswordAsync(user, loginDto.Password);
            if (!isPasswordValid)
            {
                return new AuthResponseDTO { IsSuccess = false, Message = "Invalid credentials" };
            }

            return await _jwtService.GenerateTokenAsync(user);
        }

        public async Task<AuthResponseDTO> RefreshTokenAsync(RefreshTokenDTO refreshTokenDto)
        {
            return await _jwtService.RefreshTokenAsync(refreshTokenDto.Token, refreshTokenDto.RefreshToken);
        }
    }
}