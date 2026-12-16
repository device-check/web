using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace application.Interfaces
{
    public interface IComputerHttpClient
    {
        Task<HttpResponseMessage> AddAsync(string computerMacAddress, string computerIpv4Address, Guid id_computer_physical_location);
        Task<HttpResponseMessage> DeleteAsync(string id_computer);
        Task<HttpResponseMessage> GetAllAsync(int page, int pageSize);
        Task<HttpResponseMessage> GetById(string id_computer);
        Task<HttpResponseMessage> UpdateAsync(string id_computer, string? computerMacAddress, string? computerIpv4Address, Guid? id_computer_physical_location);
    }
}
