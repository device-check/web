using application.Dtos.Building;
using application.Dtos.Campus;
using application.Dtos.Computer;
using application.Dtos.ComputerPhysicalLocation;
using application.Dtos.Room;
using application.UseCases.BuildingUseCases;
using application.UseCases.CampusUseCases;
using application.UseCases.ComputerPhysicalLocationUseCases;
using application.UseCases.ComputerUseCases;
using application.UseCases.RoomUseCases;
using Microsoft.AspNetCore.Components;

namespace interface_adapters.Components.Pages.LocalizacaoFisicaComputador
{
    public partial class EditarLocalizacaoFisica
    {
        public IReadOnlyList<CampusReadDto> Campus { get; set; } = [];
        public IReadOnlyList<BuildingReadDto> Building { get; set; } = [];
        public IReadOnlyList<RoomReadDto> Room { get; set; } = [];

        [Parameter]
        public string id_computer_physical_location { get; set; } = string.Empty;

        [Inject]
        private NavigationManager Navigation { get; set; } = default!;          

        [Inject]
        private GetComputerPhysicalLocationByIdUseCase _getComputerPhysicalLocationByIdUseCase { get; set; } = default!;

        [Inject]
        private UpdateComputerPhysicalLocationUseCase _updateComputerPhysicalLocationUseCase { get; set; } = default!;

        [Inject]
        private GetCampusUseCase _getCampusUseCase { get; set; } = default!;

        [Inject]
        private GetBuildingUseCase _getBuildingUseCase { get; set; } = default!;

        [Inject]
        private GetRoomUseCase _getRoomUseCase { get; set; } = default!;

        private ComputerPhysicalLocationUpdateDto Model { get; set; } = new();

        private ComputerPhysicalLocationReadDto PhysicalLocation = default!;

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
            await LoadComputerPhysicalLocationAsync();
        }        

        private async Task LoadComputerPhysicalLocationAsync()
        {
            IsLoading = true;
            LoadErrorMessage = null;

            try
            {                
                PhysicalLocation = await _getComputerPhysicalLocationByIdUseCase.ExecuteAsync(id_computer_physical_location);

                var campusResponse = await _getCampusUseCase.ExecuteAsync(1, 1000);
                Campus = campusResponse.Items;

                var buildingResponse = await _getBuildingUseCase.ExecuteAsync(1, 1000);
                Building = buildingResponse.Items;

                var roomResponse = await _getRoomUseCase.ExecuteAsync(1, 1000);
                Room = roomResponse.Items;

                //Model.ComputerMacAddress = computer.ComputerMacAddress;
                //Model.ComputerIpv4Address = computer.ComputerIpv4Address;

                // TODO: pré-selecionar Model.IdComputerPhysicalLocation com a localização atual
                // do computador (computer.ComputerPhysicalLocation?.id_computer_physical_location);
                // hoje o seletor inicia sem seleção.
            }
            catch (Exception)
            {
                LoadErrorMessage = "Não foi possível carregar os dados da localização física.";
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
                await _updateComputerPhysicalLocationUseCase.ExecuteAsync(id_computer_physical_location, Model);

                SuccessMessage = "Localização física atualizada com sucesso.";

                Navigation.NavigateTo("/localizacaofisica");
            }
            catch (Exception)
            {
                ErrorMessage = "Não foi possível atualizar a localização física.";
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
                //await DeleteComputer.ExecuteAsync(id_computer);

                Navigation.NavigateTo("/localizacaofisica");
            }
            catch (Exception)
            {
                ErrorMessage = "Não foi possível excluir a localização física.";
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
