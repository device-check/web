namespace application.Exceptions
{
    /// <summary>
    /// Falha ao consumir um serviço externo (o BFF não conseguiu obter ou aplicar o que foi pedido).
    /// A camada de apresentação pode tratá-la sem conhecer HTTP.
    /// </summary>
    public class ExternalServiceException : Exception
    {
        public int? StatusCode { get; }

        public ExternalServiceException(string message, int? statusCode = null)
            : base(message)
        {
            StatusCode = statusCode;
        }
    }
}
