using Moq;
using Team5.Api.Enums;
using Team5.Api.Interfaces;
using Team5.Api.Models;
using Team5.Api.Services;

namespace Team5.Api.Tests.Services
{
    public class ReservationServiceTest
    {
        private readonly Mock<IReservationRepository> reservationRepository;
        private readonly Mock<IResourceRepository> resourceRepository;
        private readonly ReservationService reservationService;

        public ReservationServiceTest()
        {
            reservationRepository = new Mock<IReservationRepository>();
            resourceRepository = new Mock<IResourceRepository>();

            reservationService = new ReservationService(reservationRepository.Object,resourceRepository.Object);
        }

        [Fact]
        public void GetReservations_ReturnsAllReservations()
        {
            // Arrange
            var reservations = new List<Reservation>
            {
                new Reservation { Id = 1, ResourceId = 101 },
                new Reservation { Id = 2, ResourceId = 102 },
                new Reservation { Id = 3, ResourceId = 301 }
            };

            reservationRepository.Setup(r => r.GetReservations()).Returns(reservations);

            // Act
            var result = reservationService.GetReservations();

            // Assert
            Assert.Equal(3, result.Count());
        }

        [Fact]
        public void GetReservationByUserId_ReturnsCorrectReservations()
        {
            // Arrange
            var reservations = new List<Reservation>
            {
                new Reservation { Id = 1, UserId = "S001" },
                new Reservation { Id = 2, UserId = "S001" }
            };

            reservationRepository.Setup(r => r.GetReservationByUserId("S001")).Returns(reservations);

            // Act
            var result = reservationService.GetReservationByUserId("S001");

            // Assert
            Assert.Equal(2, result.Count);
            Assert.All(result, r => Assert.Equal("S001", r.UserId));
        }

