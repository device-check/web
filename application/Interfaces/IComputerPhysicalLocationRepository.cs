using application.Common;
using application.Dtos.ComputerPhysicalLocation;

namespace application.Interfaces
{
    public interface IComputerPhysicalLocationRepository
    {
        Task<PagedResult<ComputerPhysicalLocationReadDto>> GetAllAsync(int page, int pageSize);
    }
}
