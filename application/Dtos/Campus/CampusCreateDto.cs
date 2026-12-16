using System.ComponentModel.DataAnnotations;

namespace application.Dtos.Campus
{
    public class CampusCreateDto
    {
        [Required(ErrorMessage="Campus name is required.")]
        public required string Name { get; set; }
    }
}