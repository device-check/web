namespace infrastructure.Http
{
    public sealed class ApiException : Exception
    {
        public int StatusCode { get; }

        public string? Title { get; }

        public ApiException(
            int statusCode,
            string? title,
            string? detail)
            : base(detail ?? title ?? "Ocorreu um erro na comunicação com o servidor.")
        {
            StatusCode = statusCode;
            Title = title;
        }
    }
}
