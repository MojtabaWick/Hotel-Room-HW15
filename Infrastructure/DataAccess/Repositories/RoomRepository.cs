using HW_w15.Entities;
using HW_w15.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace HW_w15.Infrastructure.DataAccess.Repositories
{
    public class RoomRepository : IRoomRepository
    {
        private readonly AppDbContext _context = new();

        public List<HotelRoom> GetAll()
        {
            return _context.Rooms.Include(r => r.RoomDetail).ToList();
        }

        public HotelRoom? GetById(int id)
        {
            return _context.Rooms.Include(r => r.RoomDetail).FirstOrDefault(r => r.Id == id);
        }

        public void Add(HotelRoom room)
        {
            _context.Rooms.Add(room);
            Save();
        }

        public void Save() { _context.SaveChanges(); }
    }
}
