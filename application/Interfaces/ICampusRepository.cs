using application.Common;
using application.Dtos.Campus;

namespace application.Interfaces
{
    public interface ICampusRepository
    {
        Task AddAsync(CampusCreateDto campus);
        Task DeleteAsync(string id_campus);
        Task<PagedResult<CampusReadDto>> GetAllAsync(int page, int pageSize);
        Task<CampusReadDto> GetByIdAsync(string id_campus);
        Task UpdateAsync(string id_campus, CampusUpdateDto campusUpdateDto);
    }
}