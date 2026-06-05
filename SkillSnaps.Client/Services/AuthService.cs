// SkillSnaps.Client/Services/AuthService.cs
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.JSInterop;
using Microsoft.AspNetCore.Components.Authorization;
using SkillSnaps.Shared.Auth;

namespace SkillSnaps.Client.Services
{
    public class AuthService
    {
        private readonly HttpClient _http;
        private readonly IJSRuntime _js;
        private readonly AuthenticationStateProvider _authProvider;

        private const string TokenKey = "authToken";

        public AuthService(HttpClient http, IJSRuntime js, AuthenticationStateProvider authProvider)
        {
            _http = http;
            _js = js;
            _authProvider = authProvider;
        }

        public async Task<(bool Success, string? ErrorMessage)> RegisterAsync(RegisterDto register)
        {
            var response = await _http.PostAsJsonAsync("api/auth/register", register);
            if (response.IsSuccessStatusCode)
                return (true, null);

            try
            {
                var error = await response.Content.ReadFromJsonAsync<Dictionary<string, object>>();
                if (error != null && error.ContainsKey("errors"))
                    return (false, error["errors"]?.ToString() ?? "Registration failed.");
            }
            catch { }

            return (false, $"Registration failed ({response.StatusCode}).");
        }

        public async Task<UserDto?> LoginAsync(LoginDto login)
        {
            var response = await _http.PostAsJsonAsync("api/auth/login", login);

            if (response.IsSuccessStatusCode)
            {
                var user = await response.Content.ReadFromJsonAsync<UserDto>();
                if (user != null && !string.IsNullOrEmpty(user.Token))
                {
                    // Store token in localStorage
                    await _js.InvokeVoidAsync("localStorage.setItem", TokenKey, user.Token);
                    // Set Authorization header globally
                    _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", user.Token);
                    // Notify auth state change
                    ((CustomAuthProvider)_authProvider).NotifyUserAuthentication(user.Token);
                }
                return user;
            }

            return null;
        }

        public async Task LogoutAsync()
        {
            await _js.InvokeVoidAsync("localStorage.removeItem", TokenKey);
            _http.DefaultRequestHeaders.Authorization = null;
            ((CustomAuthProvider)_authProvider).NotifyUserLogout();
        }

        public async Task<string?> GetTokenAsync()
        {
            return await _js.InvokeAsync<string>("localStorage.getItem", TokenKey);
        }

        public async Task InitializeAsync()
        {
            var token = await GetTokenAsync();
            if (!string.IsNullOrEmpty(token))
            {
                _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                ((CustomAuthProvider)_authProvider).NotifyUserAuthentication(token);
            }
        }
    }
}
