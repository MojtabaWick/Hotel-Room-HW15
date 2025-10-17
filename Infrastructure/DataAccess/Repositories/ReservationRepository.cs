using HW_w15.Entities;
using HW_w15.Enums;
using HW_w15.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace HW_w15.Infrastructure.DataAccess.Repositories
{
    public class ReservationRepository : IReservationRepository
    {
        private readonly AppDbContext _context = new();

        public void Add(Reservation reservation)
        {
            _context.Reservations.Add(reservation);
            Save();
        }

        public List<Reservation> GetByUserId(int userId)
        {
            return _context.Reservations
                   .Include(r => r.Room)
                   .Where(r => r.UserId == userId)
                   .ToList();
        }
        public void ChangeStatus(int reservationId, ReservationStatus status)
        {
            var theRoom = _context.Reservations.FirstOrDefault(r => r.Id == reservationId);
            if (theRoom != null)
            {
                theRoom.Status = status;
                Save();
            }
            else
            {
                throw new Exception("reservation not found");
            }
         
        }
        public List<Reservation> GetAll()
        {
            return _context.Reservations.Include(r => r.Room).ToList();
        }
        public bool IsRoomAvailable(int roomId, DateTime checkIn, DateTime checkOut)
        {
            return !_context.Reservations.Any(r =>
                r.RoomId == roomId &&
                r.Status != Enums.ReservationStatus.Canceled &&
                r.CheckInDate < checkOut &&
                r.CheckOutDate > checkIn);
        }

        public void Save() { _context.SaveChanges(); }
    }
}
