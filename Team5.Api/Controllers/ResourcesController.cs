using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Team5.Api.DTOs;
using Team5.Api.Enums;
using Team5.Api.Mapper;
using Team5.Api.Services;

namespace Team5.Api.Controllers
{
    [ApiController]
    [Route("api/resources")]
    [Authorize] // every endpoint needs a logged-in user; admin-only ones add Roles = "Admin"
    public class ResourcesController : ControllerBase
    {
        private readonly ResourceService resourceService;
        private readonly ReservationService reservationService;

        public ResourcesController(ResourceService resourceService, ReservationService reservationService)
        {
            this.resourceService = resourceService;
            this.reservationService = reservationService;
        }

        // ---------- Browse (all members) ----------

        // GET api/resources
        [HttpGet]
        public ActionResult<IEnumerable<ResourceDto>> GetResources()
        {
            return Ok(resourceService.GetResources().Select(r => r.ToDto()));
        }

        // GET api/resources/301
        [HttpGet("{id:int}")]
        public ActionResult<ResourceDto> GetResourceById(int id)
        {
            return Ok(resourceService.GetResourceById(id).ToDto());
        }

        // GET api/resources/type/Laptop
        [HttpGet("type/{type}")]
        public ActionResult<IEnumerable<ResourceDto>> GetResourcesByType(ResourceType type)
        {
            return Ok(resourceService.GetResourcesByType(type).Select(r => r.ToDto()));
        }

        // GET api/resources/status/Available
        [HttpGet("status/{status}")]
        public ActionResult<IEnumerable<ResourceDto>> GetResourcesByStatus(ResourceStatus status)
        {
            return Ok(resourceService.GetResourcesByStatus(status).Select(r => r.ToDto()));
        }

        // GET api/resources/capacity/30 : classrooms with at least 30 seats
        [HttpGet("capacity/{minCapacity:int}")]
        public ActionResult<IEnumerable<ResourceDto>> GetResourcesByCapacity(int minCapacity)
        {
            return Ok(resourceService.GetResourcesByCapacity(minCapacity).Select(r => r.ToDto()));
        }

        // GET api/resources/301/availability?start=2026-12-10T14:00:00-05:00&end=2026-12-10T16:00:00-05:00
        [HttpGet("{id:int}/availability")]
        public ActionResult<bool> CheckAvailability(int id, [FromQuery] DateTimeOffset start, [FromQuery] DateTimeOffset end)
        {
            if (end <= start)
            {
                return BadRequest("End time must be after start time.");
            }

            bool available = reservationService.IsResourceAvailable(id, start.UtcDateTime, end.UtcDateTime);
            return Ok(available);
        }

        // ---------- Manage (admin only) ----------

        // POST api/resources
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public ActionResult<ResourceDto> CreateResource(CreateResourceDto dto)
        {
            var resource = dto.ToEntity();
            resourceService.CreateResource(resource);

            // 201 Created + a Location header pointing to GET api/resources/{id}
            return CreatedAtAction(nameof(GetResourceById), new { id = resource.Id }, resource.ToDto());
        }

        // PUT api/resources/301
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public ActionResult<ResourceDto> UpdateResource(int id, UpdateResourceDto dto)
        {
            resourceService.UpdateResource(id, dto.ToEntity());
            return Ok(resourceService.GetResourceById(id).ToDto());
        }

        // PATCH api/resources/301/status   body: { "status": "Maintenance" }
        [HttpPatch("{id:int}/status")]
        [Authorize(Roles = "Admin")]
        public ActionResult<ResourceDto> ChangeStatus(int id, UpdateResourceStatusDto dto)
        {
            resourceService.ChangeResourceStatus(id, dto.Status!.Value);
            return Ok(resourceService.GetResourceById(id).ToDto());
        }

        // DELETE api/resources/301 : refused (409) if the resource has reservations, to keep history
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteResource(int id)
        {
            resourceService.DeleteResource(id);
            return NoContent();
        }
    }
}