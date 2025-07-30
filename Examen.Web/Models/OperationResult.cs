using System.Text.Json.Serialization;

namespace Examen.Web.Models
{
    public class OperationResult
    {
        [JsonPropertyName("isSuccess")]
        public bool success { get; set; }

        [JsonPropertyName("message")]
        public string message { get; set; }

        [JsonPropertyName("data")]
        public dynamic data { get; set; }
    }
}
