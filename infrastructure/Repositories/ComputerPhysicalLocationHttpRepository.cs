using application.Common;
using application.Dtos.ComputerPhysicalLocation;
using application.Interfaces;
using infrastructure.Http;
using System.Net.Http.Json;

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

        public async Task AddAsync(ComputerPhysicalLocationCreateDto computerPhysicalLocation)
        {
            using var response = await _client.PostAsJsonAsync<ComputerPhysicalLocationCreateDto>(Resource, computerPhysicalLocation);

        }

        public async Task<PagedResult<ComputerPhysicalLocationReadDto>> GetAllAsync(int page, int pageSize)
        {
            using var response = await _client.GetAsync($"{Resource}?page={page}&pageSize={pageSize}");

            return await response.ReadPagedAsync<ComputerPhysicalLocationReadDto>(pageSize);
        }

        public async Task<ComputerPhysicalLocationReadDto> GetByIdAsync(string id_computer_physical_location)
        {
            using var response = await _client.GetAsync($"{Resource}/{id_computer_physical_location}");

            return await response.ReadDataAsync<ComputerPhysicalLocationReadDto>();
        }

        public async Task UpdateAsync(string id_computer_physical_location, ComputerPhysicalLocationUpdateDto computerPhysicalLocation)
        {
            using var response = await _client
                .PatchAsJsonAsync<ComputerPhysicalLocationUpdateDto>($"{Resource}/{id_computer_physical_location}", computerPhysicalLocation);

        }
    }
}
