using System.ComponentModel.DataAnnotations;

namespace MeetingRoomAPI.Models
{
    public class Room
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public int Capacity { get; set; }

        [Required]
        [StringLength(200)]
        public string Location { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Features { get; set; }

        public bool Is_available { get; set; } = true;
    }
}