using application.Interfaces;

namespace application.UseCases.ComputerPhysicalLocationUseCases
{
    public class GetComputerPhysicalLocationUseCase
    {
        private readonly IComputerPhysicalLocationHttpClient _computerPhysicalLocationHttpClient;

        public GetComputerPhysicalLocationUseCase(IComputerPhysicalLocationHttpClient computerPhysicalLocationHttpClient)
        {
            _computerPhysicalLocationHttpClient = computerPhysicalLocationHttpClient;
        }

        public async Task<HttpResponseMessage> ExecuteAsync(int page, int pageSize)
        {
            return await _computerPhysicalLocationHttpClient.GetAllAsync(page, pageSize);
        }
    }
}
