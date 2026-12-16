using application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace infrastructure.HttpClients
{
    public class ComputerPhysicalLocationHttpClient : IComputerPhysicalLocationHttpClient
    {
        private HttpClient _client;

        public ComputerPhysicalLocationHttpClient(HttpClient client)
        {
            _client = client;
        }

        public async Task<HttpResponseMessage> GetAllAsync(int page, int pageSize)
        {
            return await _client.GetAsync($"api/v1/computerphysicallocation?page={page}&pageSize={pageSize}");
        }
    }
}
