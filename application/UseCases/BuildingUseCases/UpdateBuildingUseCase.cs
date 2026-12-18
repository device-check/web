using application.Dtos.Building;
using application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace application.UseCases.BuildingUseCases
{
    public class UpdateBuildingUseCase
    {
        private readonly IBuildingRepository _buildingRepository;

        public UpdateBuildingUseCase(IBuildingRepository buildingRepository)
        {
            _buildingRepository = buildingRepository;
        }

        public async Task ExecuteAsync(string id_building, BuildingUpdateDto building)
        {
            await _buildingRepository.UpdateAsync(id_building, building);
        }
    }
}
