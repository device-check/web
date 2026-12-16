using application.Common;
using application.Dtos.Computer;
using application.Interfaces;

namespace application.UseCases.ComputerUseCases
{
    public class GetComputersUseCase
    {
        private readonly IComputerRepository _computerRepository;

        public GetComputersUseCase(IComputerRepository computerRepository)
        {
            _computerRepository = computerRepository;
        }

        public Task<PagedResult<ComputerReadDto>> ExecuteAsync(int page, int pageSize)
        {
            return _computerRepository.GetAllAsync(page, pageSize);
        }
    }
}
