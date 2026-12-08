using Microsoft.EntityFrameworkCore;
using Team5.Api.Enums;
using Team5.Api.Exceptions;
using Team5.Api.Interfaces;
using Team5.Api.Models;
using System.Data;

namespace Team5.Api.Data.Repositories
{
    public class ReservationRepository : IReservationRepository, IDisposable
    {
        private readonly ApplicationDbContext context;

        public ReservationRepository(ApplicationDbContext context)
        {
            this.context = context;
        }

        public IEnumerable<Reservation> GetReservations()
        {
            return context.Reservations
                .Include(r => r.Resource)
                .ToList();
        }

        public Reservation GetReservationByReservationId(int reservationId)
        {
            return context.Reservations
                .Include(r => r.Resource)
                .FirstOrDefault(r => r.Id == reservationId)
                ?? throw new NotFoundException($"Reservation {reservationId} not found.");
        }

        public List<Reservation> GetReservationByUserId(string userId)
        {
            return context.Reservations
                .Include(r => r.Resource)
                .Where(r => r.UserId == userId)
                .ToList();
        }

        public void CreateReservation(Reservation reservation)
        {
            context.Add(reservation);
        }

        public void UpdateReservation(Reservation reservation)
        {
            context.Entry(reservation).State = EntityState.Modified;
        }

        public void DeleteReservation(int reservationId)
        {
            Reservation reservation = context.Reservations.Find(reservationId)
                ?? throw new NotFoundException($"Reservation {reservationId} not found.");
            context.Remove(reservation);
        }

        public void CancelReservation(int reservationId)
        {
            Reservation reservation = context.Reservations.Find(reservationId)
                ?? throw new NotFoundException($"Reservation {reservationId} not found.");
            reservation.Status = ReservationStatus.Cancelled;
            reservation.CancelledAt = DateTime.UtcNow;
        }

        public void Save()
        {
            context.SaveChanges();
        }

        public void RunInTransaction(Action work)
        {
            if (!context.Database.IsRelational())
            {
                work();
                return;
            }

            using var transaction = context.Database.BeginTransaction(IsolationLevel.Serializable);
            work();
            transaction.Commit();
        }

        private bool disposed = false;

        protected virtual void Dispose(bool disposing)
        {
            if (!this.disposed)
            {
                if (disposing)
                {
                    context.Dispose();
                }
            }
            this.disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}