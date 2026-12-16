using application.Common;
using application.Dtos.ComputerPhysicalLocation;
using application.Interfaces;

namespace application.UseCases.ComputerPhysicalLocationUseCases
{
    public class GetComputerPhysicalLocationsUseCase
    {
        private readonly IComputerPhysicalLocationRepository _repository;

        public GetComputerPhysicalLocationsUseCase(IComputerPhysicalLocationRepository repository)
        {
            _repository = repository;
        }

        public Task<PagedResult<ComputerPhysicalLocationReadDto>> ExecuteAsync(int page, int pageSize)
        {
            return _repository.GetAllAsync(page, pageSize);
        }
    }
}
