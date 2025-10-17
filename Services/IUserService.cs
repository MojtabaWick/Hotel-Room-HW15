using HW_w15.DTOs;

namespace HW_w15.Services
{
    public interface IUserService
    {
        void Register(string username, string password);
        UserDto? Login(string username, string password);
    }
}
