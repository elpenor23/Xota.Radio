using Xota.Radio.HttpClients.XotaApiClient;
using Xota.Radio.Models;

namespace Xota.Radio.Services;

public class XotaService(IXotaApiClient xotaApiClient, ILogger<XotaService> logger) : IXotaService
{
    public async Task<XotaResponse[]> GetXotaItems()
    {
        XotaResponse[] ret = [];
        var x = await xotaApiClient.GetXotaListAsync<XotaResponse[]>();

        logger.LogInformation("Got {numXotaItems} items from Xota Api", x?.Count() ?? 0);

        if (x is not null)
            ret = x;

        return ret;
    }
}
