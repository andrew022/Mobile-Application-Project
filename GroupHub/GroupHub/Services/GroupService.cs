using AppProject;
using GroupHub.DTOs;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using static System.Net.Mime.MediaTypeNames;

namespace GroupHub.Services
{
    public class GroupService
    {
        private readonly HttpClient _httpClient; // inject http client for api calls
        private static readonly JsonSerializerOptions _jsonOptions =
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }; // json serializer options

        public GroupService()
        {
            _httpClient = new HttpClient(); // intialize http client
            {
                _httpClient.BaseAddress = new Uri(ApiConfig.BaseUrl + "/"); // set the base address for the api
            }
            ;
        }

        public async Task<(GroupDto? group, string? error)> CreateGroupAsync(GroupDto dto)
        {
            try
            {
                var request = await _httpClient.PostAsJsonAsync("api/group/create", dto);
                var text = await request.Content.ReadAsStringAsync();

                if (!request.IsSuccessStatusCode) return (null, text);
                var group = JsonSerializer.Deserialize<GroupDto>(text, _jsonOptions);
                return (group, null);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                return (null, ex.ToString());
            }
        }
        public async Task<(GroupDto? group, string? error)> JoinGroupAsync(int id)
        {
            try
            {
                var token = await SecureStorage.GetAsync("auth_token");
                if (string.IsNullOrWhiteSpace(token)) return (null, "No auth token found");

                _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

                var request = await _httpClient.PostAsync($"api/group/{id}/join", null);
                var text = await request.Content.ReadAsStringAsync();

                if (!request.IsSuccessStatusCode) return (null, text);
                var group = JsonSerializer.Deserialize<GroupDto>(text, _jsonOptions);
                return (group, null);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                return (null, ex.ToString());
            }
        }
        public async Task<(GroupDto? group, string? error)> UpdateGroupAsync(int id, UpdateGroupDto dto)
        {
            try
            {
                var token = await SecureStorage.GetAsync("auth_token");
                if (string.IsNullOrWhiteSpace(token)) return (null, "No auth token found");

                _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

                var request = await _httpClient.PutAsJsonAsync($"api/group/{id}/update", dto);
                var text = await request.Content.ReadAsStringAsync();

                if (!request.IsSuccessStatusCode) return (null, text);
                var group = JsonSerializer.Deserialize<GroupDto>(text, _jsonOptions);
                return (group, null);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                return (null, ex.ToString());
            }
        }
        public async Task<List<GroupDto>> GetGroupsAsync()
        {
            var response = await _httpClient.GetAsync("api/group"); // send get requests for groups
            var body = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode) throw new Exception($"{(int)response.StatusCode}: {body}");
            return JsonSerializer.Deserialize<List<GroupDto>>(body, _jsonOptions) ?? new List<GroupDto>(); // deserialize the response body to list of group dto
        }
        public async Task<List<GroupMembersDto>> GetGroupMembersAsync(int id)
        {
            var response = await _httpClient.GetAsync($"api/group/{id}/members");
            var body = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode) throw new Exception($"{(int)response.StatusCode}: {body}");
            return JsonSerializer.Deserialize<List<GroupMembersDto>>(body, _jsonOptions) ?? new List<GroupMembersDto>();
        }

    }
}
