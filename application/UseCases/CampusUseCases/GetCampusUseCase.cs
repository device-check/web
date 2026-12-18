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
    public class GetCampusUseCase
    {
        private readonly ICampusRepository _campusRepository;

        public GetCampusUseCase(ICampusRepository campusRepository)
        {
            _campusRepository = campusRepository;
        }

        public async Task<PagedResult<CampusReadDto>> ExecuteAsync(int page, int pageSize)
        {
            return await _campusRepository.GetAllAsync(page, pageSize);
        }
    }
}
