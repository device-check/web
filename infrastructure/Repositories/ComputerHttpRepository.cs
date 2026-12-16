using application.Common;
using application.Dtos.Computer;
using application.Interfaces;
using infrastructure.Http;
using System.Net.Http.Json;

namespace infrastructure.Repositories
{
    public class ComputerHttpRepository : IComputerRepository
    {
        private const string Resource = "api/v1/computer";

        private readonly HttpClient _client;

        public ComputerHttpRepository(HttpClient client)
        {
            _client = client;
        }

        public async Task<PagedResult<ComputerReadDto>> GetAllAsync(int page, int pageSize)
        {
            using var response = await _client.GetAsync($"{Resource}?page={page}&pageSize={pageSize}");

            return await response.ReadPagedAsync<ComputerReadDto>(pageSize);
        }

        public async Task<ComputerReadDto> GetByIdAsync(string computerId)
        {
            using var response = await _client.GetAsync($"{Resource}/{Uri.EscapeDataString(computerId)}");

            return await response.ReadDataAsync<ComputerReadDto>();
        }

        public async Task AddAsync(ComputerCreateDto computer)
        {
            using var response = await _client.PostAsJsonAsync(Resource, computer);

            await response.EnsureSuccessAsync();
        }

        public async Task UpdateAsync(string computerId, ComputerUpdateDto computer)
        {
            using var response = await _client.PatchAsJsonAsync(
                $"{Resource}/{Uri.EscapeDataString(computerId)}",
                computer);

            await response.EnsureSuccessAsync();
        }

        public async Task DeleteAsync(string computerId)
        {
            using var response = await _client.DeleteAsync($"{Resource}/{Uri.EscapeDataString(computerId)}");

            await response.EnsureSuccessAsync();
        }
    }
}
