using CVEBoard_UI.Models.DTO;
using CVEBoard_UI.Models.Responses;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace CVEBoard_UI.Services.Api
{
    public partial class ApiService
    {
        public async Task<ApiResponse<ProjectResponse>> CreateProjectAsync(ProjectRequest request)
        {
            using var message = new HttpRequestMessage(HttpMethod.Post, $"{BaseAddress}/projects")
            {
                Content = JsonContent.Create(request, options: _defaultJsonSerializerOptions)
            };
            return await SendAsync<ProjectResponse>(message);
        }

        public async Task<ApiResponse<List<ListProjectResponse>>> ListProjectsAsync()
        {
            using var message = new HttpRequestMessage(HttpMethod.Get, $"{BaseAddress}/projects");
            return await SendAsync<List<ListProjectResponse>>(message);
        }

        public async Task<ApiResponse<ProjectResponse>> UpdateProject(Guid projectId, ProjectRequest request)
        {
            using var message = new HttpRequestMessage(HttpMethod.Put, $"{BaseAddress}/projects/{projectId}")
            {
                Content = JsonContent.Create(request, options: _defaultJsonSerializerOptions)
            };
            return await SendAsync<ProjectResponse>(message);
        }

        public async Task<ApiResponse<ProjectResponse>> GetProjectAsync(Guid projectId)
        {
            using var message = new HttpRequestMessage(HttpMethod.Get, $"{BaseAddress}/projects/{projectId}");
            return await SendAsync<ProjectResponse>(message);
        }

        public async Task<ApiResponse<List<ComponentResponse>>> ListProjectDependenciesAsync()
        {
            using var message = new HttpRequestMessage(HttpMethod.Get, $"{BaseAddress}/projects/dependencies");
            return await SendAsync<List<ComponentResponse>>(message);
        }

        public async Task<ApiResponse<DependencyResponse>> AddProjectDependencyAsync(Guid projectId, ProjectDependencyRequest request)
        {
            using var message = new HttpRequestMessage(HttpMethod.Post, $"{BaseAddress}/projects/{projectId}/dependencies")
            {
                Content = JsonContent.Create(request, options: _defaultJsonSerializerOptions)
            };
            return await SendAsync<DependencyResponse>(message);
        }

        public async Task<ApiResponse<DependencyResponse>> UpdateProjectDependencyAsync(Guid projectId, ProjectDependencyRequest request)
        {
            using var message = new HttpRequestMessage(HttpMethod.Put, $"{BaseAddress}/projects/{projectId}/dependencies")
            {
                Content = JsonContent.Create(request, options: _defaultJsonSerializerOptions)
            };
            return await SendAsync<DependencyResponse>(message);
        }

        public async Task<ApiResponse<object>> RemoveProjectDependencyAsync(Guid projectId, long dependencyId)
        {
            using var message = new HttpRequestMessage(HttpMethod.Delete, $"{BaseAddress}/projects/{projectId}/dependencies/{dependencyId}");
            return await SendAsync<object>(message);
        }

        public async Task<ApiResponse<object>> DeleteProjectAsync(Guid projectId)
        {
            using var message = new HttpRequestMessage(HttpMethod.Delete, $"{BaseAddress}/projects/{projectId}");
            return await SendAsync<object>(message);
        }
    }
}
