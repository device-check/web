using application.Dtos.ComputerPhysicalLocation;

namespace application.Dtos.Computer
{
    public class ComputerReadDto
    {
        public string id_computer { get; set; }
        public string ComputerMacAddress { get; set; }
        public string ComputerIpv4Address { get; set; }
        public string ComputerPowerStatus { get; set; }
        public string ComputerType { get; set; }
        public ComputerPhysicalLocationReadDto? ComputerPhysicalLocation { get; set; }
    }
}
