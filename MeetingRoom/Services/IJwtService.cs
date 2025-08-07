using MeetingRoomAPI.DTOs;
using MeetingRoomAPI.Models;
using System.Security.Claims;

namespace MeetingRoomAPI.Services
{
    public interface IJwtService
    {
        Task<AuthResponseDTO> GenerateTokenAsync(User user);
        Task<AuthResponseDTO> RefreshTokenAsync(string token, string refreshToken);
        string GenerateRefreshToken();
        ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
    }
}