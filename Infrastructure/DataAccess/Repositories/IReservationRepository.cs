using HW_w15.Entities;
using HW_w15.Enums;

namespace HW_w15.Infrastructure.DataAccess.Repositories
{
    public interface IReservationRepository
    {
        void Add(Reservation reservation);
        List<Reservation> GetByUserId(int userId);
        bool IsRoomAvailable(int roomId, DateTime checkIn, DateTime checkOut);
        public List<Reservation> GetAll();
        public void ChangeStatus(int reservationId, ReservationStatus status);
        void Save();
    }
}
