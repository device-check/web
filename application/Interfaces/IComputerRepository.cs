using application.Common;
using application.Dtos.Computer;

namespace application.Interfaces
{
    /// <summary>
    /// Porta de acesso aos computadores. A implementação (HTTP, gRPC, banco...) fica na infraestrutura.
    /// </summary>
    public interface IComputerRepository
    {
        Task<PagedResult<ComputerReadDto>> GetAllAsync(int page, int pageSize);

        Task<ComputerReadDto> GetByIdAsync(string computerId);

        Task AddAsync(ComputerCreateDto computer);

        Task UpdateAsync(string computerId, ComputerUpdateDto computer);

        Task DeleteAsync(string computerId);
    }
}
