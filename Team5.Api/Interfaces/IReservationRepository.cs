using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Team5.Api.Models;

namespace Team5.Api.Interfaces
{
    public interface IReservationRepository : IDisposable
    {
        IEnumerable<Reservation> GetReservations();
        Reservation GetReservationByReservationId(int reservationId);
        List<Reservation> GetReservationByUserId(string userId);

        void CreateReservation(Reservation reservation);
        void UpdateReservation(Reservation reservation);
        void DeleteReservation(int reservationId);
        void CancelReservation(int reservationId);
        void Save();
        }
}