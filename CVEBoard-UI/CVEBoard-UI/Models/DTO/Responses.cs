using CVEBoard_UI.Models.Enums;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json.Serialization;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CVEBoard_UI.Models.DTO
{
    public class AffectedVersionResponse
    {
        [JsonPropertyName("componentId")]
        public long ComponentId { get; set; }
        [JsonPropertyName("name")]
        public string? Name { get; set; }
        [JsonPropertyName("versionExpression")]
        public string? VersionExpression { get; set; }
    }
    public class ComponentResponse
    {
        [JsonPropertyName("id")]
        public long Id { get; set; }
        [JsonPropertyName("name")]
        public string? Name { get; set; }
        [JsonPropertyName("description")]
        public string? Description { get; set; }
    }
    public class DependencyResponse
    {
        [JsonPropertyName("id")]
        public long Id { get; set; }
        [JsonPropertyName("componentId")]
        public long ComponentId { get; set; }
        [JsonPropertyName("name")]
        public string? Name { get; set; }
        [JsonPropertyName("version")]
        public string? Version { get; set; }
    }
    public class ListProjectResponse
    {
        [JsonPropertyName("id")]
        public Guid Id { get; set; }
        [JsonPropertyName("name")]
        public string? Name { get; set; }
        [JsonPropertyName("description")]
        public string? Description { get; set; }
        [JsonPropertyName("createdAt")]
        public DateTime CreatedAt { get; set; }
    }
    public class ProjectResponse
    {
        [JsonPropertyName("id")]
        public Guid Id { get; set; }
        [JsonPropertyName("name")]
        public string? Name { get; set; }
        [JsonPropertyName("description")]
        public string? Description { get; set; }
        [JsonPropertyName("createdAt")]
        public DateTime CreatedAt { get; set; }
        [JsonPropertyName("dependencies")]
        public List<DependencyResponse>? Dependencies { get; set; }
    }
    public class UserResponse
    {
        [JsonPropertyName("id")]
        public Guid Id { get; set; }
        [JsonPropertyName("userName")]
        public string? UserName { get; set; }
        [JsonPropertyName("nickName")]
        public string? NickName { get; set; }
        [JsonPropertyName("permission")]
        public Permissions Permission { get; set; }
        [JsonPropertyName("registerDate")]
        public DateTime RegisterDate { get; set; }
        [JsonPropertyName("lastLoginDate")]

        public DateTime? LastLoginDate { get; set; }
    }
    public class VulnerabilityResponse
    {
        [JsonPropertyName("id")]
        public Guid Id { get; set; }
        [JsonPropertyName("componentId")]
        public long ComponentId { get; set; }
        [JsonPropertyName("componentName")]
        public string? ComponentName { get; set; }
        [JsonPropertyName("cveId")]
        public string? CVEId { get; set; }
        [JsonPropertyName("title")]
        public string? Title { get; set; }
        [JsonPropertyName("description")]
        public string? Description { get; set; }
        [JsonPropertyName("severity")]
        public string? Severity { get; set; }
        [JsonPropertyName("createdAt")]
        public DateTime CreatedAt { get; set; }
        [JsonPropertyName("affectedVersions")]
        public List<AffectedVersionResponse>? AffectedVersions { get; set; }
    }
    public class ListVulnerabilityResponse
    {
        [JsonPropertyName("id")]
        public Guid Id { get; set; }
        [JsonPropertyName("cveId")]
        public string? CVEId { get; set; }
        [JsonPropertyName("title")]
        public string? Title { get; set; }
        [JsonPropertyName("description")]
        public string? Description { get; set; }
        [JsonPropertyName("severity")]
        public string? Severity { get; set; }
        [JsonPropertyName("createdAt")]
        public DateTime CreatedAt { get; set; }
    }
}
