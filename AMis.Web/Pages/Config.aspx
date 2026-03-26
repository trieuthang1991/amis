<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Config.aspx.cs" Inherits="AMis.Web.Pages.Config" Async="true" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <title>Cau hinh - AMIS API</title>
    <link rel="stylesheet" href="../Assets/css/style.css" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="navbar">
            <a href="../Default.aspx" class="brand">AMIS Integration</a>
            <a href="Config.aspx" class="active">Cau hinh</a>
            <a href="TestApi.aspx">Test API</a>
        </div>

        <div class="container">
            <div class="card">
                <h2>Cau hinh ket noi AMIS API</h2>

                <asp:Panel ID="pnlMessage" runat="server" Visible="false">
                    <div class="alert" id="divAlert" runat="server">
                        <asp:Literal ID="litMessage" runat="server" />
                    </div>
                </asp:Panel>

                <div class="form-group">
                    <label>Base URL</label>
                    <asp:TextBox ID="txtBaseUrl" runat="server" Text="https://actapp.misa.vn" />
                </div>

                <div class="form-group">
                    <label>App ID *</label>
                    <asp:TextBox ID="txtAppId" runat="server" placeholder="Nhap app_id do MISA cap" />
                </div>

                <div class="form-group">
                    <label>Access Code *</label>
                    <asp:TextBox ID="txtAccessCode" runat="server" placeholder="Lay tu AMIS Ke toan > Thiet lap > Tich hop" />
                </div>

                <div class="form-group">
                    <label>Org Company Code *</label>
                    <asp:TextBox ID="txtOrgCompanyCode" runat="server" placeholder="Ma doi tac/khach hang de phan tach du lieu" />
                </div>

                <asp:Button ID="btnSave" runat="server" Text="Luu cau hinh" CssClass="btn btn-primary" OnClick="btnSave_Click" />
                <asp:Button ID="btnTest" runat="server" Text="Test ket noi" CssClass="btn btn-success" OnClick="btnTest_Click" />
            </div>

            <!-- Ket qua test -->
            <asp:Panel ID="pnlTestResult" runat="server" Visible="false">
                <div class="card">
                    <h2>Ket qua test ket noi</h2>
                    <div class="row">
                        <div class="col-6">
                            <strong>Trang thai:</strong>
                            <asp:Literal ID="litStatus" runat="server" />
                        </div>
                        <div class="col-6">
                            <strong>Token:</strong>
                            <asp:Literal ID="litToken" runat="server" />
                        </div>
                    </div>

                    <asp:Panel ID="pnlTokenDetails" runat="server" Visible="false">
                        <br />
                        <table class="data-table">
                            <tr>
                                <th>Thong tin</th>
                                <th>Gia tri</th>
                            </tr>
                            <tr>
                                <td>Access Token</td>
                                <td><asp:Literal ID="litAccessToken" runat="server" /></td>
                            </tr>
                            <tr>
                                <td>Het han</td>
                                <td><asp:Literal ID="litExpiry" runat="server" /></td>
                            </tr>
                            <tr>
                                <td>Org ID</td>
                                <td><asp:Literal ID="litOrgId" runat="server" /></td>
                            </tr>
                            <tr>
                                <td>Branch ID</td>
                                <td><asp:Literal ID="litBranchId" runat="server" /></td>
                            </tr>
                        </table>
                    </asp:Panel>

                    <h3 style="margin-top:16px; font-size:14px; color:#555;">Response JSON:</h3>
                    <div class="json-box">
                        <asp:Literal ID="litResponseJson" runat="server" />
                    </div>
                </div>
            </asp:Panel>
        </div>
    </form>
</body>
</html>
