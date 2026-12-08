using System.ComponentModel.DataAnnotations;

namespace Team5.Api.DTOs;

public class CreateReservationBatchDto
{
    [Required, MinLength(1)]
    public int[] ResourceIds { get; set; } = [];

    [Required]
    public DateTimeOffset? StartTime { get; set; }

    [Required]
    public DateTimeOffset? EndTime { get; set; }
}
