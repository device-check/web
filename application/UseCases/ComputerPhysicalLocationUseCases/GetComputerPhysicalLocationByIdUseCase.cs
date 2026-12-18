using application.Common;
using application.Dtos.ComputerPhysicalLocation;
using application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace application.UseCases.ComputerPhysicalLocationUseCases
{
    public class GetComputerPhysicalLocationByIdUseCase
    {
        private readonly IComputerPhysicalLocationRepository _computerPhysicalLocationRepository;

        public GetComputerPhysicalLocationByIdUseCase(IComputerPhysicalLocationRepository computerPhysicalLocationRepository)
        {
            _computerPhysicalLocationRepository = computerPhysicalLocationRepository;
        }

        public async Task<ComputerPhysicalLocationReadDto> ExecuteAsync(string id_computer_physical_location)
        {
            return await _computerPhysicalLocationRepository.GetByIdAsync(id_computer_physical_location);
        }
    }
}
