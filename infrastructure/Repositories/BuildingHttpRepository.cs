using application.Common;
using application.Dtos.Building;
using application.Interfaces;
using infrastructure.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace infrastructure.Repositories
{
    public class BuildingHttpRepository : IBuildingRepository
    {
        private const string Resource = "api/v1/building";
        private readonly HttpClient _client;

        public BuildingHttpRepository(HttpClient client)
        {
            _client = client;
        }

        public async Task AddAsync(BuildingCreateDto building)
        {
            using var response = await _client.PostAsJsonAsync<BuildingCreateDto>(Resource, building);

            await response.EnsureSuccessAsync();
        }

        public async Task DeleteAsync(string id_building)
        {
            using var response = await _client.DeleteAsync($"{Resource}/{id_building}");

            await response.EnsureSuccessAsync();
        }

        public async Task<PagedResult<BuildingReadDto>> GetAllAsync(int page, int pageSize)
        {
            using var response = await _client.GetAsync($"{Resource}?page={page}&pageSize={pageSize}");

            return await response.ReadPagedAsync<BuildingReadDto>(pageSize);
        }

        public async Task<BuildingReadDto> GetByIdAsync(string id_building)
        {
            using var response = await _client.GetAsync($"{Resource}/{id_building}");

            return await response.ReadDataAsync<BuildingReadDto>();
        }

        public async Task UpdateAsync(string id_building, BuildingUpdateDto building)
        {
            using var response = await _client.PatchAsJsonAsync<BuildingUpdateDto>($"{Resource}/{id_building}", building);

            await response.EnsureSuccessAsync();
        }
    }
}
