using application.Common;
using application.Dtos.ComputerPhysicalLocation;

namespace application.Interfaces
{
    public interface IComputerPhysicalLocationRepository
    {
        Task AddAsync(ComputerPhysicalLocationCreateDto computerPhysicalLocation);
        Task<PagedResult<ComputerPhysicalLocationReadDto>> GetAllAsync(int page, int pageSize);
        Task<ComputerPhysicalLocationReadDto> GetByIdAsync(string id_computer_physical_location);
        Task UpdateAsync(string id_computer_physical_location, ComputerPhysicalLocationUpdateDto computerPhysicalLocation);
    }
}
