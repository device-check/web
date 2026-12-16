using application.Dtos.Computer;
using application.Interfaces;

namespace application.UseCases.ComputerUseCases
{
    public class UpdateComputerUseCase
    {
        private readonly IComputerRepository _computerRepository;

        public UpdateComputerUseCase(IComputerRepository computerRepository)
        {
            _computerRepository = computerRepository;
        }

        public Task ExecuteAsync(string computerId, ComputerUpdateDto computer)
        {
            return _computerRepository.UpdateAsync(computerId, computer);
        }
    }
}
