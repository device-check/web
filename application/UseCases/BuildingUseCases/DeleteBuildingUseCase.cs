using application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace application.UseCases.BuildingUseCases
{
    public class DeleteBuildingUseCase
    {
        private readonly IBuildingRepository _buildingRepository;

        public DeleteBuildingUseCase(IBuildingRepository buildingRepository)
        {
            _buildingRepository = buildingRepository;
        }

        public async Task ExecuteAsync(string id_building)
        {
            await _buildingRepository.DeleteAsync(id_building);
        }
    }
}
