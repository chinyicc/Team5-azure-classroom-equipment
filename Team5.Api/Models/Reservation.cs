using Team5.Api.Enums;

namespace Team5.Api.Models
{
    public class Reservation
    {
        public int Id { get; set; }

        public int ResourceId { get; set; }

        public Resource Resource { get; set; } = null!;

        public string UserId { get; set; } = string.Empty;

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public ReservationStatus Status { get; set; } = ReservationStatus.Confirmed;

        public DateTime CreatedAt { get; set; }
            = DateTime.UtcNow;

        public DateTime? CancelledAt { get; set; }

        public DateTime? ReturnedAt { get; set; }

    
    }
}
