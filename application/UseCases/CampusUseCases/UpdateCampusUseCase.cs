using application.Dtos.Campus;
using application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace application.UseCases.CampusUseCases
{
    public class UpdateCampusUseCase
    {
        private readonly ICampusRepository _campusRepository;

        public UpdateCampusUseCase(ICampusRepository campusRepository)
        {
            _campusRepository = campusRepository;
        }

        public async Task ExecuteAsync(string id_campus, CampusUpdateDto campusUpdateDto)
        {
            await _campusRepository.UpdateAsync(id_campus, campusUpdateDto);
        }
    }
}
