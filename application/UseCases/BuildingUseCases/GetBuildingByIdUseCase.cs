using application.Common;
using application.Dtos.Building;
using application.Interfaces;

namespace application.UseCases.BuildingUseCases
{
    public class GetBuildingByIdUseCase
    {
        private readonly IBuildingRepository _buildingRepository;

        public GetBuildingByIdUseCase(IBuildingRepository buildingRepository)
        {
            _buildingRepository = buildingRepository;
        }

        public async Task<BuildingReadDto> ExecuteAsync(string id_building)
        {
            return await _buildingRepository.GetByIdAsync(id_building);
        }
    }
}
