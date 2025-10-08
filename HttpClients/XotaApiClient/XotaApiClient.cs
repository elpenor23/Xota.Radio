using Microsoft.Extensions.Options;

namespace Xota.Radio.HttpClients.XotaApiClient;

public class XotaApiClient(HttpClient client, ILogger<XotaApiClient> logger, IOptions<XotaApiOptions> options) : HttpClientBase(client, logger),  IXotaApiClient
{
    public async Task<T?> GetXotaListAsync<T>() where T: class
    {
        var x = await GetAsync<T>(options.Value.EndPoints.GetAll);
        return x;
    }
}
