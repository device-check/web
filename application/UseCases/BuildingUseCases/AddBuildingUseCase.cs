using application.Dtos.Building;
using application.Interfaces;

namespace application.UseCases.BuildingUseCases
{
    public class AddBuildingUseCase
    {
        private readonly IBuildingRepository _buildingRepository;

        public AddBuildingUseCase(IBuildingRepository buildingRepository)
        {
            _buildingRepository = buildingRepository;
        }

        public async Task ExecuteAsync(BuildingCreateDto building)
        {
            await _buildingRepository.AddAsync(building);
        }
    }
}
