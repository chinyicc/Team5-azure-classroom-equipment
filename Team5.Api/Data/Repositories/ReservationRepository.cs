using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Team5.Api.Enums;
using Team5.Api.Exceptions;
using Team5.Api.Interfaces;
using Team5.Api.Models;

namespace Team5.Api.Data.Repositories
{
    public class ReservationRepository : IReservationRepository, IDisposable
    {
        private ApplicationDbContext context;

        public ReservationRepository(ApplicationDbContext context)
        {
            this.context = context;
        }        

    public IEnumerable<Reservation> GetReservations()
    {
      return context.Reservations.ToList();
    }

    public Reservation GetReservationByReservationId(int reservationId)
    {
      return context.Find<Reservation>(reservationId) ?? throw new NotFoundException(
            $"Reservation with ID {reservationId} was not found."); //when an entity is not found
    }

    public List<Reservation> GetReservationByUserId(string userId)
    {
      return context.Reservations.Where(r => r.UserId == userId).ToList() ?? throw  new NotFoundException(
            $"User with ID {userId} was not found.");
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
      Reservation reservation = context.Reservations.Find(reservationId) ?? throw new  NotFoundException(
            $"Reservation with ID {reservationId} was not found.");
      context.Remove(reservation);
    }

    public void CancelReservation(int reservationId)
    {
      Reservation reservation = context.Reservations.Find(reservationId) ?? throw new NotFoundException(
            $"Reservation with ID {reservationId} was not found.");
       reservation.Status = ReservationStatus.Cancelled;
       reservation.CancelledAt = DateTime.UtcNow;
    }

    public void Save()
    {
      context.SaveChanges();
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