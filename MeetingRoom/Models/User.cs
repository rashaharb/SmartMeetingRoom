using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace MeetingRoomAPI.Models
{
    public class User : IdentityUser
    {
        [StringLength(500)]
        public string? ProfileInfo { get; set; }

        [StringLength(20)]
        public string Role { get; set; } = "Employee"; // Admin, Employee, Guest
    }
}