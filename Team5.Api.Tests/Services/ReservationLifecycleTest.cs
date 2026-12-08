using Moq;
using Team5.Api.Enums;
using Team5.Api.Interfaces;
using Team5.Api.Models;
using Team5.Api.Services;

namespace Team5.Api.Tests.Services
{
    public class ReservationLifecycleTest
    {
        private readonly Mock<IReservationRepository> reservationRepository = new();
        private readonly Mock<IResourceRepository> resourceRepository = new();
        private readonly ReservationService reservationService;

        public ReservationLifecycleTest()
        {
            reservationService = new ReservationService(reservationRepository.Object, resourceRepository.Object);
        }

        [Theory]
        [InlineData(ReservationStatus.Cancelled)]
        [InlineData(ReservationStatus.Completed)]
        public void UpdateReservation_NotConfirmed_ThrowsAndDoesNotSave(ReservationStatus status)
        {
            DateTime start = Integration.TestHelpers.Slot(2, 10, 2).Start.UtcDateTime;
            reservationRepository.Setup(r => r.GetReservationByReservationId(1))
                .Returns(new Reservation { Id = 1, ResourceId = 101, UserId = "S001", Status = status, StartTime = start, EndTime = start.AddHours(2) });

            var change = new Reservation { ResourceId = 101, UserId = "S001", StartTime = start.AddHours(4), EndTime = start.AddHours(6) };

            Assert.Throws<InvalidOperationException>(() => reservationService.UpdateReservation(1, change));
            reservationRepository.Verify(r => r.Save(), Times.Never());
        }

        [Fact]
        public void UpdateReservation_PastStartTime_ThrowsArgumentException()
        {
            var change = new Reservation
            {
                ResourceId = 101,
                UserId = "S001",
                StartTime = DateTime.UtcNow.AddDays(-1),
                EndTime = DateTime.UtcNow.AddDays(-1).AddHours(2)
            };

            Assert.Throws<ArgumentException>(() => reservationService.UpdateReservation(1, change));
            reservationRepository.Verify(r => r.Save(), Times.Never());
        }

        [Theory]
        [InlineData(ResourceType.Laptop)]
        [InlineData(ResourceType.Tablet)]
        [InlineData(ResourceType.Projector)]
        public void CompleteReservation_Equipment_SetsCompletedAndReturnedAt(ResourceType type)
        {
            var reservation = new Reservation
            {
                Id = 1,
                ResourceId = 101,
                UserId = "S001",
                Status = ReservationStatus.Confirmed,
                StartTime = DateTime.UtcNow.AddHours(-2),
                EndTime = DateTime.UtcNow.AddHours(-1)
            };
            reservationRepository.Setup(r => r.GetReservationByReservationId(1)).Returns(reservation);
            resourceRepository.Setup(r => r.GetResourceById(101)).Returns(new Resource { Id = 101, Type = type });

            reservationService.CompleteReservation(1);

            Assert.Equal(ReservationStatus.Completed, reservation.Status);
            Assert.NotNull(reservation.ReturnedAt);
            reservationRepository.Verify(r => r.Save(), Times.Once());
        }

        [Fact]
        public void CompleteReservation_Classroom_SetsCompletedWithoutReturnedAt()
        {
            var reservation = new Reservation
            {
                Id = 1,
                ResourceId = 301,
                UserId = "I001",
                Status = ReservationStatus.Confirmed,
                StartTime = DateTime.UtcNow.AddHours(-2),
                EndTime = DateTime.UtcNow.AddHours(-1)
            };
            reservationRepository.Setup(r => r.GetReservationByReservationId(1)).Returns(reservation);
            resourceRepository.Setup(r => r.GetResourceById(301)).Returns(new Resource { Id = 301, Type = ResourceType.Classroom, Capacity = 35 });

            reservationService.CompleteReservation(1);

            Assert.Equal(ReservationStatus.Completed, reservation.Status);
            Assert.Null(reservation.ReturnedAt);
        }

        [Fact]
        public void CompleteReservation_NotStartedYet_ThrowsAndDoesNotSave()
        {
            var reservation = new Reservation
            {
                Id = 1,
                ResourceId = 101,
                UserId = "S001",
                Status = ReservationStatus.Confirmed,
                StartTime = DateTime.UtcNow.AddDays(1),
                EndTime = DateTime.UtcNow.AddDays(1).AddHours(2)
            };
            reservationRepository.Setup(r => r.GetReservationByReservationId(1)).Returns(reservation);

            Assert.Throws<InvalidOperationException>(() => reservationService.CompleteReservation(1));
            Assert.Equal(ReservationStatus.Confirmed, reservation.Status);
            reservationRepository.Verify(r => r.Save(), Times.Never());
        }
    }
}