using application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace application.UseCases.RoomUseCases
{
    public class DeleteRoomUseCase
    {
        private readonly IRoomRepository _roomRepository;

        public DeleteRoomUseCase(IRoomRepository roomRepository)
        {
            _roomRepository = roomRepository;
        }

        public async Task ExecuteAsync(string id_room)
        {
            await _roomRepository.DeleteAsync(id_room);
        }
    }
}
