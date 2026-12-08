using System.ComponentModel.DataAnnotations;

namespace Team5.Mvc.Models;

public class ResourceFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Enter a name.")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Enter a description.")]
    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Choose a type.")]
    public string Type { get; set; } = string.Empty;

    [Range(1, 1000, ErrorMessage = "Capacity must be between 1 and 1000.")]
    public int? Capacity { get; set; }

    [StringLength(500)]
    public string? Specifications { get; set; }

    [Required]
    public string Status { get; set; } = "Available";
}