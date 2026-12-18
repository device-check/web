using application.Common;
using application.Dtos.Room;

namespace application.Interfaces
{
    public interface IRoomRepository
    {
        Task AddAsync(RoomCreateDto room);
        Task DeleteAsync(string id_room);
        Task<PagedResult<RoomReadDto>> GetAllAsync(int page, int pageSize);
        Task<RoomReadDto> GetByIdAsync(string id_room);
        Task UpdateAsync(string id_room, RoomUpdateDto room);
    }
}