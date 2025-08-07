using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MeetingRoomAPI.DTOs;
using MeetingRoomAPI.Services;

namespace MeetingRoomAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Require authentication for all endpoints
    public class RoomsController : ControllerBase
    {
        private readonly IRoomService _roomService;

        public RoomsController(IRoomService roomService)
        {
            _roomService = roomService;
        }

        // GET: api/rooms
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RoomDTO>>> GetRooms()
        {
            var rooms = await _roomService.GetAllRoomsAsync();
            return Ok(rooms);
        }

        // GET: api/rooms/5
        [HttpGet("{id}")]
        public async Task<ActionResult<RoomDTO>> GetRoom(int id)
        {
            var room = await _roomService.GetRoomByIdAsync(id);
            if (room == null)
            {
                return NotFound();
            }

            return Ok(room);
        }

        // GET: api/rooms/available
        [HttpGet("available")]
        public async Task<ActionResult<IEnumerable<RoomDTO>>> GetAvailableRooms()
        {
            var rooms = await _roomService.GetAvailableRoomsAsync();
            return Ok(rooms);
        }

        // POST: api/rooms
        [HttpPost]
        [Authorize(Roles = "Admin")] // Only admins can create rooms
        public async Task<ActionResult<RoomDTO>> CreateRoom(CreateRoomDTO createRoomDto)
        {
            try
            {
                var room = await _roomService.CreateRoomAsync(createRoomDto);
                return CreatedAtAction(nameof(GetRoom), new { id = room.ID }, room);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT: api/rooms/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")] // Only admins can update rooms
        public async Task<IActionResult> UpdateRoom(int id, UpdateRoomDTO updateRoomDto)
        {
            var room = await _roomService.UpdateRoomAsync(id, updateRoomDto);
            if (room == null)
            {
                return NotFound();
            }

            return Ok(room);
        }

        // DELETE: api/rooms/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")] // Only admins can delete rooms
        public async Task<IActionResult> DeleteRoom(int id)
        {
            var result = await _roomService.DeleteRoomAsync(id);
            if (!result)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}