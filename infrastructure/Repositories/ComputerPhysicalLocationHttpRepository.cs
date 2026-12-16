using application.Common;
using application.Dtos.ComputerPhysicalLocation;
using application.Interfaces;
using infrastructure.Http;

namespace infrastructure.Repositories
{
    public class ComputerPhysicalLocationHttpRepository : IComputerPhysicalLocationRepository
    {
        private const string Resource = "api/v1/computerphysicallocation";

        private readonly HttpClient _client;

        public ComputerPhysicalLocationHttpRepository(HttpClient client)
        {
            _client = client;
        }

        public async Task<PagedResult<ComputerPhysicalLocationReadDto>> GetAllAsync(int page, int pageSize)
        {
            using var response = await _client.GetAsync($"{Resource}?page={page}&pageSize={pageSize}");

            return await response.ReadPagedAsync<ComputerPhysicalLocationReadDto>(pageSize);
        }
    }
}
