using application.Common;
using application.Dtos.Campus;
using application.Interfaces;
using infrastructure.Http;
using System.Net.Http.Json;

namespace infrastructure.Repositories
{
    public class CampusHttpRepository : ICampusRepository
    {
        private const string Resource = "api/v1/campus";
        private readonly HttpClient _client;

        public CampusHttpRepository(HttpClient client)
        {
            _client = client;
        }

        public async Task AddAsync(CampusCreateDto campus)
        {
            using var response = await _client.PostAsJsonAsync(Resource, campus);            

            await response.EnsureSuccessAsync();
        }

        public async Task DeleteAsync(string id_campus)
        {
            using var response = await _client.DeleteAsync($"{Resource}/{id_campus}");

            await response.EnsureSuccessAsync();
        }

        public async Task<PagedResult<CampusReadDto>> GetAllAsync(int page, int pageSize)
        {
            using var response = await _client.GetAsync($"{Resource}?page={page}&pageSize={pageSize}");

            return await response.ReadPagedAsync<CampusReadDto>(pageSize);
        }

        public async Task<CampusReadDto> GetByIdAsync(string id_campus)
        {
            using var response = await _client.GetAsync($"{Resource}/{id_campus}");

            return await response.ReadDataAsync<CampusReadDto>();
        }

        public async Task UpdateAsync(string id_campus, CampusUpdateDto campusUpdateDto)
        {
            using var response = await _client.PatchAsJsonAsync<CampusUpdateDto>($"{Resource}/{id_campus}", campusUpdateDto);

            await response.EnsureSuccessAsync();
        }
    }
}
