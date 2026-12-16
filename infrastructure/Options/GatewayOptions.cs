using System.ComponentModel.DataAnnotations;

namespace infrastructure.Options
{
    /// <summary>
    /// Configuração do gateway (seção "Gateway" do appsettings) pelo qual o BFF acessa os serviços.
    /// </summary>
    public sealed class GatewayOptions
    {
        public const string SectionName = "Gateway";

        [Required(ErrorMessage = "Gateway:Url is required.")]
        [Url(ErrorMessage = "Gateway:Url must be a valid absolute URL.")]
        public string Url { get; set; } = string.Empty;
    }
}
