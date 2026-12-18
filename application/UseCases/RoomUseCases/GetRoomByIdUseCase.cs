using application.Dtos.Room;
using application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace application.UseCases.RoomUseCases
{
    public class GetRoomByIdUseCase
    {
        private readonly IRoomRepository _roomUseCase;

        public GetRoomByIdUseCase(IRoomRepository roomUseCase)
        {
            _roomUseCase = roomUseCase;
        }

        public async Task<RoomReadDto> ExecuteAsync(string id_room)
        {
            return await _roomUseCase.GetByIdAsync(id_room);
        }
    }
}
