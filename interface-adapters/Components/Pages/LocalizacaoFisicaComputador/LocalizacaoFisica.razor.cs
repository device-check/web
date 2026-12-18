using application.Common;
using application.Dtos.Computer;
using application.Dtos.ComputerPhysicalLocation;
using application.UseCases.ComputerPhysicalLocationUseCases;
using application.UseCases.ComputerUseCases;
using Microsoft.AspNetCore.Components;

namespace interface_adapters.Components.Pages.LocalizacaoFisicaComputador
{
    public partial class LocalizacaoFisica
    {
        private const int PageSize = 10;

        [Inject]
        private NavigationManager Navigation { get; set; } = default!;

        [Inject]
        private GetComputersUseCase GetComputers { get; set; } = default!;

        [Inject]
        private GetComputerPhysicalLocationsUseCase _getComputerPhysicalLocationsUseCase { get; set; } = default!;

        private bool IsLoading { get; set; } = true;

        private string? ErrorMessage { get; set; }

        private PagedResult<ComputerPhysicalLocationReadDto>? PagedComputerPhysicalLocations { get; set; }

        private IReadOnlyCollection<ComputerPhysicalLocationReadDto> ComputerPhysicalLocations { get; set; }
            = Array.Empty<ComputerPhysicalLocationReadDto>();

        private int CurrentPage =>
            PagedComputerPhysicalLocations?.Pagination.CurrentPage ?? 1;

        private int TotalPages =>
            PagedComputerPhysicalLocations?.Pagination.TotalPages ?? 0;

        private int TotalItems =>
            PagedComputerPhysicalLocations?.Pagination.TotalItems ?? 0;

        private string SearchTerm { get; set; } = string.Empty;

        protected override async Task OnInitializedAsync()
        {
            await LoadComputersAsync(1);
        }

        private async Task LoadComputersAsync(int page)
        {
            IsLoading = true;
            ErrorMessage = null;

            try
            {                
                PagedComputerPhysicalLocations = await _getComputerPhysicalLocationsUseCase.ExecuteAsync(page, PageSize);

                ComputerPhysicalLocations = PagedComputerPhysicalLocations.Items;
            }
            catch (Exception)
            {
                ErrorMessage = "Não foi possível carregar os computadores.";
                ComputerPhysicalLocations = Array.Empty<ComputerPhysicalLocationReadDto>();
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task PreviousPageAsync()
        {
            if (CurrentPage > 1)
                await LoadComputersAsync(CurrentPage - 1);
        }

        private async Task NextPageAsync()
        {
            if (CurrentPage < TotalPages)
                await LoadComputersAsync(CurrentPage + 1);
        }

        private IEnumerable<ComputerPhysicalLocationReadDto> FilteredComputerPhysicalLocations =>
            ComputerPhysicalLocations.Where(computer =>
                string.IsNullOrWhiteSpace(SearchTerm) ||
                Contains(computer.Campus.Name, SearchTerm) ||
                Contains(computer.Building.Name, SearchTerm) ||
                Contains(computer.Floor.ToString(), SearchTerm) ||                
                Contains(computer.Room.Name, SearchTerm)
            );

        private static bool Contains(string? source, string search) =>
            source?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false;

        private static string GetLocation(ComputerReadDto computer)
        {
            var location = computer.ComputerPhysicalLocation;

            if (location is null)
                return "Localização não informada";

            return $"{location.Campus?.Name ?? "—"} / " +
                   $"{location.Building?.Name ?? "—"} / " +
                   $"Andar {location.Floor} / " +
                   $"{location.Room?.Name ?? "—"}";
        }

        private static string GetPowerStatusClass(string? status)
        {
            var normalizedStatus = status?.Trim().ToLowerInvariant();

            return normalizedStatus switch
            {
                "on" or "online" or "ligado" or "poweredon" or "powered_on"
                    => "status status-online",

                "off" or "offline" or "desligado" or "poweredoff" or "powered_off"
                    => "status status-offline",

                _ => "status status-unknown"
            };
        }

        private void OpenComputerPhysicalLocation(string id_computer_physical_location)
        {
            Navigation.NavigateTo($"/localizacaofisica/editar/{id_computer_physical_location}");
        }

    }
}
