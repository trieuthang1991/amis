using AMis.Lib;
using AMis.Lib.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Web.UI;

namespace AMis.Web.Pages
{
    public partial class TestApi : Page
    {
        private AmisApiClient CreateClient()
        {
            var config = AmisConfig.FromAppSettings();
            if (!config.IsValid())
                throw new Exception("Chua cau hinh AMIS API. Vui long vao trang Cau hinh truoc.");
            return new AmisApiClient(config);
        }

        private string FormatJson(string json)
        {
            if (string.IsNullOrEmpty(json)) return "(trong)";
            try
            {
                var obj = JsonConvert.DeserializeObject(json);
                return Server.HtmlEncode(JsonConvert.SerializeObject(obj, Formatting.Indented));
            }
            catch
            {
                return Server.HtmlEncode(json);
            }
        }

        private void ShowMessage(string msg, bool success)
        {
            pnlMessage.Visible = true;
            divAlert.Attributes["class"] = success ? "alert alert-success" : "alert alert-error";
            litMessage.Text = msg;
        }

        #region 1. Authentication

        protected void btnAuth_Click(object sender, EventArgs e)
        {
            RegisterAsyncTask(new PageAsyncTask(async () =>
            {
                try
                {
                    using (var client = CreateClient())
                    {
                        var result = await client.AuthenticateAsync();
                        pnlAuthResult.Visible = true;
                        litAuthJson.Text = FormatJson(client.LastResponseJson);

                        if (result.Success)
                        {
                            divAuthStatus.Attributes["class"] = "alert alert-success";
                            litAuthStatus.Text = "<span class='status-dot green'></span> Xac thuc thanh cong! Token da duoc luu.";
                        }
                        else
                        {
                            divAuthStatus.Attributes["class"] = "alert alert-error";
                            litAuthStatus.Text = $"<span class='status-dot red'></span> That bai: [{result.ErrorCode}] {result.ErrorMessage}";
                        }
                    }
                }
                catch (Exception ex)
                {
                    ShowMessage("Loi: " + ex.Message, false);
                }
            }));
        }

        #endregion

        #region 2. Get Account Objects

        protected void btnGetAccounts_Click(object sender, EventArgs e)
        {
            RegisterAsyncTask(new PageAsyncTask(async () =>
            {
                try
                {
                    using (var client = CreateClient())
                    {
                        int skip = int.TryParse(txtAccSkip.Text, out int s) ? s : 0;
                        int take = int.TryParse(txtAccTake.Text, out int t) ? t : 20;
                        string syncTime = string.IsNullOrWhiteSpace(txtAccSyncTime.Text) ? null : txtAccSyncTime.Text.Trim();

                        var result = await client.GetAccountObjectsAsync(skip, take, syncTime);
                        pnlAccountResult.Visible = true;
                        litAccountJson.Text = FormatJson(client.LastResponseJson);

                        if (result.Success && result.Data != null)
                        {
                            litAccountCount.Text = $"<div class='alert alert-success'>Tim thay <strong>{result.Data.Count}</strong> doi tuong</div>";
                            gvAccounts.DataSource = result.Data;
                            gvAccounts.DataBind();
                        }
                        else
                        {
                            litAccountCount.Text = $"<div class='alert alert-error'>Loi: [{result.ErrorCode}] {result.ErrorMessage}</div>";
                        }
                    }
                }
                catch (Exception ex)
                {
                    ShowMessage("Loi: " + ex.Message, false);
                }
            }));
        }

        #endregion

        #region 3. Get Organization Units

        protected void btnGetOrgs_Click(object sender, EventArgs e)
        {
            RegisterAsyncTask(new PageAsyncTask(async () =>
            {
                try
                {
                    using (var client = CreateClient())
                    {
                        int skip = int.TryParse(txtOrgSkip.Text, out int s) ? s : 0;
                        int take = int.TryParse(txtOrgTake.Text, out int t) ? t : 20;

                        var result = await client.GetOrganizationUnitsAsync(skip, take);
                        pnlOrgResult.Visible = true;
                        litOrgJson.Text = FormatJson(client.LastResponseJson);

                        if (result.Success && result.Data != null)
                        {
                            litOrgCount.Text = $"<div class='alert alert-success'>Tim thay <strong>{result.Data.Count}</strong> don vi</div>";
                            gvOrgs.DataSource = result.Data;
                            gvOrgs.DataBind();
                        }
                        else
                        {
                            litOrgCount.Text = $"<div class='alert alert-error'>Loi: [{result.ErrorCode}] {result.ErrorMessage}</div>";
                        }
                    }
                }
                catch (Exception ex)
                {
                    ShowMessage("Loi: " + ex.Message, false);
                }
            }));
        }

        #endregion

        #region 4. Save Dictionary

