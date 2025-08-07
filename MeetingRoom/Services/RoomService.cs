using Microsoft.EntityFrameworkCore;
using MeetingRoomAPI.Data;
using MeetingRoomAPI.DTOs;
using MeetingRoomAPI.Models;

namespace MeetingRoomAPI.Services
{
    public class RoomService : IRoomService
    {
        private readonly ApplicationDbContext _context;

        public RoomService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<RoomDTO>> GetAllRoomsAsync()
        {
            var rooms = await _context.Rooms
                .Select(r => new RoomDTO
                {
                    ID = r.ID,
                    Name = r.Name,
                    Capacity = r.Capacity,
                    Location = r.Location,
                    Features = r.Features,
                    Is_available = r.Is_available
                })
                .ToListAsync();

            return rooms;
        }

        public async Task<RoomDTO?> GetRoomByIdAsync(int id)
        {
            var room = await _context.Rooms
                .Where(r => r.ID == id)
                .Select(r => new RoomDTO
                {
                    ID = r.ID,
                    Name = r.Name,
                    Capacity = r.Capacity,
                    Location = r.Location,
                    Features = r.Features,
                    Is_available = r.Is_available
                })
                .FirstOrDefaultAsync();

            return room;
        }

        public async Task<RoomDTO> CreateRoomAsync(CreateRoomDTO createRoomDto)
        {
            var room = new Room
            {
                Name = createRoomDto.Name,
                Capacity = createRoomDto.Capacity,
                Location = createRoomDto.Location,
                Features = createRoomDto.Features,
                Is_available = createRoomDto.Is_available
            };

            _context.Rooms.Add(room);
            await _context.SaveChangesAsync();

            return new RoomDTO
            {
                ID = room.ID,
                Name = room.Name,
                Capacity = room.Capacity,
                Location = room.Location,
                Features = room.Features,
                Is_available = room.Is_available
            };
        }

        public async Task<RoomDTO?> UpdateRoomAsync(int id, UpdateRoomDTO updateRoomDto)
        {
            var room = await _context.Rooms.FindAsync(id);
            if (room == null)
                return null;

            room.Name = updateRoomDto.Name;
            room.Capacity = updateRoomDto.Capacity;
            room.Location = updateRoomDto.Location;
            room.Features = updateRoomDto.Features;
            room.Is_available = updateRoomDto.Is_available;

            await _context.SaveChangesAsync();

            return new RoomDTO
            {
                ID = room.ID,
                Name = room.Name,
                Capacity = room.Capacity,
                Location = room.Location,
                Features = room.Features,
                Is_available = room.Is_available
            };
        }

        public async Task<bool> DeleteRoomAsync(int id)
        {
            var room = await _context.Rooms.FindAsync(id);
            if (room == null)
                return false;

            _context.Rooms.Remove(room);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<RoomDTO>> GetAvailableRoomsAsync()
        {
            var rooms = await _context.Rooms
                .Where(r => r.Is_available)
                .Select(r => new RoomDTO
                {
                    ID = r.ID,
                    Name = r.Name,
                    Capacity = r.Capacity,
                    Location = r.Location,
                    Features = r.Features,
                    Is_available = r.Is_available
                })
                .ToListAsync();

            return rooms;
        }
    }
}