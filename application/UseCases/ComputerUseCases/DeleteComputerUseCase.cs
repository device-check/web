using application.Interfaces;

namespace application.UseCases.ComputerUseCases
{
    public class DeleteComputerUseCase
    {
        private readonly IComputerHttpClient _client;

        public DeleteComputerUseCase(IComputerHttpClient client)
        {
            _client = client;
        }

        public async Task<HttpResponseMessage> ExecuteAsync(string id_computer)
        {
            return await _client.DeleteAsync(id_computer);
        }
    }
}
