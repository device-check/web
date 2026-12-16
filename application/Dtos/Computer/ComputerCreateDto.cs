using System.ComponentModel.DataAnnotations;

namespace application.Dtos.Computer
{
    public class ComputerCreateDto
    {     

        [Required(ErrorMessage="Mac Address is required.")]
        [StringLength(maximumLength:17, MinimumLength=12, ErrorMessage="Minimum length is 12 and maximum length is 17.")]
        public required string ComputerMacAddress { get; set; }

        [Required(ErrorMessage="Ipv4 address is required.")]
        [StringLength(maximumLength:15, MinimumLength=11, ErrorMessage = "Minimum length is 11 and maximum length is 15.")]
        [RegularExpression(@"^(25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)\.(25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)\.(25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)\.(25[0-5]|2[0-4]\d|1\d\d|[1-9]?\d)$", ErrorMessage = "Invalid IPv4 address.")]
        public required string ComputerIpv4Address { get; set; }                

        [Required(ErrorMessage="Id computer physical location is required.")]
        public required Guid IdComputerPhysicalLocation { get; set; }        
    }
}