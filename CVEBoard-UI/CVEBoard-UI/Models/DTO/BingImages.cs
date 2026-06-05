using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace CVEBoard_UI.Models.DTO
{
    public class BingImages()
    {
        [JsonPropertyName("images")]
        public List<BingImage>? Images { get; set; }
    }
    public class BingImage()
    {
        [JsonPropertyName("url")]
        public string? Url { get; set; }

        public string FullUrl => $"https://www.bing.com{Url}";
    }
}
