
namespace Team5.Mvc.Models;

public class ResourceViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public int? Capacity { get; set; }
    public string? Specifications { get; set; }
    public string Status { get; set; } = string.Empty;
}
