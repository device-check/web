using application.Interfaces;

namespace application.UseCases.ComputerUseCases
{
    public class DeleteComputerUseCase
    {
        private readonly IComputerRepository _computerRepository;

        public DeleteComputerUseCase(IComputerRepository computerRepository)
        {
            _computerRepository = computerRepository;
        }

        public Task ExecuteAsync(string computerId)
        {
            return _computerRepository.DeleteAsync(computerId);
        }
    }
}
