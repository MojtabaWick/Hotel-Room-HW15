using HW_w15.DTOs;
using HW_w15.Entities;
using HW_w15.Enums;
using HW_w15.Infrastructure.DataAccess.Repositories;


namespace HW_w15.Services
{
    public class ReservationService : IReservationService
    {
        private readonly IReservationRepository _repo = new ReservationRepository();

        public void CreateReservation(int userId, int roomId, DateTime checkIn, DateTime checkOut)
        {
            if (!_repo.IsRoomAvailable(roomId, checkIn, checkOut))
                throw new Exception(" Room is already booked for this date range.");

            var reservation = new Reservation
            {
                UserId = userId,
                RoomId = roomId,
                CheckInDate = checkIn,
                CheckOutDate = checkOut,
                Status = ReservationStatus.Pending
            };

            _repo.Add(reservation);
        }
        public void ChangeStatus(int reservationId , ReservationStatus status)
        {
            _repo.ChangeStatus(reservationId, status);
        }
        public List<ReservationDto> GetAll()
        {
            var reservations = _repo.GetAll();
            return reservations.Select(r => new ReservationDto
            {
                Id = r.Id,
                RoomNumber = r.Room.RoomNumber,
                CheckInDate = r.CheckInDate,
                CheckOutDate = r.CheckOutDate,
                Status = r.Status.ToString()
            }).ToList();
        }
        public List<ReservationDto> GetUserReservations(int userId)
        {
            var reservations = _repo.GetByUserId(userId);
            return reservations.Select(r => new ReservationDto
            {
                Id = r.Id,
                RoomNumber = r.Room.RoomNumber,
                CheckInDate = r.CheckInDate,
                CheckOutDate = r.CheckOutDate,
                Status = r.Status.ToString()
            }).ToList();
        }
    }
}
