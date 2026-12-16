using application.Interfaces;

namespace application.UseCases.ComputerUseCases
{
    public class GetComputerUseCase
    {
        private IComputerHttpClient _computerHttpClient;

        public GetComputerUseCase(IComputerHttpClient computerHttpClient)
        {
            _computerHttpClient = computerHttpClient;
        }

        public async Task<HttpResponseMessage> ExecuteAsync(int page, int pageSize)
        {
            return await _computerHttpClient.GetAllAsync(page, pageSize);
        }

        public async Task<HttpResponseMessage> ExecuteAsync(string id_computer)
        {
            return await _computerHttpClient.GetById(id_computer);
        }
    }
}
