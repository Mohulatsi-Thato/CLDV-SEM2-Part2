using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ABCRetailers.Functions.Helpers;

public class HttpJson
{
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    public static async Task<T?> ReadFromJsonAsync<T>(Stream body)
    {
        using var reader = new StreamReader(body, Encoding.UTF8);
        var content = await reader.ReadToEndAsync();
        return JsonSerializer.Deserialize<T>(content, _jsonOptions);
    }

    public static HttpResponseData CreateJsonResponse<T>(HttpRequestData req, T data, int statusCode = 200)
    {
        var response = req.CreateResponse();
        response.StatusCode = (System.Net.HttpStatusCode)statusCode;
        response.Headers.Add("Content-Type", "application/json");
        response.WriteString(JsonSerializer.Serialize(data, _jsonOptions));
        return response;
    }
}