using application.Dtos.Room;
using application.Interfaces;

namespace application.UseCases.RoomUseCases
{
    public class UpdateRoomUseCase
    {
        private readonly IRoomRepository _roomRepository;

        public UpdateRoomUseCase(IRoomRepository roomRepository)
        {
            _roomRepository = roomRepository;
        }

        public async Task ExecuteAsync(string id_room, RoomUpdateDto room)
        {
            await _roomRepository.UpdateAsync(id_room, room);
        }
    }
}
