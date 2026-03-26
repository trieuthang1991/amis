using AMis.Lib;
using AMis.Lib.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Web.UI;

namespace AMis.Web.Pages
{
    public partial class Config : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadConfig();
            }
        }

        private void LoadConfig()
        {
            var config = AmisConfig.FromAppSettings();
            txtBaseUrl.Text = config.BaseUrl;
            txtAppId.Text = config.AppId;
            txtAccessCode.Text = config.AccessCode;
            txtOrgCompanyCode.Text = config.OrgCompanyCode;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                var config = new AmisConfig
                {
                    BaseUrl = txtBaseUrl.Text.Trim(),
                    AppId = txtAppId.Text.Trim(),
                    AccessCode = txtAccessCode.Text.Trim(),
                    OrgCompanyCode = txtOrgCompanyCode.Text.Trim()
                };

                config.SaveToAppSettings();
                ShowMessage("Luu cau hinh thanh cong!", true);
            }
            catch (Exception ex)
            {
                ShowMessage("Loi khi luu: " + ex.Message, false);
            }
        }

        protected void btnTest_Click(object sender, EventArgs e)
        {
            RegisterAsyncTask(new PageAsyncTask(async () =>
            {
                var config = new AmisConfig
                {
                    BaseUrl = txtBaseUrl.Text.Trim(),
                    AppId = txtAppId.Text.Trim(),
                    AccessCode = txtAccessCode.Text.Trim(),
                    OrgCompanyCode = txtOrgCompanyCode.Text.Trim()
                };

                if (!config.IsValid())
                {
                    ShowMessage("Vui long nhap day du App ID, Access Code va Org Company Code.", false);
                    return;
                }

                pnlTestResult.Visible = true;

                using (var client = new AmisApiClient(config))
                {
                    try
                    {
                        var result = await client.AuthenticateAsync();

                        litResponseJson.Text = Server.HtmlEncode(
                            JsonConvert.SerializeObject(
                                JsonConvert.DeserializeObject(client.LastResponseJson),
                                Formatting.Indented));

                        if (result.Success && result.Data != null && result.Data.Count > 0)
                        {
                            var token = result.Data[0];
                            litStatus.Text = "<span class='status-dot green'></span> Ket noi thanh cong!";
                            litToken.Text = "Co hieu luc";

                            pnlTokenDetails.Visible = true;
                            litAccessToken.Text = (token.AccessToken != null && token.AccessToken.Length > 20)
                                ? token.AccessToken.Substring(0, 20) + "..."
                                : token.AccessToken;
                            litExpiry.Text = token.ExpiredTime?.ToString("dd/MM/yyyy HH:mm:ss") ?? "N/A";
                            litOrgId.Text = token.OrgId ?? "N/A";
                            litBranchId.Text = token.BranchId ?? "N/A";

                            ShowMessage("Ket noi AMIS API thanh cong!", true);
                        }
                        else
                        {
                            litStatus.Text = "<span class='status-dot red'></span> That bai";
                            litToken.Text = "Khong lay duoc";
                            pnlTokenDetails.Visible = false;
                            ShowMessage($"Loi: [{result.ErrorCode}] {result.ErrorMessage}", false);
                        }
                    }
                    catch (Exception ex)
                    {
                        litStatus.Text = "<span class='status-dot red'></span> Loi ket noi";
                        litToken.Text = "N/A";
                        litResponseJson.Text = Server.HtmlEncode(client.LastResponseJson ?? ex.Message);
                        ShowMessage("Loi: " + ex.Message, false);
                    }
                }
            }));
        }

        private void ShowMessage(string message, bool isSuccess)
        {
            pnlMessage.Visible = true;
            divAlert.Attributes["class"] = isSuccess ? "alert alert-success" : "alert alert-error";
            litMessage.Text = message;
        }
    }
}
