using AMis.Lib.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace AMis.Lib
{
    /// <summary>
    /// Client chính để gọi MISA AMIS Open API.
    /// Tự động quản lý token, refresh khi hết hạn.
    /// </summary>
    public class AmisApiClient : IDisposable
    {
        private readonly HttpClient _httpClient;
        private readonly AmisConfig _config;
        private TokenInfo _tokenInfo;
        private DateTime? _tokenExpiry;

        public AmisApiClient(AmisConfig config)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(config.BaseUrl.TrimEnd('/')),
                Timeout = TimeSpan.FromSeconds(30)
            };
        }

        #region Authentication

        /// <summary>
        /// Xác thực và lấy access_token.
        /// Token có hiệu lực 12 giờ.
        /// </summary>
        public async Task<AmisResponse<List<TokenInfo>>> AuthenticateAsync()
        {
            var request = new AuthRequest
            {
                AppId = _config.AppId,
                AccessCode = _config.AccessCode,
                OrgCompanyCode = _config.OrgCompanyCode
            };

            var result = await PostAsync<List<TokenInfo>>("/api/oauth/actopen/connect", request, requireAuth: false);

            if (result.Success && result.Data != null && result.Data.Count > 0)
            {
                _tokenInfo = result.Data[0];
                _tokenExpiry = _tokenInfo.ExpiredTime ?? DateTime.Now.AddHours(11);
            }

            return result;
        }

        /// <summary>
        /// Kiểm tra token còn hiệu lực không, nếu hết thì tự động refresh
        /// </summary>
        private async Task EnsureAuthenticatedAsync()
        {
            if (_tokenInfo == null || _tokenExpiry == null || DateTime.Now >= _tokenExpiry.Value.AddMinutes(-5))
            {
                var result = await AuthenticateAsync();
                if (!result.Success)
                {
                    throw new AmisApiException(result.ErrorCode, result.ErrorMessage);
                }
            }
        }

        /// <summary>
        /// Lấy token hiện tại (null nếu chưa xác thực)
        /// </summary>
        public TokenInfo CurrentToken => _tokenInfo;

        /// <summary>
        /// Kiểm tra đã xác thực và token còn hiệu lực
        /// </summary>
        public bool IsAuthenticated => _tokenInfo != null && _tokenExpiry != null && DateTime.Now < _tokenExpiry.Value;

        #endregion

        #region Dictionary API

        /// <summary>
        /// Lấy danh sách đối tượng (khách hàng, NCC, nhân viên)
        /// </summary>
        public async Task<AmisResponse<List<AccountObject>>> GetAccountObjectsAsync(int skip = 0, int take = 100, string lastSyncTime = null)
        {
            return await GetDictionaryAsync<List<AccountObject>>(DictionaryType.AccountObject, skip, take, lastSyncTime);
        }

        /// <summary>
        /// Lấy danh sách đơn vị tổ chức
        /// </summary>
        public async Task<AmisResponse<List<OrganizationUnit>>> GetOrganizationUnitsAsync(int skip = 0, int take = 100, string lastSyncTime = null)
        {
            return await GetDictionaryAsync<List<OrganizationUnit>>(DictionaryType.OrganizationUnit, skip, take, lastSyncTime);
        }

        /// <summary>
        /// Lấy danh mục theo loại
        /// </summary>
        public async Task<AmisResponse<T>> GetDictionaryAsync<T>(DictionaryType dataType, int skip = 0, int take = 100, string lastSyncTime = null)
        {
            await EnsureAuthenticatedAsync();

            var request = new GetDictionaryRequest
            {
                DataType = (int)dataType,
                Skip = skip,
                Take = take,
                AppId = _config.AppId,
                LastSyncTime = lastSyncTime
            };

            return await PostAsync<T>("/apir/sync/actopen/get_dictionary", request);
        }

        /// <summary>
        /// Lưu/cập nhật đối tượng vào danh mục
        /// </summary>
        public async Task<AmisResponse<object>> SaveDictionaryAsync(SaveDictionaryRequest request)
        {
            await EnsureAuthenticatedAsync();
            return await PostAsync<object>("/apir/sync/actopen/save_dictionary", request);
        }

        #endregion

        #region Voucher API

        /// <summary>
        /// Tạo yêu cầu sinh chứng từ kế toán
        /// </summary>
        public async Task<AmisResponse<object>> SaveVoucherAsync(SaveVoucherRequest request)
        {
            await EnsureAuthenticatedAsync();
            return await PostAsync<object>("/api/sync/actopen/save", request);
        }

        #endregion

        #region HTTP Helper

        /// <summary>
        /// Gọi POST đến API AMIS
        /// </summary>
        private async Task<AmisResponse<T>> PostAsync<T>(string endpoint, object body, bool requireAuth = true)
        {
            var json = JsonConvert.SerializeObject(body, new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore,
                DateFormatString = "yyyy-MM-ddTHH:mm:ss"
            });

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var request = new HttpRequestMessage(HttpMethod.Post, endpoint)
            {
                Content = content
            };

            if (requireAuth && _tokenInfo != null)
            {
                request.Headers.Add("X-MISA-AccessToken", _tokenInfo.AccessToken);
            }

            var response = await _httpClient.SendAsync(request);
            var responseJson = await response.Content.ReadAsStringAsync();

            // Lưu raw response để debug
            LastRequestJson = json;
            LastResponseJson = responseJson;
            LastStatusCode = (int)response.StatusCode;

            if (!response.IsSuccessStatusCode)
            {
                return new AmisResponse<T>
                {
                    Success = false,
                    ErrorCode = "HttpError",
                    ErrorMessage = $"HTTP {(int)response.StatusCode}: {response.ReasonPhrase}"
                };
            }

            try
            {
                return JsonConvert.DeserializeObject<AmisResponse<T>>(responseJson);
            }
            catch (JsonException ex)
            {
                return new AmisResponse<T>
                {
                    Success = false,
                    ErrorCode = "JsonParseError",
                    ErrorMessage = $"Lỗi parse JSON: {ex.Message}"
                };
            }
        }

        /// <summary>JSON request gần nhất (để debug)</summary>
        public string LastRequestJson { get; private set; }

        /// <summary>JSON response gần nhất (để debug)</summary>
        public string LastResponseJson { get; private set; }

        /// <summary>HTTP status code gần nhất</summary>
        public int LastStatusCode { get; private set; }

        #endregion

        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }

    /// <summary>
    /// Exception khi gọi AMIS API thất bại
    /// </summary>
    public class AmisApiException : Exception
    {
        public string ErrorCode { get; }

        public AmisApiException(string errorCode, string message)
            : base(message ?? $"AMIS API Error: {errorCode}")
        {
            ErrorCode = errorCode;
        }
    }
}
