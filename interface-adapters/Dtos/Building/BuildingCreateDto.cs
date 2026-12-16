using System.ComponentModel.DataAnnotations;

namespace Dtos.Building
{
    public class BuildingCreateDto
    {
        [Required(ErrorMessage="Building name is required.")]
        public required string Name { get; set; }
    }
}
