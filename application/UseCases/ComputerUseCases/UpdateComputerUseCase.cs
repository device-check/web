using application.Interfaces;

namespace application.UseCases.ComputerUseCases
{
    public class UpdateComputerUseCase
    {
        private readonly IComputerHttpClient _client;

        public UpdateComputerUseCase(IComputerHttpClient client)
        {
            _client = client;
        }

        public async Task<HttpResponseMessage> ExecuteAsync(string id_computer, string? computerMacAddress, string? computerIpv4Address, Guid? id_computer_physical_location)
        {          
            return await _client.UpdateAsync(id_computer, computerMacAddress, computerIpv4Address, id_computer_physical_location);
        }
    }
}
