using System.Net.Http.Json;

namespace Fintech_Mobile.Service;

public class AuthService
{
    private readonly HttpClient _httpClient;

    public AuthService()
    {
        var handler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = (m, c, ch, e) => true
        };

        _httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://10.0.2.2:7280/")
        };
    }

    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/Login/login", request);
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
                if (result != null)
                {
                    await SecureStorage.SetAsync("jwt_token", result.Token);
                    await SecureStorage.SetAsync("user_id", result.UserId.ToString());
                    await SecureStorage.SetAsync("user_name", result.Name);
                    await SecureStorage.SetAsync("user_email", result.Email);
                }
                return result;
            }
            return null;
        }
        catch
        {
            return null;
        }
    }

    public async Task LogoutAsync()
    {
        SecureStorage.Remove("jwt_token");
        SecureStorage.Remove("user_id");
        SecureStorage.Remove("user_name");
        SecureStorage.Remove("user_email");
    }

    public async Task<bool> IsAuthenticatedAsync()
    {
        var token = await SecureStorage.GetAsync("jwt_token");
        return !string.IsNullOrEmpty(token);
    }

    public async Task<string?> GetUserNameAsync()
        => await SecureStorage.GetAsync("user_name");

    public async Task<long> GetUserIdAsync()
    {
        var id = await SecureStorage.GetAsync("user_id");
        return long.TryParse(id, out var userId) ? userId : 0;
    }
}
