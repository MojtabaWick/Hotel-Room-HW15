using HW_w15.Entities;

namespace HW_w15.Infrastructure.DataAccess.Repositories
{
    public interface IUserRepository
    {
        User? GetByUsername(string username);
        void Add(User user);
        User? GetById(int id);
        List<User> GetAll();
        void Save();
    }
}
