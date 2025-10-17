namespace HW_w15.Entities
{
    public class HotelRoom
    {
        public HotelRoom()
        {
            CreatedAt = DateTime.Now;
        }
        public int Id { get; set; }
        public string RoomNumber { get; set; } = null!;
        public int Capacity { get; set; }
        public int PricePerNight { get; set; }
        public DateTime CreatedAt { get; set; }

        public RoomDetail RoomDetail { get; set; } = null!;
        public List<Reservation> Reservations { get; set; } = [];
    }
}
