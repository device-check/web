using application.Interfaces;
using infrastructure.Http;
using infrastructure.Options;
using infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace dependency_injection
{
    public static class InfrastructureServiceCollectionExtensions
    {
        /// <summary>
        /// Registra as implementações da infraestrutura (clients HTTP do gateway) e suas opções.
        /// </summary>
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddOptions<GatewayOptions>()
                .Bind(configuration.GetSection(GatewayOptions.SectionName))
                .ValidateDataAnnotations()
                .ValidateOnStart();

            services.AddTransient<ApiExceptionHandler>();
            services
                .AddHttpClient<IComputerRepository, ComputerHttpRepository>(ConfigureGatewayClient)
                .AddHttpMessageHandler<ApiExceptionHandler>();
            services
                .AddHttpClient<IComputerPhysicalLocationRepository, ComputerPhysicalLocationHttpRepository>(ConfigureGatewayClient)
                .AddHttpMessageHandler<ApiExceptionHandler>();
            services
                .AddHttpClient<ICampusRepository, CampusHttpRepository>(ConfigureGatewayClient)
                .AddHttpMessageHandler<ApiExceptionHandler>();
            services
                .AddHttpClient<IBuildingRepository, BuildingHttpRepository>(ConfigureGatewayClient)
                .AddHttpMessageHandler<ApiExceptionHandler>();
            services
                .AddHttpClient<IRoomRepository, RoomHttpRepository>(ConfigureGatewayClient)
                .AddHttpMessageHandler<ApiExceptionHandler>();

            return services;
        }

        private static void ConfigureGatewayClient(IServiceProvider serviceProvider, HttpClient client)
        {
            var options = serviceProvider.GetRequiredService<IOptions<GatewayOptions>>().Value;

            client.BaseAddress = new Uri(options.Url);
        }
    }
}
