using application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace application.UseCases.CampusUseCases
{
    public class DeleteCampusUseCase
    {
        private readonly ICampusRepository _campusRepository;

        public DeleteCampusUseCase(ICampusRepository campusRepository)
        {
            _campusRepository = campusRepository;
        }

        public async Task ExecuteAsync(string id_campus)
        {
            await _campusRepository.DeleteAsync(id_campus);
        }
    }
}
