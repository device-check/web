using application.Dtos.Computer;
using application.Dtos.ComputerPhysicalLocation;
using application.UseCases.ComputerPhysicalLocationUseCases;
using application.UseCases.ComputerUseCases;
using Microsoft.AspNetCore.Components;

namespace interface_adapters.Components.Pages.Computador
{
    public partial class EditarComputador
    {
        [Parameter]
        public string id_computer { get; set; } = string.Empty;

        [Inject]
        private NavigationManager Navigation { get; set; } = default!;

        [Inject]
        private GetComputerByIdUseCase GetComputerById { get; set; } = default!;

        [Inject]
        private UpdateComputerUseCase UpdateComputer { get; set; } = default!;

        [Inject]
        private DeleteComputerUseCase DeleteComputer { get; set; } = default!;

        [Inject]
        private GetComputerPhysicalLocationsUseCase GetComputerPhysicalLocations { get; set; } = default!;

        private ComputerUpdateDto Model { get; set; } = new();

        private IReadOnlyList<ComputerPhysicalLocationReadDto> PhysicalLocations = [];

        private bool IsLoading { get; set; } = true;

        private bool IsSaving { get; set; }

        private bool IsDeleting { get; set; }

        private bool ShowDeleteConfirmation { get; set; }

        // Falha ao carregar a página (substitui o formulário pela tela de erro).
        private string? LoadErrorMessage { get; set; }

        // Falha ao salvar/excluir (exibida dentro do formulário).
        private string? ErrorMessage { get; set; }

        private string? SuccessMessage { get; set; }

        protected override async Task OnParametersSetAsync()
        {
            await LoadComputerAsync();
        }

        private async Task LoadComputerAsync()
        {
            IsLoading = true;
            LoadErrorMessage = null;

            try
            {
                var locations = await GetComputerPhysicalLocations.ExecuteAsync(1, 1000);
                PhysicalLocations = locations.Items;

                var computer = await GetComputerById.ExecuteAsync(id_computer);

                Model.ComputerMacAddress = computer.ComputerMacAddress;
                Model.ComputerIpv4Address = computer.ComputerIpv4Address;

                // TODO: pré-selecionar Model.IdComputerPhysicalLocation com a localização atual
                // do computador (computer.ComputerPhysicalLocation?.id_computer_physical_location);
                // hoje o seletor inicia sem seleção.
            }
            catch (Exception)
            {
                LoadErrorMessage = "Não foi possível carregar os dados do computador.";
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task UpdateAsync()
        {
            IsSaving = true;
            ErrorMessage = null;
            SuccessMessage = null;

            try
            {
                await UpdateComputer.ExecuteAsync(id_computer, Model);

                SuccessMessage = "Computador atualizado com sucesso.";

                Navigation.NavigateTo("/computador");
            }
            catch (Exception)
            {
                ErrorMessage = "Não foi possível atualizar o computador.";
            }
            finally
            {
                IsSaving = false;
            }
        }

        private async Task DeleteAsync()
        {
            IsDeleting = true;
            ErrorMessage = null;

            try
            {
                await DeleteComputer.ExecuteAsync(id_computer);

                Navigation.NavigateTo("/computador");
            }
            catch (Exception)
            {
                ErrorMessage = "Não foi possível excluir o computador.";
            }
            finally
            {
                IsDeleting = false;
            }
        }

        private void GoBack()
        {
            Navigation.NavigateTo("/computador");
        }
    }
}
