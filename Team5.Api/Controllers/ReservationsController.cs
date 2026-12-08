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

        private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        // Members may only touch their own reservations; admins touch any.
        private bool CanAccess(Reservation reservation) =>
            reservation.UserId == CurrentUserId || User.IsInRole("Admin");

        // ---------- Admin ----------

        // GET api/reservations
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public ActionResult<IEnumerable<ReservationDto>> GetReservations()
        {
            return Ok(reservationService.GetReservations().Select(r => r.ToDto()));
        }

        // POST api/reservations/5/complete
        [HttpPost("{id:int}/complete")]
        [Authorize(Roles = "Admin")]
        public ActionResult<ReservationDto> CompleteReservation(int id)
        {
            reservationService.CompleteReservation(id);
            return Ok(reservationService.GetReservationByReservationId(id).ToDto());
        }

        // ---------- Users ----------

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
                return Forbid();
            }
            return Ok(reservation.ToDto());
        }

        // POST api/reservations
        [HttpPost]
        public ActionResult<ReservationDto> CreateReservation(CreateReservationDto dto)
        {
            Reservation reservation = dto.ToEntity(CurrentUserId);
            reservationService.CreateReservationsInTransaction([reservation]);

            return CreatedAtAction(nameof(GetReservationById), new { id = reservation.Id }, reservation.ToDto());
        }

        // POST api/reservations/batch : book several resources for the same time slot (all or nothing)
        [HttpPost("batch")]
        public ActionResult<IEnumerable<ReservationDto>> CreateBatch(CreateReservationBatchDto dto)
        {
            if (dto.ResourceIds.Any(id => id <= 0))
            {
                return BadRequest("Select valid resources.");
            }

            List<Reservation> reservations = dto.ResourceIds
                .Distinct()
                .OrderBy(id => id)
                .Select(resourceId => new Reservation
                {
                    ResourceId = resourceId,
                    UserId = CurrentUserId,
                    StartTime = dto.StartTime!.Value.UtcDateTime,
                    EndTime = dto.EndTime!.Value.UtcDateTime
                })
                .ToList();

            reservationService.CreateReservationsInTransaction(reservations);

            return StatusCode(StatusCodes.Status201Created, reservations.Select(r => r.ToDto()).ToList());
        }

        // PUT api/reservations/5
        [HttpPut("{id:int}")]
        public ActionResult<ReservationDto> UpdateReservation(int id, UpdateReservationDto dto)
        {
            Reservation existing = reservationService.GetReservationByReservationId(id);
            if (!CanAccess(existing))
            {
                return Forbid();
            }

            reservationService.UpdateReservationInTransaction(id, dto.ToEntity(existing.UserId));
            return Ok(reservationService.GetReservationByReservationId(id).ToDto());
        }

        // POST api/reservations/5/cancel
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