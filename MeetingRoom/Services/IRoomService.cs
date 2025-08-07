using MeetingRoomAPI.DTOs;

namespace MeetingRoomAPI.Services
{
    public interface IRoomService
    {
        Task<IEnumerable<RoomDTO>> GetAllRoomsAsync();
        Task<RoomDTO?> GetRoomByIdAsync(int id);
        Task<RoomDTO> CreateRoomAsync(CreateRoomDTO createRoomDto);
        Task<RoomDTO?> UpdateRoomAsync(int id, UpdateRoomDTO updateRoomDto);
        Task<bool> DeleteRoomAsync(int id);
        Task<IEnumerable<RoomDTO>> GetAvailableRoomsAsync();
    }
}