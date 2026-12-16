using application.Common;
using application.Dtos.Computer;
using application.UseCases.ComputerUseCases;
using Microsoft.AspNetCore.Components;

namespace interface_adapters.Components.Pages.Computador
{
    public partial class Computador
    {
        private const int PageSize = 10;

        [Inject]
        private NavigationManager Navigation { get; set; } = default!;

        [Inject]
        private GetComputersUseCase GetComputers { get; set; } = default!;

        private bool IsLoading { get; set; } = true;

        private string? ErrorMessage { get; set; }

        private PagedResult<ComputerReadDto>? PagedComputers { get; set; }

        private IReadOnlyCollection<ComputerReadDto> Computers { get; set; }
            = Array.Empty<ComputerReadDto>();

        private int CurrentPage =>
            PagedComputers?.Pagination.CurrentPage ?? 1;

        private int TotalPages =>
            PagedComputers?.Pagination.TotalPages ?? 0;

        private int TotalItems =>
            PagedComputers?.Pagination.TotalItems ?? 0;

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
                PagedComputers = await GetComputers.ExecuteAsync(page, PageSize);

                Computers = PagedComputers.Items;
            }
            catch (Exception)
            {
                ErrorMessage = "Não foi possível carregar os computadores.";
                Computers = Array.Empty<ComputerReadDto>();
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

        private IEnumerable<ComputerReadDto> FilteredComputers =>
            Computers.Where(computer =>
                string.IsNullOrWhiteSpace(SearchTerm) ||
                Contains(computer.ComputerMacAddress, SearchTerm) ||
                Contains(computer.ComputerIpv4Address, SearchTerm) ||
                Contains(computer.ComputerType, SearchTerm) ||
                Contains(GetLocation(computer), SearchTerm) ||
                Contains(computer.ComputerPowerStatus, SearchTerm)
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

        private void OpenComputer(string id_computer)
        {
            Navigation.NavigateTo($"/computador/editar/{id_computer}");
        }
    }
}
