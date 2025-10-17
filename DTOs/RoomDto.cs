namespace HW_w15.DTOs
{
    public class RoomDto
    {
        public int Id { get; set; }
        public string RoomNumber { get; set; } = "";
        public int Capacity { get; set; }
        public int PricePerNight { get; set; }
        public string Description { get; set; } = "";
        public bool HasWifi { get; set; }
        public bool HasAirConditioner { get; set; }
    }
}
