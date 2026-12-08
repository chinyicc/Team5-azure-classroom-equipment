using Moq;
using Team5.Api.Enums;
using Team5.Api.Interfaces;
using Team5.Api.Models;
using Team5.Api.Services;

namespace Team5.Api.Tests.Services
{
    public class ReservationConflictTest
    {
        private readonly Mock<IReservationRepository> reservationRepository = new();
        private readonly Mock<IResourceRepository> resourceRepository = new();
        private readonly ReservationService reservationService;
        private readonly DateTime day = Integration.TestHelpers.Slot(1, 0, 1).Start.UtcDateTime;

        public ReservationConflictTest()
        {
            reservationService = new ReservationService(reservationRepository.Object, resourceRepository.Object);

            resourceRepository.Setup(r => r.GetResourceById(101))
                .Returns(new Resource { Id = 101, Type = ResourceType.Laptop, Status = ResourceStatus.Available });

            reservationRepository.Setup(r => r.GetReservations()).Returns(new List<Reservation>
            {
                new Reservation
                {
                    Id = 1, ResourceId = 101, UserId = "S001", Status = ReservationStatus.Confirmed,
                    StartTime = day.AddHours(10), EndTime = day.AddHours(12)
                }
            });
        }

        [Theory]
        [InlineData(9, 11, false)]   // starts before, ends inside
        [InlineData(11, 13, false)]  // starts inside, ends after
        [InlineData(10, 12, false)]  // exactly the same slot
        [InlineData(9, 13, false)]   // covers the whole booking
        [InlineData(10, 11, false)]  // completely inside
        [InlineData(12, 14, true)]   // starts exactly when the other ends (back-to-back)
        [InlineData(8, 10, true)]    // ends exactly when the other starts (back-to-back)
        [InlineData(14, 16, true)]   // later the same day
        public void IsResourceAvailable_OverlapCases(int startHour, int endHour, bool expectedAvailable)
        {
            bool result = reservationService.IsResourceAvailable(101, day.AddHours(startHour), day.AddHours(endHour));

            Assert.Equal(expectedAvailable, result);
        }

        [Fact]
        public void IsResourceAvailable_OtherResourceSameTime_ReturnsTrue()
        {
            resourceRepository.Setup(r => r.GetResourceById(102))
                .Returns(new Resource { Id = 102, Type = ResourceType.Laptop, Status = ResourceStatus.Available });

            bool result = reservationService.IsResourceAvailable(102, day.AddHours(10), day.AddHours(12));

            Assert.True(result);
        }

        [Fact]
        public void CreateReservation_OverlappingReservation_ThrowsAndDoesNotSave()
        {
            var reservation = new Reservation
            {
                ResourceId = 101,
                UserId = "S002",
                StartTime = day.AddHours(11),
                EndTime = day.AddHours(13)
            };

            var exception = Assert.Throws<InvalidOperationException>(() => reservationService.CreateReservation(reservation));

            Assert.Equal("The resource is not available during this period.", exception.Message);
            reservationRepository.Verify(r => r.CreateReservation(It.IsAny<Reservation>()), Times.Never());
            reservationRepository.Verify(r => r.Save(), Times.Never());
        }

        [Fact]
        public void CreateReservation_BackToBackReservation_CreatesAndSaves()
        {
            var reservation = new Reservation
            {
                ResourceId = 101,
                UserId = "S002",
                StartTime = day.AddHours(12),
                EndTime = day.AddHours(14)
            };

            reservationService.CreateReservation(reservation);

            Assert.Equal(ReservationStatus.Confirmed, reservation.Status);
            reservationRepository.Verify(r => r.CreateReservation(reservation), Times.Once());
            reservationRepository.Verify(r => r.Save(), Times.Once());
        }

        [Theory]
        [InlineData(ResourceStatus.Unavailable)]
        [InlineData(ResourceStatus.Maintenance)]
        public void CreateReservation_ResourceNotAvailable_ThrowsAndDoesNotSave(ResourceStatus status)
        {
            resourceRepository.Setup(r => r.GetResourceById(301))
                .Returns(new Resource { Id = 301, Type = ResourceType.Classroom, Capacity = 35, Status = status });

            var reservation = new Reservation
            {
                ResourceId = 301,
                UserId = "S002",
                StartTime = day.AddHours(14),
                EndTime = day.AddHours(16)
            };

            Assert.Throws<InvalidOperationException>(() => reservationService.CreateReservation(reservation));
            reservationRepository.Verify(r => r.Save(), Times.Never());
        }

        [Fact]
        public void UpdateReservation_MovedOntoAnotherBooking_ThrowsAndDoesNotSave()
        {
            var second = new Reservation
            {
                Id = 2,
                ResourceId = 101,
                UserId = "S002",
                Status = ReservationStatus.Confirmed,
                StartTime = day.AddHours(14),
                EndTime = day.AddHours(16)
            };
            reservationRepository.Setup(r => r.GetReservationByReservationId(2)).Returns(second);
            reservationRepository.Setup(r => r.GetReservations()).Returns(new List<Reservation>
            {
                new Reservation { Id = 1, ResourceId = 101, UserId = "S001", Status = ReservationStatus.Confirmed, StartTime = day.AddHours(10), EndTime = day.AddHours(12) },
                second
            });

            var change = new Reservation { ResourceId = 101, UserId = "S002", StartTime = day.AddHours(11), EndTime = day.AddHours(13) };

            Assert.Throws<InvalidOperationException>(() => reservationService.UpdateReservation(2, change));
            Assert.Equal(day.AddHours(14), second.StartTime);
            reservationRepository.Verify(r => r.Save(), Times.Never());
        }

        [Fact]
        public void UpdateReservation_OverlapsOnlyItself_UpdatesAndSaves()
        {
            var first = new Reservation
            {
                Id = 1,
                ResourceId = 101,
                UserId = "S001",
                Status = ReservationStatus.Confirmed,
                StartTime = day.AddHours(10),
                EndTime = day.AddHours(12)
            };
            reservationRepository.Setup(r => r.GetReservationByReservationId(1)).Returns(first);
            reservationRepository.Setup(r => r.GetReservations()).Returns(new List<Reservation> { first });

            var change = new Reservation { ResourceId = 101, UserId = "S001", StartTime = day.AddHours(10), EndTime = day.AddHours(13) };

            reservationService.UpdateReservation(1, change);

            Assert.Equal(day.AddHours(13), first.EndTime);
            reservationRepository.Verify(r => r.UpdateReservation(first), Times.Once());
            reservationRepository.Verify(r => r.Save(), Times.Once());
        }
    }
}