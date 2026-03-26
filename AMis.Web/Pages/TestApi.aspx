<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TestApi.aspx.cs" Inherits="AMis.Web.Pages.TestApi" Async="true" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <title>Test API - AMIS Integration</title>
    <link rel="stylesheet" href="../Assets/css/style.css" />
    <style>
        .api-section { margin-bottom: 12px; }
        .inline-form { display: flex; gap: 12px; align-items: end; flex-wrap: wrap; }
        .inline-form .form-group { margin-bottom: 0; }
        .debug-section { margin-top: 20px; }
        .debug-toggle { cursor: pointer; color: #1a73e8; font-weight: 600; font-size: 13px; }
        .debug-toggle:hover { text-decoration: underline; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="navbar">
            <a href="../Default.aspx" class="brand">AMIS Integration</a>
            <a href="Config.aspx">Cau hinh</a>
            <a href="TestApi.aspx" class="active">Test API</a>
        </div>

        <div class="container">
            <!-- Thong bao -->
            <asp:Panel ID="pnlMessage" runat="server" Visible="false">
                <div class="alert" id="divAlert" runat="server">
                    <asp:Literal ID="litMessage" runat="server" />
                </div>
            </asp:Panel>

            <!-- 1. XAC THUC -->
            <div class="card">
                <h2>1. Xac thuc (Authentication)</h2>
                <p style="color:#666; font-size:13px; margin-bottom:12px;">
                    POST /api/oauth/actopen/connect - Lay access_token (hieu luc 12 gio)
                </p>
                <asp:Button ID="btnAuth" runat="server" Text="Goi API Xac thuc" CssClass="btn btn-primary" OnClick="btnAuth_Click" />

                <asp:Panel ID="pnlAuthResult" runat="server" Visible="false">
                    <br /><br />
                    <div class="alert" id="divAuthStatus" runat="server">
                        <asp:Literal ID="litAuthStatus" runat="server" />
                    </div>
                    <div class="json-box"><asp:Literal ID="litAuthJson" runat="server" /></div>
                </asp:Panel>
            </div>

            <!-- 2. DANH MUC DOI TUONG -->
            <div class="card">
                <h2>2. Danh muc Doi tuong (Account Objects)</h2>
                <p style="color:#666; font-size:13px; margin-bottom:12px;">
                    POST /apir/sync/actopen/get_dictionary (data_type=1) - Khach hang, NCC, Nhan vien
                </p>
                <div class="inline-form">
                    <div class="form-group">
                        <label>Skip</label>
                        <asp:TextBox ID="txtAccSkip" runat="server" Text="0" style="width:80px" />
                    </div>
                    <div class="form-group">
                        <label>Take</label>
                        <asp:TextBox ID="txtAccTake" runat="server" Text="20" style="width:80px" />
                    </div>
                    <div class="form-group">
                        <label>Last Sync Time</label>
                        <asp:TextBox ID="txtAccSyncTime" runat="server" placeholder="(de trong neu lay tat ca)" style="width:200px" />
                    </div>
                    <asp:Button ID="btnGetAccounts" runat="server" Text="Lay danh sach" CssClass="btn btn-success" OnClick="btnGetAccounts_Click" />
                </div>

                <asp:Panel ID="pnlAccountResult" runat="server" Visible="false">
                    <br />
                    <asp:Literal ID="litAccountCount" runat="server" />
                    <div style="overflow-x:auto; margin-top:10px;">
                        <asp:GridView ID="gvAccounts" runat="server" CssClass="data-table" AutoGenerateColumns="false"
                            EmptyDataText="Khong co du lieu">
                            <Columns>
                                <asp:BoundField DataField="AccountObjectCode" HeaderText="Ma" />
                                <asp:BoundField DataField="AccountObjectName" HeaderText="Ten" />
                                <asp:TemplateField HeaderText="Loai">
                                    <ItemTemplate>
                                        <%# (bool)Eval("IsCustomer") ? "KH" : "" %>
                                        <%# (bool)Eval("IsVendor") ? "NCC" : "" %>
                                        <%# (bool)Eval("IsEmployee") ? "NV" : "" %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="Email" HeaderText="Email" />
                                <asp:BoundField DataField="Tel" HeaderText="SDT" />
                                <asp:TemplateField HeaderText="Trang thai">
                                    <ItemTemplate>
                                        <%# (bool)Eval("Inactive") ? "Ngung" : "Hoat dong" %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                    <div class="json-box"><asp:Literal ID="litAccountJson" runat="server" /></div>
                </asp:Panel>
            </div>

            <!-- 3. DON VI TO CHUC -->
            <div class="card">
                <h2>3. Don vi To chuc (Organization Units)</h2>
                <p style="color:#666; font-size:13px; margin-bottom:12px;">
                    POST /apir/sync/actopen/get_dictionary (data_type=6)
                </p>
                <div class="inline-form">
                    <div class="form-group">
                        <label>Skip</label>
                        <asp:TextBox ID="txtOrgSkip" runat="server" Text="0" style="width:80px" />
                    </div>
                    <div class="form-group">
                        <label>Take</label>
                        <asp:TextBox ID="txtOrgTake" runat="server" Text="20" style="width:80px" />
                    </div>
                    <asp:Button ID="btnGetOrgs" runat="server" Text="Lay danh sach" CssClass="btn btn-success" OnClick="btnGetOrgs_Click" />
                </div>

                <asp:Panel ID="pnlOrgResult" runat="server" Visible="false">
                    <br />
                    <asp:Literal ID="litOrgCount" runat="server" />
                    <div style="overflow-x:auto; margin-top:10px;">
                        <asp:GridView ID="gvOrgs" runat="server" CssClass="data-table" AutoGenerateColumns="false"
                            EmptyDataText="Khong co du lieu">
                            <Columns>
                                <asp:BoundField DataField="OrganizationUnitCode" HeaderText="Ma" />
                                <asp:BoundField DataField="OrganizationUnitName" HeaderText="Ten" />
                                <asp:BoundField DataField="OrganizationUnitId" HeaderText="ID" />
                                <asp:TemplateField HeaderText="Trang thai">
                                    <ItemTemplate>
                                        <%# (bool)Eval("Inactive") ? "Ngung" : "Hoat dong" %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                    <div class="json-box"><asp:Literal ID="litOrgJson" runat="server" /></div>
                </asp:Panel>
            </div>

            <!-- 4. LUU DANH MUC -->
            <div class="card">
                <h2>4. Luu Danh muc (Save Dictionary)</h2>
                <p style="color:#666; font-size:13px; margin-bottom:12px;">
                    POST /apir/sync/actopen/save_dictionary - Tao/cap nhat doi tuong
                </p>
                <div class="row">
                    <div class="col-6">
                        <div class="form-group">
                            <label>Ma doi tuong *</label>
                            <asp:TextBox ID="txtNewCode" runat="server" placeholder="VD: KH001" />
                        </div>
                        <div class="form-group">
                            <label>Ten doi tuong *</label>
                            <asp:TextBox ID="txtNewName" runat="server" placeholder="VD: Cong ty ABC" />
                        </div>
                        <div class="form-group">
                            <label>Loai doi tuong</label>
                            <asp:DropDownList ID="ddlObjectType" runat="server">
                                <asp:ListItem Value="0" Text="To chuc" />
                                <asp:ListItem Value="1" Text="Ca nhan" />
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-6">
                        <div class="form-group">
                            <label>Phan loai</label>
                            <asp:CheckBox ID="chkCustomer" runat="server" Text=" Khach hang" />
                            <asp:CheckBox ID="chkVendor" runat="server" Text=" Nha cung cap" />
                            <asp:CheckBox ID="chkEmployee" runat="server" Text=" Nhan vien" />
                        </div>
                        <div class="form-group">
                            <label>Email</label>
                            <asp:TextBox ID="txtNewEmail" runat="server" />
                        </div>
                        <div class="form-group">
                            <label>So dien thoai</label>
                            <asp:TextBox ID="txtNewTel" runat="server" />
                        </div>
                    </div>
                </div>
                <asp:Button ID="btnSaveDict" runat="server" Text="Luu doi tuong" CssClass="btn btn-warning" OnClick="btnSaveDict_Click" />

                <asp:Panel ID="pnlSaveDictResult" runat="server" Visible="false">
                    <br />
                    <div class="alert" id="divSaveDictStatus" runat="server">
                        <asp:Literal ID="litSaveDictStatus" runat="server" />
                    </div>
                    <div class="json-box"><asp:Literal ID="litSaveDictJson" runat="server" /></div>
                </asp:Panel>
            </div>

            <!-- 5. TAO CHUNG TU -->
            <div class="card">
                <h2>5. Tao Chung tu (Save Voucher)</h2>
                <p style="color:#666; font-size:13px; margin-bottom:12px;">
                    POST /api/sync/actopen/save - Gui yeu cau sinh chung tu ke toan
                </p>
                <div class="row">
                    <div class="col-6">
                        <div class="form-group">
                            <label>So chung tu *</label>
                            <asp:TextBox ID="txtVoucherNo" runat="server" placeholder="VD: PC00001" />
                        </div>
                        <div class="form-group">
                            <label>Ngay chung tu *</label>
                            <asp:TextBox ID="txtVoucherDate" runat="server" TextMode="Date" />
                        </div>
                        <div class="form-group">
                            <label>Dien giai</label>
                            <asp:TextBox ID="txtVoucherDesc" runat="server" placeholder="Noi dung chung tu" />
                        </div>
                    </div>
                    <div class="col-6">
                        <div class="form-group">
                            <label>TK No *</label>
                            <asp:TextBox ID="txtDebitAcc" runat="server" placeholder="VD: 1111" />
                        </div>
                        <div class="form-group">
                            <label>TK Co *</label>
                            <asp:TextBox ID="txtCreditAcc" runat="server" placeholder="VD: 5111" />
                        </div>
                        <div class="form-group">
                            <label>So tien *</label>
                            <asp:TextBox ID="txtAmount" runat="server" placeholder="VD: 1000000" />
                        </div>
                    </div>
                </div>
                <asp:Button ID="btnSaveVoucher" runat="server" Text="Tao chung tu" CssClass="btn btn-danger" OnClick="btnSaveVoucher_Click" />

                <asp:Panel ID="pnlVoucherResult" runat="server" Visible="false">
                    <br />
                    <div class="alert" id="divVoucherStatus" runat="server">
                        <asp:Literal ID="litVoucherStatus" runat="server" />
                    </div>
                    <h4 style="margin-top:10px; font-size:13px; color:#555;">Request JSON:</h4>
                    <div class="json-box"><asp:Literal ID="litVoucherReqJson" runat="server" /></div>
                    <h4 style="margin-top:10px; font-size:13px; color:#555;">Response JSON:</h4>
                    <div class="json-box"><asp:Literal ID="litVoucherResJson" runat="server" /></div>
                </asp:Panel>
            </div>

        </div>
    </form>
</body>
</html>
