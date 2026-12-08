using Team5.Api.Interfaces;
using Team5.Api.Models;
using Team5.Api.Enums;

namespace Team5.Api.Services
{
    public class ResourceService
    {
        private readonly IResourceRepository resourceRepository;
        private readonly IReservationRepository reservationRepository;

        public ResourceService(IResourceRepository resourceRepository, IReservationRepository reservationRepository)
        {
            this.resourceRepository = resourceRepository;
            this.reservationRepository = reservationRepository;
        }

        public IEnumerable<Resource> GetResources()
        {
            return resourceRepository.GetResources();
        }

        public Resource GetResourceById(int resourceId)
        {
            return resourceRepository.GetResourceById(resourceId);
        }

        public IEnumerable<Resource> GetResourcesByType(ResourceType type)
        {
            return resourceRepository.GetResources()
                .Where(r => r.Type == type)
                .ToList();
        }

        public IEnumerable<Resource> GetResourcesByStatus(ResourceStatus status)
        {
            return resourceRepository.GetResources()
                .Where(r => r.Status == status)
                .ToList();
        }

        public IEnumerable<Resource> GetResourcesByCapacity(int capacity)
        {
            return resourceRepository.GetResources()
                .Where(r => IsRoom(r.Type) && r.Capacity >= capacity)   // CHANGED: classrooms and simulation rooms
                .ToList();
        }

        // Classrooms and simulation rooms have seats; laptops, tablets and projectors don't.
        private static bool IsRoom(ResourceType type) =>
            type is ResourceType.Classroom or ResourceType.SimulationRoom;

        private void ValidateResource(Resource resource)
        {
            if (string.IsNullOrWhiteSpace(resource.Name))
            {
                throw new ArgumentException("Resource name is required.");
            }

            if (string.IsNullOrWhiteSpace(resource.Description))
            {
                throw new ArgumentException("Resource description is required.");
            }

            if (IsRoom(resource.Type))   // CHANGED: was resource.Type == ResourceType.Classroom
            {
                if (resource.Capacity == null || resource.Capacity <= 0)
                {
                    throw new ArgumentException("A room must have a capacity greater than zero.");
                }
            }
            else
            {
                if (resource.Capacity != null)
                {
                    throw new ArgumentException("Equipment should not have a capacity.");
                }
            }
        }

        public void CreateResource(Resource resource)
        {
            ValidateResource(resource);

            resource.CreatedAt = DateTime.UtcNow;

            resourceRepository.CreateResource(resource);
            resourceRepository.Save();
        }

        public void UpdateResource(int resourceId, Resource resource)
        {
            ValidateResource(resource);

            Resource existingResource = resourceRepository.GetResourceById(resourceId);

            existingResource.Name = resource.Name;
            existingResource.Description = resource.Description;
            existingResource.Type = resource.Type;
            existingResource.Capacity = resource.Capacity;
            existingResource.Specifications = resource.Specifications;

            resourceRepository.UpdateResource(existingResource);
            resourceRepository.Save();
        }

        public void DeleteResource(int resourceId)
        {
            resourceRepository.GetResourceById(resourceId);

            bool hasReservations = reservationRepository.GetReservations().Any(r => r.ResourceId == resourceId);

            if (hasReservations)
            {
                throw new InvalidOperationException("Cannot delete a resource that has reservations.");
            }

            resourceRepository.DeleteResource(resourceId);
            resourceRepository.Save();
        }

        public void ChangeResourceStatus(int resourceId, ResourceStatus status)
        {
            Resource resource = resourceRepository.GetResourceById(resourceId);

            if (!Enum.IsDefined(typeof(ResourceStatus), status))
            {
                throw new ArgumentException("Invalid resource status.");
            }

            resource.Status = status;

            resourceRepository.UpdateResource(resource);
            resourceRepository.Save();
        }
    }
}