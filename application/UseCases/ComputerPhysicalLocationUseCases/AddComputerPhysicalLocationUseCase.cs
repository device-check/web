using application.Dtos.ComputerPhysicalLocation;
using application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace application.UseCases.ComputerPhysicalLocationUseCases
{
    public class AddComputerPhysicalLocationUseCase
    {
        private readonly IComputerPhysicalLocationRepository _computerPhysicalLocationRepository;

        public AddComputerPhysicalLocationUseCase(IComputerPhysicalLocationRepository computerPhysicalLocationRepository)
        {
            _computerPhysicalLocationRepository = computerPhysicalLocationRepository;
        }

        public async Task ExecuteAsync(ComputerPhysicalLocationCreateDto computerPhysicalLocation)
        {
            await _computerPhysicalLocationRepository.AddAsync(computerPhysicalLocation);
        }
    }
}