        protected void btnSaveDict_Click(object sender, EventArgs e)
        {
            RegisterAsyncTask(new PageAsyncTask(async () =>
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(txtNewCode.Text) || string.IsNullOrWhiteSpace(txtNewName.Text))
                    {
                        ShowMessage("Vui long nhap Ma va Ten doi tuong.", false);
                        return;
                    }

                    var config = AmisConfig.FromAppSettings();
                    using (var client = CreateClient())
                    {
                        var request = new SaveDictionaryRequest
                        {
                            DataType = (int)DictionaryType.AccountObject,
                            AppId = config.AppId,
                            Data = new List<AccountObject>
                            {
                                new AccountObject
                                {
                                    AccountObjectCode = txtNewCode.Text.Trim(),
                                    AccountObjectName = txtNewName.Text.Trim(),
                                    AccountObjectType = int.Parse(ddlObjectType.SelectedValue),
                                    IsCustomer = chkCustomer.Checked,
                                    IsVendor = chkVendor.Checked,
                                    IsEmployee = chkEmployee.Checked,
                                    Email = txtNewEmail.Text.Trim(),
                                    Tel = txtNewTel.Text.Trim()
                                }
                            }
                        };

                        var result = await client.SaveDictionaryAsync(request);
                        pnlSaveDictResult.Visible = true;
                        litSaveDictJson.Text = FormatJson(client.LastResponseJson);

                        if (result.Success)
                        {
                            divSaveDictStatus.Attributes["class"] = "alert alert-success";
                            litSaveDictStatus.Text = "Luu doi tuong thanh cong!";
                        }
                        else
                        {
                            divSaveDictStatus.Attributes["class"] = "alert alert-error";
                            litSaveDictStatus.Text = $"Loi: [{result.ErrorCode}] {result.ErrorMessage}";
                        }
                    }
                }
                catch (Exception ex)
                {
                    ShowMessage("Loi: " + ex.Message, false);
                }
            }));
        }

        #endregion

        #region 5. Save Voucher

        protected void btnSaveVoucher_Click(object sender, EventArgs e)
        {
            RegisterAsyncTask(new PageAsyncTask(async () =>
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(txtVoucherNo.Text) ||
                        string.IsNullOrWhiteSpace(txtDebitAcc.Text) ||
                        string.IsNullOrWhiteSpace(txtCreditAcc.Text) ||
                        string.IsNullOrWhiteSpace(txtAmount.Text))
                    {
                        ShowMessage("Vui long nhap day du thong tin chung tu.", false);
                        return;
                    }

                    var config = AmisConfig.FromAppSettings();
                    using (var client = CreateClient())
                    {
                        await client.AuthenticateAsync();

                        DateTime voucherDate;
                        if (!DateTime.TryParse(txtVoucherDate.Text, out voucherDate))
                            voucherDate = DateTime.Today;

                        decimal amount;
                        if (!decimal.TryParse(txtAmount.Text, out amount))
                        {
                            ShowMessage("So tien khong hop le.", false);
                            return;
                        }

                        var request = new SaveVoucherRequest
                        {
                            AppId = config.AppId,
                            BranchId = client.CurrentToken?.BranchId,
                            Data = new VoucherData
                            {
                                RefNo = txtVoucherNo.Text.Trim(),
                                RefDate = voucherDate,
                                PostedDate = voucherDate,
                                TotalAmount = amount,
                                Description = txtVoucherDesc.Text.Trim(),
                                JournalMemo = txtVoucherDesc.Text.Trim(),
                                CurrencyId = "VND",
                                ExchangeRate = 1,
                                RefDetail = new List<VoucherDetail>
                                {
                                    new VoucherDetail
                                    {
                                        Description = txtVoucherDesc.Text.Trim(),
                                        DebitAccount = txtDebitAcc.Text.Trim(),
                                        CreditAccount = txtCreditAcc.Text.Trim(),
                                        Amount = amount,
                                        SortOrder = 0
                                    }
                                }
                            }
                        };

                        var result = await client.SaveVoucherAsync(request);
                        pnlVoucherResult.Visible = true;
                        litVoucherReqJson.Text = FormatJson(client.LastRequestJson);
                        litVoucherResJson.Text = FormatJson(client.LastResponseJson);

                        if (result.Success)
                        {
                            divVoucherStatus.Attributes["class"] = "alert alert-success";
                            litVoucherStatus.Text = "Tao yeu cau chung tu thanh cong! Kiem tra tren AMIS Ke toan.";
                        }
                        else
                        {
                            divVoucherStatus.Attributes["class"] = "alert alert-error";
                            litVoucherStatus.Text = $"Loi: [{result.ErrorCode}] {result.ErrorMessage}";
                        }
                    }
                }
                catch (Exception ex)
                {
                    ShowMessage("Loi: " + ex.Message, false);
                }
            }));
        }

        #endregion
    }
}
