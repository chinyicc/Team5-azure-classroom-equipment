using Team5.Api.Enums;
using Team5.Api.Interfaces;
using Team5.Api.Models;

namespace Team5.Api.Services
{
    public class ReservationService
    {
        private static readonly TimeZoneInfo CampusTimeZone =
            TimeZoneInfo.FindSystemTimeZoneById("America/Toronto");

        private readonly IReservationRepository reservationRepository;
        private readonly IResourceRepository resourceRepository;

        public ReservationService(IReservationRepository reservationRepository,IResourceRepository resourceRepository)
        {
            this.reservationRepository = reservationRepository;
            this.resourceRepository = resourceRepository;
        }

        public IEnumerable<Reservation> GetReservations()
        {
            return reservationRepository.GetReservations();
        }

        public Reservation GetReservationByReservationId(int reservationId)
        {
            return reservationRepository.GetReservationByReservationId(reservationId);
        }

        public List<Reservation> GetReservationByUserId(string userId)
        {
            return reservationRepository.GetReservationByUserId(userId);
        }

        public bool IsResourceAvailable(int resourceId,DateTime startTime,DateTime endTime,int? reservationIdToIgnore = null)
        {
            Resource resource = resourceRepository.GetResourceById(resourceId);

            if (resource.Status != ResourceStatus.Available)
            {
                return false;
            }

            bool hasConflict = reservationRepository.GetReservations()
                .Any(r => r.ResourceId == resourceId
                    && r.Status == ReservationStatus.Confirmed
                    && r.Id != reservationIdToIgnore
                    && r.StartTime < endTime
                    && r.EndTime > startTime);

            return !hasConflict;
        }

        private void ValidateReservation(Reservation reservation)
        {
            if (reservation == null)
            {
                throw new ArgumentNullException("Reservation cannot be null."); 
            }

            if (string.IsNullOrWhiteSpace(reservation.UserId))
            {
                throw new ArgumentException("User ID is required.");
            }

            if (reservation.ResourceId <= 0)
            {
                throw new ArgumentException("Invalid resource ID.");
            }

            if (reservation.StartTime < DateTime.UtcNow)
            {
                throw new ArgumentException(
                    "A reservation cannot start in the past.");
            }

            if (reservation.EndTime <= reservation.StartTime)
            {
                throw new ArgumentException("End time must be after start time.");
            }

            var start = TimeZoneInfo.ConvertTimeFromUtc(reservation.StartTime, CampusTimeZone);
            var end = TimeZoneInfo.ConvertTimeFromUtc(reservation.EndTime, CampusTimeZone);

            if (start.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday ||
                start.Date != end.Date ||
                start.TimeOfDay < TimeSpan.FromHours(8) ||
                end.TimeOfDay > TimeSpan.FromHours(18))
            {
                throw new ArgumentException(
                    "Reservations must be on a weekday from 8:00 a.m. to 6:00 p.m. Toronto time.");
            }
        }

        public void CreateReservation(Reservation reservation)
        {
            ValidateReservation(reservation);

            if (!IsResourceAvailable(reservation.ResourceId,reservation.StartTime,reservation.EndTime))
            {
                throw new InvalidOperationException("The resource is not available during this period.");
            }

            reservation.Status = ReservationStatus.Confirmed;
            reservation.CreatedAt = DateTime.UtcNow;
            reservation.CancelledAt = null;
            reservation.ReturnedAt = null;

            reservationRepository.CreateReservation(reservation);
            reservationRepository.Save();
        }

        public void CreateReservationsInTransaction(IReadOnlyList<Reservation> reservations)
        {
            reservationRepository.RunInTransaction(() =>
            {
                foreach (Reservation reservation in reservations)
                {
                    CreateReservation(reservation);
                }
            });
        }

        public void UpdateReservationInTransaction(int reservationId, Reservation reservation)
        {
            reservationRepository.RunInTransaction(() => UpdateReservation(reservationId, reservation));
        }

        public void CancelReservation(int reservationId)
        {
            Reservation reservation =
                reservationRepository.GetReservationByReservationId(reservationId);

            if (reservation.Status != ReservationStatus.Confirmed)
            {
                throw new InvalidOperationException("Only confirmed reservations can be cancelled.");
            }

            reservationRepository.CancelReservation(reservationId);
            reservationRepository.Save();
        }

        public void UpdateReservation(
    int reservationId, Reservation reservation)
        {
            ValidateReservation(reservation);

            Reservation existingReservation = reservationRepository.GetReservationByReservationId(reservationId);

            if (existingReservation.Status != ReservationStatus.Confirmed)
            {
                throw new InvalidOperationException("Only confirmed reservations can be updated.");
            }

            if (!IsResourceAvailable(reservation.ResourceId,reservation.StartTime,reservation.EndTime,reservationId))
            {
                throw new InvalidOperationException("The resource is not available during this period.");
            }

            existingReservation.ResourceId = reservation.ResourceId;
            existingReservation.StartTime = reservation.StartTime;
            existingReservation.EndTime = reservation.EndTime;

            reservationRepository.UpdateReservation(existingReservation);
            reservationRepository.Save();
        }

        public void CompleteReservation(int reservationId)
        {
            Reservation reservation = reservationRepository.GetReservationByReservationId(reservationId);

            if (reservation.Status != ReservationStatus.Confirmed)
            {
                throw new InvalidOperationException("Only confirmed reservations can be completed.");
            }

            if (reservation.StartTime > DateTime.UtcNow)
            {
                throw new InvalidOperationException("A reservation that has not started cannot be completed.");
            }

            Resource resource = resourceRepository.GetResourceById(reservation.ResourceId);

            reservation.Status = ReservationStatus.Completed;

            if (resource.Type != ResourceType.Classroom)
            {
                reservation.ReturnedAt = DateTime.UtcNow;
            }

            reservationRepository.UpdateReservation(reservation);
            reservationRepository.Save();
        }
    }
}
