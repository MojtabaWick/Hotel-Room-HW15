using HW_w15.DTOs;
using HW_w15.Entities;
using HW_w15.Infrastructure.DataAccess.Repositories;


namespace HW_w15.Services
{
    public class RoomService : IRoomService
    {
        private readonly IRoomRepository _repo = new RoomRepository();

        public void AddRoom(RoomDto dto)
        {
            var room = new HotelRoom
            {
                RoomNumber = dto.RoomNumber,
                Capacity = dto.Capacity,
                PricePerNight = dto.PricePerNight,
                RoomDetail = new RoomDetail
                {
                    Description = dto.Description,
                    HasWifi = dto.HasWifi,
                    HasAirConditioner = dto.HasAirConditioner
                }
            };

            _repo.Add(room);
        }

        public List<RoomDto> GetAll()
            => _repo.GetAll()
                .Select(r => new RoomDto
                {
                    Id = r.Id,
                    RoomNumber = r.RoomNumber,
                    Capacity = r.Capacity,
                    PricePerNight = r.PricePerNight,
                    Description = r.RoomDetail?.Description ?? "",
                    HasWifi = r.RoomDetail?.HasWifi ?? false,
                    HasAirConditioner = r.RoomDetail?.HasAirConditioner ?? false
                }).ToList();
    }
}
