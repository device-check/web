using application.UseCases.BuildingUseCases;
using application.UseCases.CampusUseCases;
using application.UseCases.ComputerPhysicalLocationUseCases;
using application.UseCases.ComputerUseCases;
using application.UseCases.RoomUseCases;
using Microsoft.Extensions.DependencyInjection;

namespace dependency_injection
{
    public static class ApplicationServiceCollectionExtensions
    {
        /// <summary>
        /// Registra os casos de uso da camada de aplicação.
        /// </summary>
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<GetComputersUseCase>();
            services.AddScoped<GetComputerByIdUseCase>();
            services.AddScoped<AddComputerUseCase>();
            services.AddScoped<UpdateComputerUseCase>();
            services.AddScoped<DeleteComputerUseCase>();

            services.AddScoped<GetComputerPhysicalLocationsUseCase>();
            services.AddScoped<AddComputerPhysicalLocationUseCase>();
            services.AddScoped<GetComputerPhysicalLocationByIdUseCase>();
            services.AddScoped<UpdateComputerPhysicalLocationUseCase>();

            services.AddScoped<AddCampusUseCase>();
            services.AddScoped<GetCampusUseCase>();
            services.AddScoped<GetCampusByIdUseCase>();
            services.AddScoped<DeleteCampusUseCase>();
            services.AddScoped<UpdateCampusUseCase>();

            services.AddScoped<AddBuildingUseCase>();
            services.AddScoped<GetBuildingUseCase>();
            services.AddScoped<GetBuildingByIdUseCase>();
            services.AddScoped<DeleteBuildingUseCase>();
            services.AddScoped<UpdateBuildingUseCase>();

            services.AddScoped<AddRoomUseCase>();
            services.AddScoped<GetRoomUseCase>();
            services.AddScoped<GetRoomByIdUseCase>();
            services.AddScoped<DeleteRoomUseCase>();
            services.AddScoped<UpdateRoomUseCase>();

            return services;
        }
    }
}
