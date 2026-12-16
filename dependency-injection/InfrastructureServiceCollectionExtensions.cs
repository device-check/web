using application.Interfaces;
using infrastructure.Options;
using infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace Microsoft.Extensions.DependencyInjection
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

            services.AddHttpClient<IComputerRepository, ComputerHttpRepository>(ConfigureGatewayClient);
            services.AddHttpClient<IComputerPhysicalLocationRepository, ComputerPhysicalLocationHttpRepository>(ConfigureGatewayClient);

            return services;
        }

        private static void ConfigureGatewayClient(IServiceProvider serviceProvider, HttpClient client)
        {
            var options = serviceProvider.GetRequiredService<IOptions<GatewayOptions>>().Value;

            client.BaseAddress = new Uri(options.Url);
        }
    }
}
