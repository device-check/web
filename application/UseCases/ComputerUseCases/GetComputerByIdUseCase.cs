using application.Dtos.Computer;
using application.Interfaces;

namespace application.UseCases.ComputerUseCases
{
    public class GetComputerByIdUseCase
    {
        private readonly IComputerRepository _computerRepository;

        public GetComputerByIdUseCase(IComputerRepository computerRepository)
        {
            _computerRepository = computerRepository;
        }

        public Task<ComputerReadDto> ExecuteAsync(string computerId)
        {
            return _computerRepository.GetByIdAsync(computerId);
        }
    }
}
