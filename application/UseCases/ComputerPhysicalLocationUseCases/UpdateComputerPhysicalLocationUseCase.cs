using application.Dtos.ComputerPhysicalLocation;
using application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace application.UseCases.ComputerPhysicalLocationUseCases
{
    public class UpdateComputerPhysicalLocationUseCase
    {
        private readonly IComputerPhysicalLocationRepository _computerPhysicalLocationRepository;

        public UpdateComputerPhysicalLocationUseCase(IComputerPhysicalLocationRepository computerPhysicalLocationRepository)
        {
            _computerPhysicalLocationRepository = computerPhysicalLocationRepository;
        }

        public async Task ExecuteAsync(string id_computer_physical_location, ComputerPhysicalLocationUpdateDto computerPhysicalLocation)
        {
            await _computerPhysicalLocationRepository.UpdateAsync(id_computer_physical_location, computerPhysicalLocation);
        }
    }
}
