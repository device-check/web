using application.Dtos.Building;
using application.Dtos.Campus;
using application.Dtos.Room;

namespace application.Dtos.ComputerPhysicalLocation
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