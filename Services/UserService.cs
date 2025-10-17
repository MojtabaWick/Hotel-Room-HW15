using HW_w15.DTOs;
using HW_w15.Entities;
using HW_w15.Enums;
using HW_w15.Infrastructure.DataAccess.Repositories;


namespace HW_w15.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository = new UserRepository();

        public void Register(string username, string password)
        {
            if (_userRepository.GetByUsername(username) != null)
                throw new Exception("Username already exists.");

            var user = new User
            {
                Username = username,
                Password = password,
                Role = Role.NormalUser
            };
            _userRepository.Add(user);
        }

        public UserDto? Login(string username, string password)
        {
            var user = _userRepository.GetByUsername(username);
            if (user == null || user.Password != password)
                return null;

            return new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                Role = user.Role
            };
        }
    }
}
