using HW_w15.Enums;
using System.Data;

namespace HW_w15.Entities
{
    public class User
    {
        public User()
        {
            CreatedAt = DateTime.Now;
        }
        public int Id { get; set; }
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;
        public Role Role { get; set; }
        public DateTime CreatedAt { get; set; }

        public List<Reservation> Reservations { get; set; } = new();
    }
}
