namespace MeetingRoomAPI.DTOs
{
    public class RoomDTO
    {
        public int ID { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public string Location { get; set; } = string.Empty;
        public string? Features { get; set; }
        public bool Is_available { get; set; }
    }

    public class CreateRoomDTO
    {
        public string Name { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public string Location { get; set; } = string.Empty;
        public string? Features { get; set; }
        public bool Is_available { get; set; } = true;
    }

    public class UpdateRoomDTO
    {
        public string Name { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public string Location { get; set; } = string.Empty;
        public string? Features { get; set; }
        public bool Is_available { get; set; }
    }
}