namespace application.Common
{
    /// <summary>
    /// Informações de paginação, independentes do formato usado pelo serviço remoto.
    /// </summary>
    public sealed record PaginationInfo(int CurrentPage, int PageSize, int TotalItems, int TotalPages);

    /// <summary>
    /// Página de resultados devolvida pelos casos de uso de listagem.
    /// </summary>
    public sealed record PagedResult<T>(IReadOnlyList<T> Items, PaginationInfo Pagination);
}
