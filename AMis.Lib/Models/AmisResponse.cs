using Newtonsoft.Json;

namespace AMis.Lib.Models
{
    /// <summary>
    /// Response chung từ tất cả API AMIS
    /// </summary>
    public class AmisResponse<T>
    {
        [JsonProperty("Success")]
        public bool Success { get; set; }

        [JsonProperty("ErrorCode")]
        public string ErrorCode { get; set; }

        [JsonProperty("ErrorMessage")]
        public string ErrorMessage { get; set; }

        [JsonProperty("Data")]
        public T Data { get; set; }
    }

    public class AmisResponse : AmisResponse<object>
    {
    }
}
