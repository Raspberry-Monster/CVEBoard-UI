using CVEBoard_UI.Models.DTO;
using CVEBoard_UI.Models.Responses;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace CVEBoard_UI.Services.Api
{
    public partial class ApiService
    {
        public async Task<ApiResponse<ComponentResponse>> CreateDependencyAsync(DependencyRequest request)
        {
            using var message = new HttpRequestMessage(HttpMethod.Post, $"{BaseAddress}/dependencies")
            {
                Content = JsonContent.Create(request, options: _defaultJsonSerializerOptions)
            };
            return await SendAsync<ComponentResponse>(message);
        }

        public async Task<ApiResponse<List<ComponentResponse>>> ListDependenciesAsync()
        {
            using var message = new HttpRequestMessage(HttpMethod.Get, $"{BaseAddress}/dependencies");
            return await SendAsync<List<ComponentResponse>>(message);
        }

        public async Task<ApiResponse<object>> DeleteDependencyAsync(long dependencyId)
        {
            using var message = new HttpRequestMessage(HttpMethod.Delete, $"{BaseAddress}/dependencies/{dependencyId}");
            return await SendAsync<object>(message);
        }
    }
}
