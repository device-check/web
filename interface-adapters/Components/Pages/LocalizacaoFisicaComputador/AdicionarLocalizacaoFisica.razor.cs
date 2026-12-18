using application.Dtos.Building;
using application.Dtos.Campus;
using application.Dtos.ComputerPhysicalLocation;
using application.Dtos.Room;
using application.UseCases.BuildingUseCases;
using application.UseCases.CampusUseCases;
using application.UseCases.ComputerPhysicalLocationUseCases;
using application.UseCases.RoomUseCases;
using Microsoft.AspNetCore.Components;

// O namespace precisa ser idêntico ao que o Razor gera a partir da pasta da página.
// Se a pasta se chamar "LocalizacaoFisica": interface_adapters.Components.Pages.LocalizacaoFisica
namespace interface_adapters.Components.Pages.LocalizacaoFisicaComputador
{
    public partial class AdicionarLocalizacaoFisica
    {
        // As listas de opções são carregadas de uma vez só.
        private const int OptionsPageSize = 1000;

        [Inject]
        private NavigationManager Navigation { get; set; } = default!;

        [Inject]
        private AddComputerPhysicalLocationUseCase AddComputerPhysicalLocation { get; set; } = default!;

        [Inject]
        private GetCampusUseCase GetCampuses { get; set; } = default!;

        [Inject]
        private GetBuildingUseCase GetBuildings { get; set; } = default!;

        [Inject]
        private GetRoomUseCase GetRooms { get; set; } = default!;

        [Inject]
        private AddCampusUseCase AddCampus { get; set; } = default!;

        [Inject]
        private AddBuildingUseCase AddBuilding { get; set; } = default!;

        [Inject]
        private AddRoomUseCase AddRoom { get; set; } = default!;


        // --------------------------------------------------
        // FORM MODEL
        // --------------------------------------------------

        private ComputerPhysicalLocationCreateDto Model { get; set; } = new()
        {
            IdCampus = Guid.Empty,
            IdBuilding = Guid.Empty,
            FloorNumber = 0,
            IdRoom = Guid.Empty
        };


        // --------------------------------------------------
        // OPTIONS (campus, prédios e salas)
        // --------------------------------------------------

        private IReadOnlyList<CampusReadDto> Campuses = [];
        private IReadOnlyList<BuildingReadDto> Buildings = [];
        private IReadOnlyList<RoomReadDto> Rooms = [];

        private bool IsLoading = true;
        private string? LoadError;

        protected override async Task OnInitializedAsync()
        {
            await LoadOptionsAsync();
        }

        private async Task LoadOptionsAsync()
        {
            IsLoading = true;
            LoadError = null;

            try
            {
                await Task.WhenAll(
                    LoadCampusesAsync(),
                    LoadBuildingsAsync(),
                    LoadRoomsAsync());
            }
            catch (Exception)
            {
                LoadError = "Não foi possível carregar os campus, prédios e salas.";
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task LoadCampusesAsync()
        {
            var result = await GetCampuses.ExecuteAsync(1, OptionsPageSize);
            Campuses = result.Items;
        }

        private async Task LoadBuildingsAsync()
        {
            var result = await GetBuildings.ExecuteAsync(1, OptionsPageSize);
            Buildings = result.Items;
        }

        private async Task LoadRoomsAsync()
        {
            var result = await GetRooms.ExecuteAsync(1, OptionsPageSize);
            Rooms = result.Items;
        }


        // --------------------------------------------------
        // SUBMIT
        // --------------------------------------------------

        private bool IsSubmitting;

        private string CampusError = string.Empty;
        private string BuildingError = string.Empty;
        private string RoomError = string.Empty;
        private string SubmitError = string.Empty;

        private async Task HandleSubmit()
        {
            CampusError = BuildingError = RoomError = SubmitError = string.Empty;

            // [Required] não detecta Guid.Empty (Guid é tipo de valor), então a seleção é validada aqui.
            if (Model.IdCampus == Guid.Empty)
                CampusError = "Selecione um campus.";

            if (Model.IdBuilding == Guid.Empty)
                BuildingError = "Selecione um prédio.";

            if (Model.IdRoom == Guid.Empty)
                RoomError = "Selecione uma sala.";

            if (CampusError.Length > 0 || BuildingError.Length > 0 || RoomError.Length > 0)
                return;

            IsSubmitting = true;

            try
            {
                await AddComputerPhysicalLocation.ExecuteAsync(Model);

                Navigation.NavigateTo("/localizacaofisica");
            }
            catch (Exception)
            {
                SubmitError = "Não foi possível cadastrar a localização física.";
            }
            finally
            {
                IsSubmitting = false;
            }
        }


        // --------------------------------------------------
        // QUICK ADD (novo campus, prédio ou sala sem sair da tela)
        // --------------------------------------------------

        private enum QuickAddKind
        {
            None,
            Campus,
            Building,
            Room
        }

        private QuickAddKind QuickAdd = QuickAddKind.None;
        private string QuickAddName = string.Empty;
        private string QuickAddError = string.Empty;
        private bool IsSavingQuickAdd;

        private string QuickAddTitle => QuickAdd switch
        {
            QuickAddKind.Campus => "Novo campus",
            QuickAddKind.Building => "Novo prédio",
            QuickAddKind.Room => "Nova sala",
            _ => string.Empty
        };

        private void OpenQuickAdd(QuickAddKind kind)
        {
            QuickAdd = kind;
            QuickAddName = string.Empty;
            QuickAddError = string.Empty;
        }

        private void CloseQuickAdd()
        {
            QuickAdd = QuickAddKind.None;
        }

        private async Task SaveQuickAddAsync()
        {
            var name = QuickAddName.Trim();

            if (name.Length == 0)
            {
                QuickAddError = "Informe o nome.";
                return;
            }

            IsSavingQuickAdd = true;
            QuickAddError = string.Empty;

            try
            {
                // Os casos de uso de cadastro não devolvem o item criado. Por isso a lista é recarregada
                // e o novo item é localizado pelo nome para já ficar selecionado.
                switch (QuickAdd)
                {
                    case QuickAddKind.Campus:
                        await AddCampus.ExecuteAsync(new CampusCreateDto { Name = name });
                        await LoadCampusesAsync();
                        Model.IdCampus = Campuses
                            .FirstOrDefault(x => SameName(x.Name, name))?.id_campus ?? Model.IdCampus;
                        CampusError = string.Empty;
                        break;

                    case QuickAddKind.Building:
                        await AddBuilding.ExecuteAsync(new BuildingCreateDto { Name = name });
                        await LoadBuildingsAsync();
                        Model.IdBuilding = Buildings
                            .FirstOrDefault(x => SameName(x.Name, name))?.id_building ?? Model.IdBuilding;
                        BuildingError = string.Empty;
                        break;

                    case QuickAddKind.Room:
                        await AddRoom.ExecuteAsync(new RoomCreateDto { Name = name });
                        await LoadRoomsAsync();
                        Model.IdRoom = Rooms
                            .FirstOrDefault(x => SameName(x.Name, name))?.id_room ?? Model.IdRoom;
                        RoomError = string.Empty;
                        break;
                }

                CloseQuickAdd();
            }
            catch (Exception)
            {
                QuickAddError = "Não foi possível cadastrar. Tente novamente.";
            }
            finally
            {
                IsSavingQuickAdd = false;
            }
        }

        private static bool SameName(string? current, string expected) =>
            string.Equals(current?.Trim(), expected, StringComparison.OrdinalIgnoreCase);
    }
}