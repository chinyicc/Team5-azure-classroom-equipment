using Moq;
using System;
using System.Collections.Generic;
using System.Text;
using Team5.Api.Interfaces;
using Team5.Api.Models;
using Team5.Api.Services;
using Team5.Api.Enums;

namespace Team5.Api.Tests.Services
{
    public class ResourceServiceTest
    {
        private readonly Mock<IResourceRepository> resourceRepository;
        private readonly Mock<IReservationRepository> reservationRepository;
        private readonly ResourceService resourceService;

        public ResourceServiceTest()
        {
            resourceRepository = new Mock<IResourceRepository>();
            reservationRepository = new Mock<IReservationRepository>();

            resourceService = new ResourceService(resourceRepository.Object,reservationRepository.Object);
        }

        [Fact]
        public void GetResources_ReturnsAllResources()
        {
            // Arrange
            var resources = new List<Resource>
            {
                new Resource { Id = 101, Name = "Dell Laptop" },
                new Resource { Id = 102, Name = "Lenovo Laptop" },
                new Resource { Id = 201, Name = "Epson Projector" }
            };

            resourceRepository.Setup(r => r.GetResources()).Returns(resources);

            // Act
            var result = resourceService.GetResources();

            // Assert
            Assert.Equal(3, result.Count());
        }

        [Fact]
        public void GetResourceById_ReturnsCorrectResource()
        {
            // Arrange
            var resource = new Resource
            {
                Id = 101,
                Name = "Dell Laptop"
            };

            resourceRepository.Setup(r => r.GetResourceById(101)).Returns(resource);

            // Act
            var result = resourceService.GetResourceById(101);

            // Assert
            Assert.Equal(101, result.Id);
            Assert.Equal("Dell Laptop", result.Name);
        }

        [Theory]
        [InlineData(ResourceType.Laptop, 2)]
        [InlineData(ResourceType.Projector, 1)]
        [InlineData(ResourceType.Classroom, 1)]
        [InlineData(ResourceType.Tablet, 0)]
        public void GetResourcesByType_ReturnsCorrectResources(ResourceType type, int expectedCount)
        {
            // Arrange
            var resources = new List<Resource>
            {
                new Resource { Id = 101, Type = ResourceType.Laptop },
                new Resource { Id = 102, Type = ResourceType.Laptop },
                new Resource { Id = 201, Type = ResourceType.Projector },
                new Resource { Id = 301, Type = ResourceType.Classroom }
            };

            resourceRepository.Setup(r => r.GetResources()).Returns(resources);

            // Act
            var result = resourceService.GetResourcesByType(type);

            // Assert
            Assert.Equal(expectedCount, result.Count());
            Assert.All(result, r => Assert.Equal(type, r.Type));
        }

        [Theory]
        [InlineData(ResourceStatus.Available, 2)]
        [InlineData(ResourceStatus.Maintenance, 1)]
        [InlineData(ResourceStatus.Unavailable, 1)]
        public void GetResourcesByStatus_ReturnsCorrectResources(ResourceStatus status, int expectedCount)
        {
            // Arrange
            var resources = new List<Resource>
            {
                new Resource { Id = 101, Status = ResourceStatus.Available },
                new Resource { Id = 102, Status = ResourceStatus.Available },
                new Resource { Id = 103, Status = ResourceStatus.Maintenance },
                new Resource { Id = 104, Status = ResourceStatus.Unavailable }
            };

            resourceRepository.Setup(r => r.GetResources()).Returns(resources);

            // Act
            var result = resourceService.GetResourcesByStatus(status);

            // Assert
            Assert.Equal(expectedCount, result.Count());
            Assert.All(result, r => Assert.Equal(status, r.Status));
        }

        [Theory]
        [InlineData(20, 3)]
        [InlineData(30, 2)]
        [InlineData(50, 1)]
        [InlineData(70, 0)]
        public void GetResourcesByCapacity_ReturnsCorrectClassrooms(int capacity, int expectedCount)
        {
            // Arrange
            var resources = new List<Resource>
            {
                new Resource { Id = 301, Type = ResourceType.Classroom, Capacity = 20 },
                new Resource { Id = 302, Type = ResourceType.Classroom, Capacity = 35 },
                new Resource { Id = 303, Type = ResourceType.Classroom, Capacity = 60 },
                new Resource { Id = 101, Type = ResourceType.Laptop, Capacity = null }
            };

            resourceRepository.Setup(r => r.GetResources()).Returns(resources);

            // Act
            var result = resourceService.GetResourcesByCapacity(capacity);

            // Assert
            Assert.Equal(expectedCount, result.Count());
        }

        [Theory]
        [InlineData(null)]
        [InlineData(0)]
        [InlineData(-10)]
        public void CreateResource_InvalidClassroomCapacity_ThrowsException(int? capacity)
        {
            // Arrange
            var resource = new Resource
            {
                Name = "Computer Lab",
                Description = "Classroom for students",
                Type = ResourceType.Classroom,
                Status = ResourceStatus.Available,
                Capacity = capacity
            };

            // Act and Assert
            Assert.Throws<ArgumentException>(() => resourceService.CreateResource(resource));
        }

        [Theory]
        [InlineData(ResourceType.Laptop)]
        [InlineData(ResourceType.Projector)]
        [InlineData(ResourceType.Tablet)]
        public void CreateResource_EquipmentWithCapacity_ThrowsException(ResourceType type)
        {
            // Arrange
            var resource = new Resource
            {
                Name = "Equipment",
                Description = "Equipment for students",
                Type = type,
                Status = ResourceStatus.Available,
                Capacity = 10
            };

            // Act and Assert
            Assert.Throws<ArgumentException>(() => resourceService.CreateResource(resource));
        }

        [Fact]
        public void CreateResource_ValidResource_CreatesAndSaves()
        {
            // Arrange
            var resource = new Resource
            {
                Name = "Dell Laptop",
                Description = "Laptop for students",
                Type = ResourceType.Laptop,
                Status = ResourceStatus.Available,
                Capacity = null
            };

            // Act
            resourceService.CreateResource(resource);

            // Assert
            resourceRepository.Verify(r => r.CreateResource(resource), Times.Once());

            resourceRepository.Verify(r => r.Save(), Times.Once());
        }


        [Fact]
        public void DeleteResource_WithReservations_ThrowsException()
        {
            // Arrange
            var resource = new Resource
            {
                Id = 101,
                Name = "Dell Laptop"
            };

            var reservations = new List<Reservation>
            {
                new Reservation { Id = 1, ResourceId = 101 }
            };

            resourceRepository.Setup(r => r.GetResourceById(101)).Returns(resource);

            reservationRepository.Setup(r => r.GetReservations()).Returns(reservations);

            // Act and Assert
            Assert.Throws<InvalidOperationException>(() => resourceService.DeleteResource(101));

            resourceRepository.Verify(r => r.DeleteResource(101), Times.Never());

            resourceRepository.Verify(r => r.Save(), Times.Never());
        }

    }
}
