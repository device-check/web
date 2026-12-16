using Dtos.Building;
using Dtos.Campus;
using Dtos.Room;

namespace Dtos.ComputerPhysicalLocation
{
    public class ComputerPhysicalLocationReadDto
    {
        public required Guid id_computer_physical_location { get; set; }
        public required CampusReadDto Campus { get; set; }
        public required BuildingReadDto Building { get; set; }
        public required int Floor { get; set; }
        public required RoomReadDto Room { get; set; }
    }
}