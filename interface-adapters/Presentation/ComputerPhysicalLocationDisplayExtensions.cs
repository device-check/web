using application.Dtos.ComputerPhysicalLocation;

namespace interface_adapters.Presentation
{
    /// <summary>
    /// Formatação de dados para exibição. É responsabilidade da apresentação, não da aplicação.
    /// </summary>
    public static class ComputerPhysicalLocationDisplayExtensions
    {
        public static string ToDisplayText(this ComputerPhysicalLocationReadDto location)
        {
            return $"{location.Campus.Name} | " +
                   $"{location.Building.Name} | " +
                   $"Andar {location.Floor} | " +
                   $"{location.Room.Name}";
        }
    }
}
