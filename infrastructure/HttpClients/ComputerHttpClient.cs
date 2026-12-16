using application.Interfaces;
using System.Net.Http.Json;

namespace infrastructure.HttpClients
{
    public class ComputerHttpClient : IComputerHttpClient
    {
        private HttpClient _client;

        public ComputerHttpClient(HttpClient client)
        {
            _client = client;
        }

        public async Task<HttpResponseMessage> AddAsync(string computerMacAddress, string computerIpv4Address, Guid id_computer_physical_location)
        {
            return await _client.PostAsJsonAsync(
                "api/v1/computer", 
                new { 
                    ComputerMacAddress=computerMacAddress,
                    ComputerIpv4Address=computerIpv4Address,
                    IdComputerPhysicalLocation=id_computer_physical_location
                });
        }

        public async Task<HttpResponseMessage> DeleteAsync(string id_computer)
        {
            return await _client.DeleteAsync($"api/v1/computer/{id_computer}");
        }

        public async Task<HttpResponseMessage> GetAllAsync(int page, int pageSize)
        {
            return await _client.GetAsync($"api/v1/computer?page={page}&pageSize={pageSize}");
        }

        public async Task<HttpResponseMessage> GetById(string id_computer)
        {
            return await _client.GetAsync($"api/v1/computer/{id_computer}");
        }

        public async Task<HttpResponseMessage> UpdateAsync(string id_computer, string? computerMacAddress, string? computerIpv4Address, Guid? id_computer_physical_location)
        {
            return await _client.PatchAsJsonAsync(
                $"api/v1/computer/{id_computer}",
                new { 
                    ComputerMacAddress=computerMacAddress,
                    ComputerIpv4Address=computerIpv4Address,
                    IdComputerPhysicalLocation=id_computer_physical_location});
        }
    }
}
