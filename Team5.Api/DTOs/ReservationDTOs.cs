using System.ComponentModel.DataAnnotations;
using Team5.Api.Enums;

namespace Team5.Api.DTOs
{
    public class ReservationDto
    {
        public int Id { get; set; }
        public int ResourceId { get; set; }
        public string? ResourceName { get; set; }
        public string UserId { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public ReservationStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? CancelledAt { get; set; }
        public DateTime? ReturnedAt { get; set; }
    }

    // Body of POST /api/reservations.
    // UserId taken from the logged-in user
    // Status: service sets Confirmed).
    public class CreateReservationDto
    {
        [Range(1, int.MaxValue)]
        public int ResourceId { get; set; }

        [Required]
        public DateTimeOffset? StartTime { get; set; }

        [Required]
        public DateTimeOffset? EndTime { get; set; }
    }

    // Body of PUT /api/reservations/{id}
    public class UpdateReservationDto
    {
        [Range(1, int.MaxValue)]
        public int ResourceId { get; set; }

        [Required]
        public DateTimeOffset? StartTime { get; set; }

        [Required]
        public DateTimeOffset? EndTime { get; set; }
    }
}