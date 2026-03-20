
using AppProject.DTOs;
using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace AppProject.Services
{
    public class AuthService
    {
        private readonly HttpClient _httpClient; // inject http client for api calls
        private static readonly JsonSerializerOptions _jsonOptions =
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }; // json serializer options

        private const string TokenKey = "auth_token";
        private const string UserKey = "auth_user_json";
        public AuthService()
        {
            _httpClient = new HttpClient(); // intialize http client
            {
                _httpClient.BaseAddress = new Uri(ApiConfig.BaseUrl + "/"); // set the base address for the api
            };

            System.Diagnostics.Debug.WriteLine("API Address: " + _httpClient.BaseAddress); // verifies api address is correct
        }

        public async Task<(UserDto? user, string? error)> RegisterAsync(RegisterDto dto)
        {
            try
            {
                var request = await _httpClient.PostAsJsonAsync("api/auth/register", dto); // sends post request to register endpoint
                var text = await request.Content.ReadAsStringAsync(); // reads the response as a string

                System.Diagnostics.Debug.WriteLine(request.StatusCode);
                System.Diagnostics.Debug.WriteLine(text);

                if (!request.IsSuccessStatusCode)
                {
                    return (null, text);
                }
                var user = JsonSerializer.Deserialize<UserDto>(text, _jsonOptions); // deserialize the repsonse to user dto
                return (user, null);
            }
            catch (TaskCanceledException ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return (null, ex.ToString());
            }
            catch (HttpRequestException ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return (null, ex.ToString());
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                return (null, ex.ToString());
            }
        }

        public async Task<(AuthResponseDto? auth, string? error)> LoginAsync(LoginDto dto)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/auth/login", dto); // sends post request to login endpoint
                var body = await response.Content.ReadAsStringAsync(); // reads as string

                System.Diagnostics.Debug.WriteLine($"{(int)response.StatusCode} > {response.ReasonPhrase}");
                System.Diagnostics.Debug.WriteLine(body);

                if (!response.IsSuccessStatusCode)
                {
                    return (null, string.IsNullOrWhiteSpace(body) ? $"HTTP {(int)response.StatusCode} - {response.ReasonPhrase}" : body);
                }

                var auth = JsonSerializer.Deserialize<AuthResponseDto>(body, _jsonOptions); // deserialize to auth response dto

                if (auth == null || string.IsNullOrWhiteSpace(auth.token)) return (null, "Login succeeded but token was missing.");

                await SecureStorage.SetAsync(TokenKey, auth.token); // store the token
                await SecureStorage.SetAsync(UserKey, JsonSerializer.Serialize(auth.user)); // store the user info

                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.token); // set the authorization header for future requests

                return (auth, null);
            }
            catch (Exception ex)
            {
                return (null, ex.ToString());
            }
        }

        public void Logout()
        {
            SecureStorage.Remove(TokenKey); // delete token
            SecureStorage.Remove(UserKey); // delete user info
            _httpClient.DefaultRequestHeaders.Authorization = null; // clear auth header
        }

        public async Task<string?> GetTokenAsync()
            => await SecureStorage.GetAsync(TokenKey);

        public async Task<UserDto?> GetSavedUserAsync()
        {
            var json = await SecureStorage.GetAsync(UserKey);
            if (string.IsNullOrWhiteSpace(json)) return null;
            return JsonSerializer.Deserialize<UserDto>(json, _jsonOptions); // deserialize to user dto
        }
    }
}