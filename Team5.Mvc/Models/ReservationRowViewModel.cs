namespace Team5.Mvc.Models;

public class ReservationRowViewModel
{
    public int Id { get; set; }
    public int ResourceId { get; set; }
    public string? ResourceName { get; set; }
    public string UserId { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? CancelledAt { get; set; }
    public DateTime? ReturnedAt { get; set; }

    public bool IsConfirmed => Status == "Confirmed";
    public bool HasStarted => StartTime <= DateTime.UtcNow;
}