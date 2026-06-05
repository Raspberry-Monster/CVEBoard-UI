using CVEBoard_UI.Models.DTO;
using CVEBoard_UI.Models.Responses;
using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace CVEBoard_UI.Services.Api
{
    public partial class ApiService
    {
        public bool HasLogined { get; private set; } = false;
        public async Task<ApiResponse<UserResponse>> RegisterAsync(UserRegisterRequest request)
        {
            using var message = new HttpRequestMessage(HttpMethod.Post, $"{BaseAddress}/user/register")
            {
                Content = JsonContent.Create(request, options: _defaultJsonSerializerOptions)
            };
            return await SendAsync<UserResponse>(message);
        }

        public async Task<ApiResponse<UserResponse>> LoginAsync(UserLoginRequest request)
        {
            using var message = new HttpRequestMessage(HttpMethod.Post, $"{BaseAddress}/user/login")
            {
                Content = JsonContent.Create(request, options: _defaultJsonSerializerOptions)
            };
            var result = await SendAsync<UserResponse>(message);
            if (result.IsSuccess)
            {
                HasLogined = true;
            }
            return result;
        }

        public async Task<ApiResponse<UserResponse>> GetCurrentUserAsync()
        {
            using var message = new HttpRequestMessage(HttpMethod.Get, $"{BaseAddress}/user/me");
            return await SendAsync<UserResponse>(message);
        }

        public async Task<ApiResponse<UserResponse>> UpdateCurrentUserAsync(UpdateUserInfoRequest request)
        {
            using var message = new HttpRequestMessage(HttpMethod.Put, $"{BaseAddress}/user/me")
            {
                Content = JsonContent.Create(request, options: _defaultJsonSerializerOptions)
            };
            return await SendAsync<UserResponse>(message);
        }

        public async Task<ApiResponse<object>> ChangePasswordAsync(ChangePasswordRequest request)
        {
            using var message = new HttpRequestMessage(HttpMethod.Put, $"{BaseAddress}/user/password")
            {
                Content = JsonContent.Create(request, options: _defaultJsonSerializerOptions)
            };
            return await SendAsync<object>(message);
        }
    }
}
