namespace application.Interfaces
{
    public interface IComputerPhysicalLocationHttpClient
    {
        Task<HttpResponseMessage> GetAllAsync(int page, int pageSize);


    }
}