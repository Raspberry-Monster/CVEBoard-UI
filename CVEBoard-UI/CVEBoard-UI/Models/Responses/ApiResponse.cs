using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace CVEBoard_UI.Models.Responses
{
    public class ApiResponse<T> where T : class, new()
    {
        [JsonPropertyName("success")]
        public bool IsSuccess { get; set; }
        [JsonPropertyName("data")]
        public T? Data { get; set; }
        [JsonPropertyName("failure_reason")]
        public string? FailureReason { get; set; }
    }
}
