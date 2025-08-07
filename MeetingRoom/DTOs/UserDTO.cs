namespace MeetingRoomAPI.DTOs
{
    public class UserDTO
    {
        public string ID { get; set; } = string.Empty; // Changed from int to string
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string Role { get; set; } = string.Empty;
        public string? ProfileInfo { get; set; }
    }

    public class CreateUserDTO
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = "Employee";
        public string? ProfileInfo { get; set; }
    }

    public class UpdateUserDTO
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string Role { get; set; } = string.Empty;
        public string? ProfileInfo { get; set; }
    }
}