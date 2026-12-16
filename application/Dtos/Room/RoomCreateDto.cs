using System.ComponentModel.DataAnnotations;

namespace application.Dtos.Room
{
    public class RoomCreateDto
    {

        [Required(ErrorMessage="Room name is required.s")]
        public required string Name { get; set; }
    }
}
