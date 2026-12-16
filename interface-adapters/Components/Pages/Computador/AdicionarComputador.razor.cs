using application.Dtos.Building;
using application.Dtos.Campus;
using application.Dtos.Computer;
using application.Dtos.ComputerPhysicalLocation;
using application.Dtos.Room;
using application.UseCases.ComputerPhysicalLocationUseCases;
using application.UseCases.ComputerUseCases;
using Microsoft.AspNetCore.Components;

namespace interface_adapters.Components.Pages.Computador
{
    public partial class AdicionarComputador
    {
        [Inject]
        private GetComputerPhysicalLocationsUseCase GetComputerPhysicalLocations { get; set; } = default!;

        [Inject]
        private AddComputerUseCase AddComputer { get; set; } = default!;

        // --------------------------------------------------
        // FORM MODELS
        // --------------------------------------------------

        private ComputerCreateDto ComputerCreateDto = new()
        {
            ComputerMacAddress = string.Empty,
            ComputerIpv4Address = string.Empty,
            IdComputerPhysicalLocation = Guid.Empty
        };

        private ComputerPhysicalLocationCreateDto PhysicalLocationCreateDto = new()
        {
            IdCampus = Guid.Empty,
            IdBuilding = Guid.Empty,
            FloorNumber = 0,
            IdRoom = Guid.Empty
        };


        // --------------------------------------------------
        // NAVIGATION
        // --------------------------------------------------

        private int CurrentStep = 1;

        private string GetStepDescription()
        {
            return CurrentStep switch
            {
                1 => "Identificação do computador",
                2 => "Localização física",
                3 => "Finalização",
                _ => string.Empty
            };
        }

        private async Task GoToLocationStep()
        {
            CurrentStep = 2;

            // TODO: executar a consulta apenas quando necessário.
            var locations = await GetComputerPhysicalLocations.ExecuteAsync(1, 10);

            PhysicalLocations = locations.Items;
        }

        private void GoToFinalStep()
        {
            if (ComputerCreateDto.IdComputerPhysicalLocation == Guid.Empty)
            {
                LocationError = "Selecione uma localização física.";
                return;
            }

            LocationError = string.Empty;
            CurrentStep = 3;
        }

        private void PreviousStep()
        {
            if (CurrentStep > 1)
                CurrentStep--;
        }


        // --------------------------------------------------
        // PHYSICAL LOCATIONS
        // --------------------------------------------------

        private IReadOnlyList<ComputerPhysicalLocationReadDto> PhysicalLocations = [];

        private bool IsLoadingLocations;

        private string LocationError = string.Empty;

        private ComputerPhysicalLocationReadDto? SelectedLocation =>
            PhysicalLocations.FirstOrDefault(
                x => x.id_computer_physical_location ==
                     ComputerCreateDto.IdComputerPhysicalLocation);


        // --------------------------------------------------
        // NEW PHYSICAL LOCATION
        // --------------------------------------------------

        private bool ShowNewLocationForm;
        private bool IsCreatingLocation;

        private string LocationCreationError = string.Empty;

        private List<CampusReadDto> Campuses = [];
        private List<BuildingReadDto> Buildings = [];
        private List<RoomReadDto> Rooms = [];

        private void OpenNewLocationForm()
        {
            ShowNewLocationForm = true;
            LocationCreationError = string.Empty;

            ResetPhysicalLocationForm();

            // TODO: consultar os campi utilizando o UseCase de leitura.
        }

        private void CloseNewLocationForm()
        {
            ShowNewLocationForm = false;
        }

        private void ResetPhysicalLocationForm()
        {
            PhysicalLocationCreateDto = new()
            {
                IdCampus = Guid.Empty,
                IdBuilding = Guid.Empty,
                FloorNumber = 0,
                IdRoom = Guid.Empty
            };

            Buildings.Clear();
            Rooms.Clear();
        }

        private void OnCampusChanged()
        {
            // Limpar os dados dependentes do campus anterior.
            PhysicalLocationCreateDto.IdBuilding = Guid.Empty;
            PhysicalLocationCreateDto.IdRoom = Guid.Empty;

            Buildings.Clear();
            Rooms.Clear();

            // TODO: consultar os prédios do campus selecionado utilizando o UseCase.
        }

        private void OnBuildingChanged()
        {
            // Limpar a sala selecionada anteriormente.
            PhysicalLocationCreateDto.IdRoom = Guid.Empty;

            Rooms.Clear();

            // TODO: consultar as salas do prédio selecionado utilizando o UseCase.
        }

        private async Task HandleCreatePhysicalLocation()
        {
            LocationCreationError = string.Empty;

            if (PhysicalLocationCreateDto.IdCampus == Guid.Empty ||
                PhysicalLocationCreateDto.IdBuilding == Guid.Empty ||
                PhysicalLocationCreateDto.IdRoom == Guid.Empty)
            {
                LocationCreationError = "Preencha todos os campos da localização.";
                return;
            }

            IsCreatingLocation = true;

            try
            {
                // TODO:
                // 1. Invocar o UseCase de criação da localização física.
                // 2. Obter o ComputerPhysicalLocationReadDto retornado,
                //    incluindo seu id_computer_physical_location.
                // 3. Adicionar o resultado em PhysicalLocations.
                // 4. Atualizar ComputerCreateDto.IdComputerPhysicalLocation
                //    com o identificador da localização criada.
                // 5. Fechar o formulário de criação.
                await Task.CompletedTask;
            }
            catch (Exception)
            {
                LocationCreationError =
                    "Não foi possível cadastrar a localização física.";
            }
            finally
            {
                IsCreatingLocation = false;
            }
        }


        // --------------------------------------------------
        // COMPUTER CREATION
        // --------------------------------------------------

        private bool IsSubmitting;
        private string SubmitError = string.Empty;

        private async Task HandleValidSubmit()
        {
            SubmitError = string.Empty;

            IsSubmitting = true;

            try
            {
                await AddComputer.ExecuteAsync(ComputerCreateDto);

                // TODO: após o cadastro bem-sucedido, navegar para /computador.
            }
            catch (Exception)
            {
                SubmitError = "Não foi possível cadastrar o computador.";
            }
            finally
            {
                IsSubmitting = false;
            }
        }
    }
}
