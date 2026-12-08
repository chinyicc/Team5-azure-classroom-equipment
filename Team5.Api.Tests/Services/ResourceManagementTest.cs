using Moq;
using Team5.Api.Enums;
using Team5.Api.Interfaces;
using Team5.Api.Models;
using Team5.Api.Services;

namespace Team5.Api.Tests.Services
{
    // Unit tests for admin operations in ResourceService: update, delete, change status.
    public class ResourceManagementTest
    {
        private readonly Mock<IResourceRepository> resourceRepository = new();
        private readonly Mock<IReservationRepository> reservationRepository = new();
        private readonly ResourceService resourceService;

        public ResourceManagementTest()
        {
            resourceService = new ResourceService(resourceRepository.Object, reservationRepository.Object);
        }

        [Fact]
        public void UpdateResource_ValidData_CopiesFieldsAndSaves()
        {
            var existing = new Resource
            {
                Id = 301,
                Name = "Computer Lab A",
                Description = "Floor 1, A-101",
                Type = ResourceType.Classroom,
                Capacity = 35,
                Status = ResourceStatus.Maintenance
            };
            resourceRepository.Setup(r => r.GetResourceById(301)).Returns(existing);

            var change = new Resource { Name = "Computer Lab A", Description = "Floor 1, A-101 (renovated)", Type = ResourceType.Classroom, Capacity = 40 };

            resourceService.UpdateResource(301, change);

            Assert.Equal("Floor 1, A-101 (renovated)", existing.Description);
            Assert.Equal(40, existing.Capacity);
            Assert.Equal(ResourceStatus.Maintenance, existing.Status); // status is not changed by an update
            resourceRepository.Verify(r => r.UpdateResource(existing), Times.Once());
            resourceRepository.Verify(r => r.Save(), Times.Once());
        }

        [Fact]
        public void UpdateResource_ClassroomWithoutCapacity_ThrowsAndDoesNotSave()
        {
            var change = new Resource { Name = "Lab", Description = "Room", Type = ResourceType.Classroom, Capacity = null };

            Assert.Throws<ArgumentException>(() => resourceService.UpdateResource(301, change));
            resourceRepository.Verify(r => r.Save(), Times.Never());
        }

        [Fact]
        public void DeleteResource_NoReservations_DeletesAndSaves()
        {
            resourceRepository.Setup(r => r.GetResourceById(204)).Returns(new Resource { Id = 204, Name = "Optoma Projector" });
            reservationRepository.Setup(r => r.GetReservations()).Returns(new List<Reservation>
            {
                new Reservation { Id = 1, ResourceId = 101 } 
            });

            resourceService.DeleteResource(204);

            resourceRepository.Verify(r => r.DeleteResource(204), Times.Once());
            resourceRepository.Verify(r => r.Save(), Times.Once());
        }

        [Fact]
        public void DeleteResource_OnlyCancelledReservations_StillThrows()
        {
            resourceRepository.Setup(r => r.GetResourceById(103)).Returns(new Resource { Id = 103 });
            reservationRepository.Setup(r => r.GetReservations()).Returns(new List<Reservation>
            {
                new Reservation { Id = 7, ResourceId = 103, Status = ReservationStatus.Cancelled }
            });

            Assert.Throws<InvalidOperationException>(() => resourceService.DeleteResource(103));
            resourceRepository.Verify(r => r.DeleteResource(It.IsAny<int>()), Times.Never());
        }

        [Theory]
        [InlineData(ResourceStatus.Maintenance)]
        [InlineData(ResourceStatus.Unavailable)]
        [InlineData(ResourceStatus.Available)]
        public void ChangeResourceStatus_ValidStatus_UpdatesAndSaves(ResourceStatus newStatus)
        {
            var resource = new Resource { Id = 101, Status = ResourceStatus.Available };
            resourceRepository.Setup(r => r.GetResourceById(101)).Returns(resource);

            resourceService.ChangeResourceStatus(101, newStatus);

            Assert.Equal(newStatus, resource.Status);
            resourceRepository.Verify(r => r.Save(), Times.Once());
        }

        [Fact]
        public void ChangeResourceStatus_UndefinedValue_ThrowsAndDoesNotSave()
        {
            resourceRepository.Setup(r => r.GetResourceById(101)).Returns(new Resource { Id = 101 });

            Assert.Throws<ArgumentException>(() => resourceService.ChangeResourceStatus(101, (ResourceStatus)99));
            resourceRepository.Verify(r => r.Save(), Times.Never());
        }
    }
}