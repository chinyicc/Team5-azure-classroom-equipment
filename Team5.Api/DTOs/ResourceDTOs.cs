using System.ComponentModel.DataAnnotations;
using Team5.Api.Enums;

namespace Team5.Api.DTOs
{
    public class ResourceDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public ResourceType Type { get; set; }
        public int? Capacity { get; set; }
        public string? Specifications { get; set; }
        public ResourceStatus Status { get; set; }
    }

    // Body of POST /api/resources (admin)
    // Id/CreatedAt: the server sets them.
    public class CreateResourceDto
    {
        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        // missing Type returns 400
        [Required]
        public ResourceType? Type { get; set; }
   
        [Range(1, 1000)]
        public int? Capacity { get; set; }

        [MaxLength(500)]
        public string? Specifications { get; set; }

        public ResourceStatus Status { get; set; } = ResourceStatus.Available;
    }

    // Body of PUT /api/resources/{id} (admin).
    public class UpdateResourceDto
    {
        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public ResourceType? Type { get; set; }

        [Range(1, 1000)]
        public int? Capacity { get; set; }

        [MaxLength(500)]
        public string? Specifications { get; set; }
    }

    // Body of PATCH /api/resources/{id}/status (admin).
    public class UpdateResourceStatusDto
    {
        [Required]
        public ResourceStatus? Status { get; set; }
    }
}