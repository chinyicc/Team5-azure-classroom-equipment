using System.ComponentModel.DataAnnotations;

namespace Team5.Mvc.Models
{
    public class BookingPageViewModel
    {
        public string? Search { get; set; }
        public string? Type { get; set; }
        public string? Status { get; set; }

        public List<ResourceViewModel> Resources { get; set; } = [];

        public int ResourceId { get; set; }

        public List<int> ResourceIds { get; set; } = [];

        [Required(ErrorMessage = "Choose a reservation date:")]
        public DateOnly? Date { get; set; }

        [Required(ErrorMessage = "Choose a start time:")]
        public TimeOnly? StartTime { get; set; }

        [Required(ErrorMessage = "Choose an end time:")]
        public TimeOnly? EndTime { get; set; }
    }
}
