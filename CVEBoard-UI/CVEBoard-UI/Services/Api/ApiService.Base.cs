using CVEBoard_UI.Models.Responses;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CVEBoard_UI.Services.Api
{
    public partial class ApiService
    {
        private HttpClient _httpClient = new();
        private JsonSerializerOptions _defaultJsonSerializerOptions = new(JsonSerializerOptions.Web);
        public string BaseAddress { get; set; } = string.Empty;
        public ApiService()
        {
            _defaultJsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        }
        protected async Task<ApiResponse<T>> SendAsync<T>(HttpRequestMessage message) where T : class, new()
        {
            try
            {
                using var responseMessage = await _httpClient.SendAsync(message);
                var content = await responseMessage.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<ApiResponse<T>>(content, _defaultJsonSerializerOptions);
                if (result is null)
                {
                    return new ApiResponse<T>
                    {
                        IsSuccess = false,
                        FailureReason = "Failed To Deserialize Response."
                    };
                }
                return result;
            }
            catch(Exception e)
            {
                return new ApiResponse<T>
                {
                    IsSuccess = false,
                    FailureReason = e.Message
                };
            }
        }
        public void Logout()
        {
            BaseAddress = string.Empty;
            HasLogined = false;
            _httpClient?.Dispose();
            _httpClient = new HttpClient();
        }
    }
}
