
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Fintech_Mobile.Service;

public class ApiService
{
    private readonly HttpClient _httpClient;

    

    public ApiService()
    {
        var handler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true
        };

        _httpClient = new HttpClient(handler);
        _httpClient.BaseAddress = new Uri("https://api.example.com/"); // Replace with your API base URL
    }

    private async Task AdicionarTokenAsync()
    {
        var token = await SecureStorage.GetAsync("Jwt_token");
        if (!string.IsNullOrEmpty(token))
        {
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
    }

    public async Task<T?> GetAsync<T>(string endpoint) 
    {
        await AdicionarTokenAsync();
        var response = await _httpClient.GetAsync(endpoint);
        if (response.IsSuccessStatusCode)
            return await response.Content.ReadFromJsonAsync<T>();
        return default;
    }

    public async Task<T?> PostAsync<T>(string endpoint, object data)
    {
        await AdicionarTokenAsync();
        var response = await _httpClient.PostAsJsonAsync(endpoint, data);
        if (response.IsSuccessStatusCode)
            return await response.Content.ReadFromJsonAsync<T>();
        return default;
    }
    public async Task<bool> DeleteAsync(string endpoint) 
    {
        await AdicionarTokenAsync();
        var response = await _httpClient.DeleteAsync(endpoint);
        return response.IsSuccessStatusCode;
    }
}
