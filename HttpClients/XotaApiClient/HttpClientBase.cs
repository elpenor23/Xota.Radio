using System.Text.Json;

namespace Xota.Radio.HttpClients.XotaApiClient;

public class HttpClientBase(HttpClient httpClient, ILogger<XotaApiClient> logger)
{
    protected async Task<T?> GetAsync<T>(string endPoint) where T : class
    {
        var response = await httpClient.GetAsync(endPoint);

        if (!response.IsSuccessStatusCode)
        {
            var errorMessage = string.Format($"Error Getting data from {endPoint}. Status Code: {response.StatusCode}");
            throw new Exception(errorMessage);
        }

        var result = await response.Content.ReadAsStringAsync();

        logger.LogDebug(result);

        if (IsValidJson<T>(result))
            return JsonSerializer.Deserialize<T>(result);

        return result as T;

    }

    protected bool IsValidJson<T>(string strInput)
    {
        if (string.IsNullOrWhiteSpace(strInput)) { return false; }
        strInput = strInput.Trim();

        if
        (!(strInput.StartsWith("{") && strInput.EndsWith("}")) //For object
            && !(strInput.StartsWith("[") && strInput.EndsWith("]")) //For array
        )
        {
            //We are not JSON
            return false;
        }

        try
        {
            var obj = JsonDocument.Parse(strInput);
            return true;
        }
        catch (JsonException jex)
        {
            //Exception in parsing json
            logger.LogInformation(jex.Message);
            return false;
        }
        catch (Exception ex) //some other exception
        {
            logger.LogError(ex, "Error trying to parse JSON string.");
            return false;
        }

    }
}
