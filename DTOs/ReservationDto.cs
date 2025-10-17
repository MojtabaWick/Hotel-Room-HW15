namespace HW_w15.DTOs
{
    public class ReservationDto
    {
        public int Id { get; set; }
        public string RoomNumber { get; set; } = "";
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public string Status { get; set; } = "";
    }
}
