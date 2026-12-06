using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Team5.Api.DTOs;
using Team5.Api.Mapper;
using Team5.Api.Models;
using Team5.Api.Services;

namespace Team5.Api.Controllers
{
    [ApiController]
    [Route("api/reservations")]
    [Authorize]
    public class ReservationsController : ControllerBase
    {
        private readonly ReservationService reservationService;

        public ReservationsController(ReservationService reservationService)
        {
            this.reservationService = reservationService;
        }

        // Id of the logged-in user, read from the login cookie (never from the request body).
        private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        // Members may only touch their own reservations; admins may touch any.
        private bool CanAccess(Reservation reservation) =>
            reservation.UserId == CurrentUserId || User.IsInRole("Admin");

        // ---------- Admin: oversee all reservations ----------

        // GET api/reservations
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public ActionResult<IEnumerable<ReservationDto>> GetReservations()
        {
            return Ok(reservationService.GetReservations().Select(r => r.ToDto()));
        }

        // POST api/reservations/5/complete : equipment returned / class finished
        [HttpPost("{id:int}/complete")]
        [Authorize(Roles = "Admin")]
        public ActionResult<ReservationDto> CompleteReservation(int id)
        {
            reservationService.CompleteReservation(id);
            return Ok(reservationService.GetReservationByReservationId(id).ToDto());
        }

        // ---------- Members: manage their own bookings ----------

        // GET api/reservations/mine
        [HttpGet("mine")]
        public ActionResult<IEnumerable<ReservationDto>> GetMyReservations()
        {
            return Ok(reservationService.GetReservationByUserId(CurrentUserId).Select(r => r.ToDto()));
        }

        // GET api/reservations/5
        [HttpGet("{id:int}")]
        public ActionResult<ReservationDto> GetReservationById(int id)
        {
            Reservation reservation = reservationService.GetReservationByReservationId(id);
            if (!CanAccess(reservation))
            {
                return Forbid(); // 403: it exists, but it's someone else's
            }
            return Ok(reservation.ToDto());
        }

        // POST api/reservations
        [HttpPost]
        public ActionResult<ReservationDto> CreateReservation(CreateReservationDto dto)
        {
            Reservation reservation = dto.ToEntity(CurrentUserId);
            reservationService.CreateReservation(reservation); // validates + checks availability

            return CreatedAtAction(nameof(GetReservationById), new { id = reservation.Id }, reservation.ToDto());
        }

        // PUT api/reservations/5 : change resource or times
        [HttpPut("{id:int}")]
        public ActionResult<ReservationDto> UpdateReservation(int id, UpdateReservationDto dto)
        {
            Reservation existing = reservationService.GetReservationByReservationId(id);
            if (!CanAccess(existing))
            {
                return Forbid();
            }

            // Keep the original owner, even when an admin edits it.
            reservationService.UpdateReservation(id, dto.ToEntity(existing.UserId));
            return Ok(reservationService.GetReservationByReservationId(id).ToDto());
        }

        // POST api/reservations/5/cancel : status becomes Cancelled, the row is kept as history
        [HttpPost("{id:int}/cancel")]
        public ActionResult<ReservationDto> CancelReservation(int id)
        {
            Reservation existing = reservationService.GetReservationByReservationId(id);
            if (!CanAccess(existing))
            {
                return Forbid();
            }

            reservationService.CancelReservation(id);
            return Ok(reservationService.GetReservationByReservationId(id).ToDto());
        }
    }
}