using HW_w15.DTOs;

namespace HW_w15.Services
{
    public interface IRoomService
    {
        void AddRoom(RoomDto dto);
        List<RoomDto> GetAll();
    }
}
