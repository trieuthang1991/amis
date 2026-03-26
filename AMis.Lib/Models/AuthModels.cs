using Newtonsoft.Json;
using System;

namespace AMis.Lib.Models
{
    /// <summary>
    /// Request body gọi API lấy token
    /// </summary>
    public class AuthRequest
    {
        [JsonProperty("app_id")]
        public string AppId { get; set; }

        [JsonProperty("access_code")]
        public string AccessCode { get; set; }

        [JsonProperty("org_company_code")]
        public string OrgCompanyCode { get; set; }
    }

    /// <summary>
    /// Thông tin token trả về từ API xác thực
    /// </summary>
    public class TokenInfo
    {
        [JsonProperty("access_token")]
        public string AccessToken { get; set; }

        [JsonProperty("expired_time")]
        public DateTime? ExpiredTime { get; set; }

        [JsonProperty("org_id")]
        public string OrgId { get; set; }

        [JsonProperty("branch_id")]
        public string BranchId { get; set; }
    }
}
