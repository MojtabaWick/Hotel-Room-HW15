using HW_w15.Enums;

namespace HW_w15.DTOs
{
    public class UserDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public Role Role { get; set; }
    }
}
