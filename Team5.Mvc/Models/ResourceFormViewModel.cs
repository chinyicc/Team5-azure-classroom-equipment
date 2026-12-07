
using System.ComponentModel.DataAnnotations;

namespace Team5.Mvc.Models;

public class ResourceFormViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public string Type { get; set; } = string.Empty;

    [Range(1, 1000)]
    public int? Capacity { get; set; }

    [StringLength(500)]
    public string? Specifications { get; set; }

    public string Status { get; set; } = "Available";
}
