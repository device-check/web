using application.Interfaces;

namespace application.UseCases.ComputerUseCases
{
    public class AddComputerUseCase
    {
        private readonly IComputerHttpClient _computerHttpClient;

        public AddComputerUseCase(IComputerHttpClient computerHttpClient)
        {
            _computerHttpClient = computerHttpClient;
        }

        public async Task ExecuteAsync(string computerMacAddress, string computerIpv4Address, Guid id_computer_physical_location)
        {
            await _computerHttpClient.AddAsync(computerMacAddress, computerIpv4Address, id_computer_physical_location);
        }
    }
}
