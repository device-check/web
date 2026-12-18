using application.Common;
using application.Dtos.Room;
using application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace application.UseCases.RoomUseCases
{
    public class GetRoomUseCase
    {
        private readonly IRoomRepository _roomRepository;

        public GetRoomUseCase(IRoomRepository roomRepository)
        {
            _roomRepository = roomRepository;
        }

        public async Task<PagedResult<RoomReadDto>> ExecuteAsync(int page, int pageSize)
        {
            return await _roomRepository.GetAllAsync(page, pageSize);
        }
    }
}