        [Fact]
        public void IsResourceAvailable_NoConflict_ReturnsTrue()
        {
            // Arrange
            var resource = new Resource
            {
                Id = 101,
                Status = ResourceStatus.Available
            };

            resourceRepository.Setup(r => r.GetResourceById(101)).Returns(resource);

            reservationRepository.Setup(r => r.GetReservations()).Returns(new List<Reservation>());

            DateTime startTime = DateTime.UtcNow.AddDays(1);
            DateTime endTime = startTime.AddHours(2);

            // Act
            bool result = reservationService.IsResourceAvailable(101, startTime, endTime);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void IsResourceAvailable_OverlappingReservation_ReturnsFalse()
        {
            // Arrange
            DateTime date = DateTime.UtcNow.Date.AddDays(1);

            var resource = new Resource
            {
                Id = 101,
                Status = ResourceStatus.Available
            };

            var reservations = new List<Reservation>
            {
                new Reservation
                {
                    Id = 1,
                    ResourceId = 101,
                    Status = ReservationStatus.Confirmed,
                    StartTime = date.AddHours(10),
                    EndTime = date.AddHours(12)
                }
            };

            resourceRepository.Setup(r => r.GetResourceById(101)).Returns(resource);

            reservationRepository.Setup(r => r.GetReservations()).Returns(reservations);

            // Act
            bool result = reservationService.IsResourceAvailable(101, date.AddHours(11), date.AddHours(13));

            // Assert
            Assert.False(result);
        }

        [Theory]
        [InlineData(ResourceStatus.Maintenance)]
        [InlineData(ResourceStatus.Unavailable)]
        public void IsResourceAvailable_UnavailableResource_ReturnsFalse(ResourceStatus status)
        {
            // Arrange
            var resource = new Resource
            {
                Id = 101,
                Status = status
            };

            resourceRepository.Setup(r => r.GetResourceById(101)).Returns(resource);

            DateTime startTime = DateTime.UtcNow.AddDays(1);
            DateTime endTime = startTime.AddHours(2);

            // Act
            bool result = reservationService.IsResourceAvailable(
                101, startTime, endTime);

            // Assert
            Assert.False(result);
        }

        [Theory]
        [InlineData(ReservationStatus.Cancelled)]
        [InlineData(ReservationStatus.Completed)]
        public void IsResourceAvailable_InactiveReservation_ReturnsTrue(
    ReservationStatus status)
        {
            // Arrange
            DateTime startTime = DateTime.UtcNow.AddDays(1);
            DateTime endTime = startTime.AddHours(2);

            var resource = new Resource
            {
                Id = 101,
                Status = ResourceStatus.Available
            };

            var reservations = new List<Reservation>
            {
                new Reservation
                {
                    Id = 1,
                    ResourceId = 101,
                    Status = status,
                    StartTime = startTime,
                    EndTime = endTime
                }
            };

            resourceRepository.Setup(r => r.GetResourceById(101)).Returns(resource);

            reservationRepository.Setup(r => r.GetReservations()).Returns(reservations);

            // Act
            bool result = reservationService.IsResourceAvailable(101, startTime, endTime);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void IsResourceAvailable_IgnoresCurrentReservation_ReturnsTrue()
        {
            // Arrange
            DateTime date = DateTime.UtcNow.Date.AddDays(1);

            var resource = new Resource
            {
                Id = 101,
                Status = ResourceStatus.Available
            };

            var reservations = new List<Reservation>
            {
                new Reservation
                {
                    Id = 1,
                    ResourceId = 101,
                    Status = ReservationStatus.Confirmed,
                    StartTime = date.AddHours(10),
                    EndTime = date.AddHours(12)
                }
            };

            resourceRepository.Setup(r => r.GetResourceById(101)).Returns(resource);

            reservationRepository.Setup(r => r.GetReservations()).Returns(reservations);

            // Act
            bool result = reservationService.IsResourceAvailable(101, date.AddHours(10), date.AddHours(13), 1);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public void CreateReservation_PastStartTime_ThrowsException()
        {
            // Arrange
            var reservation = new Reservation
            {
                ResourceId = 101,
                UserId = "S001",
                StartTime = DateTime.UtcNow.AddDays(-1),
                EndTime = DateTime.UtcNow.AddHours(-1)
            };

            // Act and Assert
            Assert.Throws<ArgumentException>(() => reservationService.CreateReservation(reservation));

            reservationRepository.Verify(r => r.CreateReservation(reservation), Times.Never());
        }

        [Fact]
        public void CreateReservation_EndBeforeStart_ThrowsException()
        {
            // Arrange
            DateTime startTime = DateTime.UtcNow.AddDays(1);

            var reservation = new Reservation
            {
                ResourceId = 101,
                UserId = "S001",
                StartTime = startTime,
                EndTime = startTime.AddHours(-1)
            };

            // Act and Assert
            Assert.Throws<ArgumentException>(() =>reservationService.CreateReservation(reservation));
        }

        [Fact]
        public void CreateReservation_ValidReservation_CreatesAndSaves()
        {
            // Arrange
            DateTime startTime = Integration.TestHelpers.Slot(1, 10, 2).Start.UtcDateTime;

            var resource = new Resource
            {
                Id = 101,
                Status = ResourceStatus.Available
            };

            var reservation = new Reservation
            {
                ResourceId = 101,
                UserId = "S001",
                StartTime = startTime,
                EndTime = startTime.AddHours(2)
            };

            resourceRepository.Setup(r => r.GetResourceById(101)).Returns(resource);

            reservationRepository.Setup(r => r.GetReservations()).Returns(new List<Reservation>());

            // Act
            reservationService.CreateReservation(reservation);

            // Assert
            Assert.Equal(ReservationStatus.Confirmed, reservation.Status);
            Assert.Null(reservation.CancelledAt);
            Assert.Null(reservation.ReturnedAt);

            reservationRepository.Verify(r => r.CreateReservation(reservation), Times.Once());

            reservationRepository.Verify(r => r.Save(), Times.Once());
        }


        [Fact]
        public void CancelReservation_ConfirmedReservation_CancelsAndSaves()
        {
            // Arrange
            var reservation = new Reservation
            {
                Id = 1,
                Status = ReservationStatus.Confirmed
            };

            reservationRepository
                .Setup(r => r.GetReservationByReservationId(1))
                .Returns(reservation);

            // Act
            reservationService.CancelReservation(1);

            // Assert
            reservationRepository.Verify(r => r.CancelReservation(1), Times.Once());

            reservationRepository.Verify(r => r.Save(), Times.Once());
        }

        [Theory]
        [InlineData(ReservationStatus.Cancelled)]
        [InlineData(ReservationStatus.Completed)]
        public void CancelReservation_InvalidStatus_ThrowsException(ReservationStatus status)
        {
            // Arrange
            var reservation = new Reservation
            {
                Id = 1,
                Status = status
            };

            reservationRepository
                .Setup(r => r.GetReservationByReservationId(1))
                .Returns(reservation);

            // Act and Assert
            Assert.Throws<InvalidOperationException>(() =>reservationService.CancelReservation(1));

            reservationRepository.Verify(r => r.CancelReservation(1), Times.Never());

            reservationRepository.Verify(r => r.Save(), Times.Never());
        }


    }
}
