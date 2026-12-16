namespace infrastructure.Http
{
    // Envelope devolvido pelo gateway/serviços downstream.
    // É um detalhe de transporte: a camada de aplicação não o conhece.

    internal sealed class ApiResponse<T>
    {
        public T? Data { get; init; }
        public ApiResponseMetadata? MetaData { get; init; }
    }

    internal sealed class ApiResponseMetadata
    {
        public MetadataPagination? Pagination { get; init; }
    }

    internal sealed class MetadataPagination
    {
        public int CurrentPage { get; init; }
        public int PageSize { get; init; }
        public int TotalItems { get; init; }
        public int TotalPages { get; init; }
    }
}
