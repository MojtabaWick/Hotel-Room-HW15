using HW_w15.DTOs;
using HW_w15.Entities;
using HW_w15.Enums;

namespace HW_w15.Services
{
    public interface IReservationService
    {
        void CreateReservation(int userId, int roomId, DateTime checkIn, DateTime checkOut);
        List<ReservationDto> GetUserReservations(int userId);
        public List<ReservationDto> GetAll();
        public void ChangeStatus(int reservationId, ReservationStatus status);
    }
}
