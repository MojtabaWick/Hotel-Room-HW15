using HW_w15.Enums;

namespace HW_w15.Entities
{
    public class Reservation
    {
        public Reservation()
        {
            CreatedAt = DateTime.Now;
        }
        public int Id { get; set; }
        public int UserId { get; set; }
        public int RoomId { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public ReservationStatus Status { get; set; } = ReservationStatus.Pending;
        public DateTime CreatedAt { get; set; }

        public User User { get; set; } = null!;
        public HotelRoom Room { get; set; } = null!;
    }
}
