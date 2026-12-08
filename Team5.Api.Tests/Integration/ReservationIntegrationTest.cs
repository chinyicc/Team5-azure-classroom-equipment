using System.Net;
using Team5.Api.DTOs;
using Team5.Api.Enums;
using static Team5.Api.Tests.Integration.TestHelpers;

namespace Team5.Api.Tests.Integration
{
    public class ReservationIntegrationTest
    {
        [Fact]
        public async Task CreateReservation_Valid_Returns201OwnedByCaller()
        {
            using var factory = new Team5ApiFactory();
            HttpClient student = await LoginAsync(factory, Student);
            var (start, end) = Slot(30, 14, 2);

            HttpResponseMessage response = await BookAsync(student, 304, start, end);

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            ReservationDto created = await ReadAsync<ReservationDto>(response);
            Assert.Equal("S001", created.UserId); // taken from the login, not from the request
            Assert.Equal(ReservationStatus.Confirmed, created.Status);
            Assert.Equal("Computer Lab B", created.ResourceName);
        }

        [Fact]
        public async Task CreateReservation_OverlapsAnotherUsersBooking_Returns409()
        {
            using var factory = new Team5ApiFactory();
            HttpClient emma = await LoginAsync(factory, Student);
            HttpClient liam = await LoginAsync(factory, OtherStudent);
            var (start, end) = Slot(30, 14, 2); // 14:00-16:00

            Assert.Equal(HttpStatusCode.Created, (await BookAsync(emma, 304, start, end)).StatusCode);

            // Liam tries 15:00-17:00 on the same room.
            HttpResponseMessage response = await BookAsync(liam, 304, start.AddHours(1), end.AddHours(1));

            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        }

        [Fact]
        public async Task CheckAvailability_BeforeAndAfterBooking()
        {
            using var factory = new Team5ApiFactory();
            HttpClient student = await LoginAsync(factory, Student);
            var (start, end) = Slot(30, 14, 2);
            string url = $"/api/resources/304/availability?start={Uri.EscapeDataString(start.ToString("o"))}&end={Uri.EscapeDataString(end.ToString("o"))}";

            Assert.True(await ReadAsync<bool>(await student.GetAsync(url)));

            await BookAsync(student, 304, start, end);

            Assert.False(await ReadAsync<bool>(await student.GetAsync(url)));
        }

        [Fact]
        public async Task CancelReservation_ByOwner_KeepsRecordAndFreesSlot()
        {
            using var factory = new Team5ApiFactory();
            HttpClient emma = await LoginAsync(factory, Student);
            HttpClient liam = await LoginAsync(factory, OtherStudent);
            var (start, end) = Slot(30, 14, 2);
            ReservationDto booking = await ReadAsync<ReservationDto>(await BookAsync(emma, 304, start, end));

            HttpResponseMessage cancel = await emma.PostAsync($"/api/reservations/{booking.Id}/cancel", null);

            Assert.Equal(HttpStatusCode.OK, cancel.StatusCode);
            ReservationDto cancelled = await ReadAsync<ReservationDto>(cancel);
            Assert.Equal(ReservationStatus.Cancelled, cancelled.Status);
            Assert.NotNull(cancelled.CancelledAt);

            List<ReservationDto> mine = await ReadAsync<List<ReservationDto>>(await emma.GetAsync("/api/reservations/mine"));
            Assert.Contains(mine, r => r.Id == booking.Id && r.Status == ReservationStatus.Cancelled);

            Assert.Equal(HttpStatusCode.Created, (await BookAsync(liam, 304, start, end)).StatusCode);
        }

        [Fact]
        public async Task CancelReservation_ByAnotherStudent_Returns403AndStaysConfirmed()
        {
            using var factory = new Team5ApiFactory();
            HttpClient emma = await LoginAsync(factory, Student);
            HttpClient liam = await LoginAsync(factory, OtherStudent);
            var (start, end) = Slot(30, 14, 2);
            ReservationDto booking = await ReadAsync<ReservationDto>(await BookAsync(emma, 304, start, end));

            HttpResponseMessage response = await liam.PostAsync($"/api/reservations/{booking.Id}/cancel", null);

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            ReservationDto check = await ReadAsync<ReservationDto>(await emma.GetAsync($"/api/reservations/{booking.Id}"));
            Assert.Equal(ReservationStatus.Confirmed, check.Status);
        }

        [Fact]
        public async Task CancelReservation_ByAdmin_Returns200()
        {
            using var factory = new Team5ApiFactory();
            HttpClient emma = await LoginAsync(factory, Student);
            HttpClient admin = await LoginAsync(factory, Admin);
            var (start, end) = Slot(30, 14, 2);
            ReservationDto booking = await ReadAsync<ReservationDto>(await BookAsync(emma, 304, start, end));

            HttpResponseMessage response = await admin.PostAsync($"/api/reservations/{booking.Id}/cancel", null);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task CancelReservation_Twice_Returns409()
        {
            using var factory = new Team5ApiFactory();
            HttpClient emma = await LoginAsync(factory, Student);
            var (start, end) = Slot(30, 14, 2);
            ReservationDto booking = await ReadAsync<ReservationDto>(await BookAsync(emma, 304, start, end));

            await emma.PostAsync($"/api/reservations/{booking.Id}/cancel", null);
            HttpResponseMessage second = await emma.PostAsync($"/api/reservations/{booking.Id}/cancel", null);

            Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
        }

        [Fact]
        public async Task CreateReservation_UnavailableResource_Returns409()
        {
            using var factory = new Team5ApiFactory();
            HttpClient student = await LoginAsync(factory, Student);
            var (start, end) = Slot(30, 14, 2);

            HttpResponseMessage response = await BookAsync(student, 303, start, end);

            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        }

        [Fact]
        public async Task CreateReservation_UnknownResource_Returns404()
        {
            using var factory = new Team5ApiFactory();
            HttpClient student = await LoginAsync(factory, Student);
            var (start, end) = Slot(30, 14, 2);

            HttpResponseMessage response = await BookAsync(student, 9999, start, end);

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task DeleteResource_WithReservationHistory_Returns409()
        {
            using var factory = new Team5ApiFactory();
            HttpClient admin = await LoginAsync(factory, Admin);

            HttpResponseMessage response = await admin.DeleteAsync("/api/resources/201");

            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        }
    }
}