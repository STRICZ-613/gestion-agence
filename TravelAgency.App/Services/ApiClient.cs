using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using TravelAgency.Shared.Json;

namespace TravelAgency.App.Services;

/// <summary>Error with a message that is safe to show to the user.</summary>
public class ApiException : Exception
{
    public HttpStatusCode? StatusCode { get; }
    public ApiException(string message, HttpStatusCode? statusCode = null, Exception? inner = null)
        : base(message, inner) => StatusCode = statusCode;
}

/// <summary>
/// The ONE place that talks HTTP to the server (used by both interfaces).
/// Adds the token, reads { "error": "..." } messages, turns network problems into friendly ApiExceptions.
/// All *ApiService classes are thin wrappers around this.
/// </summary>
public class ApiClient
{
    public static ApiClient Instance { get; } = new();

    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(15) };

    public Task<T?> GetAsync<T>(string path) => SendAsync<T>(HttpMethod.Get, path, null);
    public Task<T?> PostAsync<T>(string path, object? body = null) => SendAsync<T>(HttpMethod.Post, path, body);
    public Task<T?> PutAsync<T>(string path, object? body) => SendAsync<T>(HttpMethod.Put, path, body);
    public Task DeleteAsync(string path) => SendAsync<object>(HttpMethod.Delete, path, null);

    /// <summary>For PDF downloads.</summary>
    public async Task<byte[]> GetBytesAsync(string path)
    {
        using var response = await SendRawAsync(HttpMethod.Get, path, null);
        return await response.Content.ReadAsByteArrayAsync();
    }

    private async Task<T?> SendAsync<T>(HttpMethod method, string path, object? body)
    {
        using var response = await SendRawAsync(method, path, body);
        if (response.StatusCode == HttpStatusCode.NoContent || response.Content.Headers.ContentLength == 0)
            return default;
        try
        {
            return await response.Content.ReadFromJsonAsync<T>(ApiJson.Options);
        }
        catch (JsonException ex)
        {
            throw new ApiException("The server sent an answer the application could not read.", response.StatusCode, ex);
        }
    }

    private async Task<HttpResponseMessage> SendRawAsync(HttpMethod method, string path, object? body)
    {
        var request = new HttpRequestMessage(method, $"http://{SessionManager.ServerAddress}{path}");
        if (SessionManager.Token != null)
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.Token);
        if (body != null)
            request.Content = JsonContent.Create(body, body.GetType(), options: ApiJson.Options);

        HttpResponseMessage response;
        try
        {
            response = await _http.SendAsync(request);
        }
        catch (TaskCanceledException ex)
        {
            throw new ApiException("The server did not answer in time. Check the address and your network.", null, ex);
        }
        catch (HttpRequestException ex)
        {
            throw new ApiException($"Cannot reach the server at {SessionManager.ServerAddress}. Is the Agency application running?", null, ex);
        }
        catch (UriFormatException ex)
        {
            throw new ApiException("The server address is not valid (expected host:port).", null, ex);
        }

        if (!response.IsSuccessStatusCode)
        {
            var message = await ReadErrorAsync(response);
            response.Dispose();
            throw new ApiException(message, response.StatusCode);
        }
        return response;
    }

    private static async Task<string> ReadErrorAsync(HttpResponseMessage response)
    {
        try
        {
            using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            if (doc.RootElement.TryGetProperty("error", out var e) && e.GetString() is { Length: > 0 } text)
                return text;
        }
        catch (JsonException) { /* not JSON, use the generic message below */ }

        return response.StatusCode switch
        {
            HttpStatusCode.Unauthorized => "Please log in again.",
            HttpStatusCode.Forbidden => "You are not allowed to do this.",
            HttpStatusCode.NotFound => "Not found.",
            _ => "Something went wrong on the server."
        };
    }
}
