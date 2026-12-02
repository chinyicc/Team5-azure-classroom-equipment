using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using Team5.Api.Enums;

namespace Team5.Api.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; }
            = DateTime.UtcNow;

        public ICollection<Reservation> Reservations { get; set; }
            = new List<Reservation>();

        public UserRole Role { get; set; } = UserRole.Student;
    }
}
