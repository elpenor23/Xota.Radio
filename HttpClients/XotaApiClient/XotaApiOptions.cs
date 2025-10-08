namespace Xota.Radio.HttpClients.XotaApiClient;

public class XotaApiOptions
{
    public static string Position = "HttpClients:XotaApi";

    public required string Url { get; set; }
    public required XotaApiEndpoints EndPoints { get; set; }
}

public class XotaApiEndpoints {
    public required string GetAll { get; set; }
}
