using application.Common;
using application.Dtos.Building;

namespace application.Interfaces
{
    public interface IBuildingRepository
    {
        Task AddAsync(BuildingCreateDto building);
        Task DeleteAsync(string id_building);
        Task<PagedResult<BuildingReadDto>> GetAllAsync(int page, int pageSize);
        Task<BuildingReadDto> GetByIdAsync(string id_building);
        Task UpdateAsync(string id_building, BuildingUpdateDto building);
    }
}