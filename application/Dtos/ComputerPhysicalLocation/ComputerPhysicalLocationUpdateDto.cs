using System.ComponentModel.DataAnnotations;

namespace application.Dtos.ComputerPhysicalLocation
{
    public class ComputerPhysicalLocationUpdateDto
    {
        public Guid? IdCampus { get; set; }
        public Guid? IdBuilding { get; set; }
        public int? FloorNumber { get; set; }
        public Guid? IdRoom { get; set; }
    }
}
