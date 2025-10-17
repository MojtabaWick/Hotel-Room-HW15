using HW_w15.Entities;

namespace HW_w15.Infrastructure.DataAccess.Repositories
{
    public interface IRoomRepository
    {
        List<HotelRoom> GetAll();
        HotelRoom? GetById(int id);
        void Add(HotelRoom room);
        void Save();
    }
}
