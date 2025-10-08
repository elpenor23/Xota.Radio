namespace Xota.Radio.HttpClients.XotaApiClient;

public interface IXotaApiClient
{
    Task<T?> GetXotaListAsync<T>() where T: class;
}
