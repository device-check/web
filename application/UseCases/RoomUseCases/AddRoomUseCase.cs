using application.Dtos.Room;
using application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace application.UseCases.RoomUseCases
{
    public class AddRoomUseCase
    {
        private readonly IRoomRepository _roomRepository;

        public AddRoomUseCase(IRoomRepository roomRepository)
        {
            _roomRepository = roomRepository;
        }

        public async Task ExecuteAsync(RoomCreateDto room)
        {
            await _roomRepository.AddAsync(room);
        }
    }
}
