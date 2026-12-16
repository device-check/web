using application.UseCases.ComputerPhysicalLocationUseCases;
using application.UseCases.ComputerUseCases;

namespace Microsoft.Extensions.DependencyInjection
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

            return services;
        }
    }
}
