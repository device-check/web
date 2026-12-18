using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace infrastructure.Http
{
    public sealed class ApiExceptionHandler : DelegatingHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            var response = await base.SendAsync(request, cancellationToken);

            if (response.IsSuccessStatusCode)
                return response;

            ApiProblemDetails? problemDetails = null;

            try
            {
                problemDetails = await response.Content
                    .ReadFromJsonAsync<ApiProblemDetails>(
                        cancellationToken: cancellationToken);
            }
            catch
            {
                // A resposta não contém um ProblemDetails válido.
            }

            var exception = new ApiException(
                (int)response.StatusCode,
                problemDetails?.Title,
                problemDetails?.Detail
            );

            response.Dispose();

            throw exception;
        }
    }
}
