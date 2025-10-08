using Xota.Radio.HttpClients.XotaApiClient;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;

namespace Xota.Radio.HttpClients;

public static class HttpClientConfiguration
{
    public static WebApplicationBuilder ConfigureHttpClients(this WebApplicationBuilder builder)
    {
        builder.Services.Configure<XotaApiOptions>(builder.Configuration.GetRequiredSection(XotaApiOptions.Position));

        builder.Services.AddHttpClient<IXotaApiClient, XotaApiClient.XotaApiClient>((serviceProvider, client) =>
        {
            var settings = serviceProvider
                .GetRequiredService<IOptions<XotaApiOptions>>().Value;

            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            client.DefaultRequestHeaders.Add("User-Agent", "Xota.Radio");

            client.BaseAddress = new Uri(settings.Url);
        });

        return builder;
    }
}
