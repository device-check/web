using application.Dtos.Campus;
using application.Interfaces;

namespace application.UseCases.CampusUseCases
{
    public class AddCampusUseCase
    {
        private readonly ICampusRepository _campusRepository;

        public AddCampusUseCase(ICampusRepository campusRepository)
        {
            _campusRepository = campusRepository;
        }

        public async Task ExecuteAsync(CampusCreateDto campus)
        {
            await _campusRepository.AddAsync(campus);
        }
    }
}
