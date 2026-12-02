using System.ComponentModel.DataAnnotations;
using Team5.Api.Enums;

namespace Team5.Api.Models
{
    public class Resource
    {

        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        public ResourceType Type { get; set; }

        public int? Capacity { get; set; }

        [MaxLength(500)]
        public string? Specifications { get; set; }

        public ResourceStatus Status { get; set; } = ResourceStatus.Available;
        

        public bool IsDeleted { get; set; } = false; //soft delete flag (to keep track of resources that are no longer in use but still need to be retained for historical data)

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow; // UtcNow because we want to store the time in UTC format (universal time) in the database, which is a common practice for storing timestamps in a consistent manner.

        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();

    }
}
