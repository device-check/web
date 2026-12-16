using application.Dtos.Computer;
using application.Interfaces;

namespace application.UseCases.ComputerUseCases
{
    public class AddComputerUseCase
    {
        private readonly IComputerRepository _computerRepository;

        public AddComputerUseCase(IComputerRepository computerRepository)
        {
            _computerRepository = computerRepository;
        }

        public Task ExecuteAsync(ComputerCreateDto computer)
        {
            return _computerRepository.AddAsync(computer);
        }
    }
}
