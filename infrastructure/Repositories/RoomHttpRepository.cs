using application.Common;
using application.Dtos.Room;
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
    public class RoomHttpRepository : IRoomRepository
    {
        private const string Resource = "api/v1/room";
        private readonly HttpClient _client;

        public RoomHttpRepository(HttpClient httpClient)
        {
            _client = httpClient;
        }

        public async Task AddAsync(RoomCreateDto room)
        {
            using var response = await _client.PostAsJsonAsync<RoomCreateDto>($"{Resource}", room);

            await response.EnsureSuccessAsync();
        }

        public async Task DeleteAsync(string id_room)
        {
            using var response = await _client.DeleteAsync($"{Resource}/{id_room}");

            await response.EnsureSuccessAsync();
        }

        public async Task<PagedResult<RoomReadDto>> GetAllAsync(int page, int pageSize)
        {
            using var response = await _client.GetAsync($"{Resource}?page={page}&pageSize={pageSize}");

            return await response.ReadPagedAsync<RoomReadDto>(pageSize);
        }

        public async Task<RoomReadDto> GetByIdAsync(string id_room)
        {
            using var response = await _client.GetAsync($"{Resource}/{id_room}");

            return await response.ReadDataAsync<RoomReadDto>();
        }

        public async Task UpdateAsync(string id_room, RoomUpdateDto room)
        {
            using var response = await _client.PatchAsJsonAsync<RoomUpdateDto>($"{Resource}/{id_room}", room);

            await response.EnsureSuccessAsync();
        }
    }
}
