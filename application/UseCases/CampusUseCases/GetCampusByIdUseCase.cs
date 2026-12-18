using application.Common;
using application.Dtos.Campus;
using application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace application.UseCases.CampusUseCases
{
    public class GetCampusByIdUseCase
    {
        private readonly ICampusRepository _campusRepository;

        public GetCampusByIdUseCase(ICampusRepository campusRepository)
        {
            _campusRepository = campusRepository;
        }

        public async Task<CampusReadDto> ExecuteAsync(string id_campus)
        {
            return await _campusRepository.GetByIdAsync(id_campus);
        }
    }
}
