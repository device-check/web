using application.Common;
using application.Exceptions;
using System.Net.Http.Json;

namespace infrastructure.Http
{
    internal static class HttpResponseMessageExtensions
    {
        /// <summary>
        /// Garante que o serviço remoto respondeu com sucesso; caso contrário lança
        /// <see cref="ExternalServiceException"/>, sem expor detalhes de HTTP à aplicação.
        /// </summary>
        public static Task EnsureSuccessAsync(this HttpResponseMessage response)
        {
            if (!response.IsSuccessStatusCode)
            {
                var statusCode = (int)response.StatusCode;

                throw new ExternalServiceException(
                    $"The remote service responded with status {statusCode} ({response.ReasonPhrase}).",
                    statusCode);
            }

            return Task.CompletedTask;
        }

        public static async Task<ApiResponse<T>> ReadEnvelopeAsync<T>(this HttpResponseMessage response)
        {
            await response.EnsureSuccessAsync();

            var envelope = await response.Content.ReadFromJsonAsync<ApiResponse<T>>();

            return envelope ?? throw new ExternalServiceException(
                "The remote service returned an empty response.",
                (int)response.StatusCode);
        }

        public static async Task<T> ReadDataAsync<T>(this HttpResponseMessage response)
        {
            var envelope = await response.ReadEnvelopeAsync<T>();

            return envelope.Data ?? throw new ExternalServiceException(
                "The remote service returned a response without data.",
                (int)response.StatusCode);
        }

        public static async Task<PagedResult<T>> ReadPagedAsync<T>(this HttpResponseMessage response, int requestedPageSize)
        {
            var envelope = await response.ReadEnvelopeAsync<List<T>>();

            var items = envelope.Data ?? [];
            var pagination = envelope.MetaData?.Pagination;

            return new PagedResult<T>(
                items,
                pagination is null
                    ? new PaginationInfo(1, requestedPageSize, items.Count, 0)
                    : new PaginationInfo(
                        pagination.CurrentPage,
                        pagination.PageSize,
                        pagination.TotalItems,
                        pagination.TotalPages));
        }
    }
}
