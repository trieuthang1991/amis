using System.Configuration;

namespace AMis.Lib
{
    /// <summary>
    /// Cấu hình kết nối AMIS API
    /// </summary>
    public class AmisConfig
    {
        public string BaseUrl { get; set; } = "https://actapp.misa.vn";
        public string AppId { get; set; }
        public string AccessCode { get; set; }
        public string OrgCompanyCode { get; set; }

        /// <summary>
        /// Đọc cấu hình từ AppSettings trong Web.config
        /// </summary>
        public static AmisConfig FromAppSettings()
        {
            return new AmisConfig
            {
                BaseUrl = ConfigurationManager.AppSettings["AMis:BaseUrl"] ?? "https://actapp.misa.vn",
                AppId = ConfigurationManager.AppSettings["AMis:AppId"] ?? "",
                AccessCode = ConfigurationManager.AppSettings["AMis:AccessCode"] ?? "",
                OrgCompanyCode = ConfigurationManager.AppSettings["AMis:OrgCompanyCode"] ?? ""
            };
        }

        /// <summary>
        /// Lưu cấu hình vào AppSettings trong Web.config
        /// </summary>
        public void SaveToAppSettings()
        {
            var config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

            // Trong WebForms, dùng WebConfigurationManager
            var webConfig = System.Web.Configuration.WebConfigurationManager.OpenWebConfiguration("~");

            SetAppSetting(webConfig, "AMis:BaseUrl", BaseUrl);
            SetAppSetting(webConfig, "AMis:AppId", AppId);
            SetAppSetting(webConfig, "AMis:AccessCode", AccessCode);
            SetAppSetting(webConfig, "AMis:OrgCompanyCode", OrgCompanyCode);

            webConfig.Save(ConfigurationSaveMode.Modified);
            ConfigurationManager.RefreshSection("appSettings");
        }

        private static void SetAppSetting(System.Configuration.Configuration config, string key, string value)
        {
            if (config.AppSettings.Settings[key] == null)
                config.AppSettings.Settings.Add(key, value ?? "");
            else
                config.AppSettings.Settings[key].Value = value ?? "";
        }

        public bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(AppId)
                && !string.IsNullOrWhiteSpace(AccessCode)
                && !string.IsNullOrWhiteSpace(OrgCompanyCode);
        }
    }
}
