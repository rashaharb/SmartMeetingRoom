using MeetingRoomAPI.DTOs;

namespace MeetingRoomAPI.Services
{
    public interface IUserService
    {
        Task<IEnumerable<UserDTO>> GetAllUsersAsync();
        Task<UserDTO?> GetUserByIdAsync(string id); // Changed from int to string
        Task<UserDTO> CreateUserAsync(CreateUserDTO createUserDto);
        Task<UserDTO?> UpdateUserAsync(string id, UpdateUserDTO updateUserDto); // Changed from int to string
        Task<bool> DeleteUserAsync(string id); // Changed from int to string
    }
}