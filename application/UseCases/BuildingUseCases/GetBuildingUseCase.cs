using application.Common;
using application.Dtos.Building;
using application.Interfaces;

namespace application.UseCases.BuildingUseCases
{
    public class GetBuildingUseCase
    {
        private readonly IBuildingRepository _buildingRepository;

        public GetBuildingUseCase(IBuildingRepository buildingRepository)
        {
            _buildingRepository = buildingRepository;
        }

        public async Task<PagedResult<BuildingReadDto>> ExecuteAsync(int page, int pageSize)
        {
            return await _buildingRepository.GetAllAsync(page, pageSize);
        }
    }
}
