<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="AMis.Web.Default" %>
<!DOCTYPE html>
<html>
<head runat="server">
    <title>AMIS API Integration</title>
    <link rel="stylesheet" href="Assets/css/style.css" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="navbar">
            <a href="Default.aspx" class="brand active">AMIS Integration</a>
            <a href="Pages/Config.aspx">Cau hinh</a>
            <a href="Pages/TestApi.aspx">Test API</a>
        </div>

        <div class="container">
            <div class="card hero">
                <h1>MISA AMIS - Open API Integration</h1>
                <p>Thu vien tich hop API ke toan AMIS cho ASP.NET WebForms</p>

                <div class="feature-grid">
                    <div class="feature-card">
                        <h3>Xac thuc API</h3>
                        <p>Ket noi va xac thuc voi AMIS thong qua app_id va access_code. Token tu dong refresh khi het han (12 gio).</p>
                    </div>
                    <div class="feature-card">
                        <h3>Quan ly Danh muc</h3>
                        <p>Dong bo danh muc doi tuong (khach hang, nha cung cap, nhan vien) va don vi to chuc voi AMIS Ke toan.</p>
                    </div>
                    <div class="feature-card">
                        <h3>Tao Chung tu</h3>
                        <p>Gui yeu cau sinh chung tu ke toan tu he thong ERP sang AMIS. Ho tro nhieu loai chung tu.</p>
                    </div>
                </div>
            </div>

            <div class="card">
                <h2>Trang thai ket noi</h2>
                <p>
                    <span class="status-dot <%= IsConfigured ? "green" : "gray" %>"></span>
                    <strong>Cau hinh:</strong> <%= IsConfigured ? "Da cau hinh" : "Chua cau hinh" %>
                </p>
                <br />
                <% if (!IsConfigured) { %>
                    <div class="alert alert-info">
                        Vui long vao trang <a href="Pages/Config.aspx"><strong>Cau hinh</strong></a> de nhap thong tin ket noi AMIS API.
                    </div>
                <% } else { %>
                    <div class="alert alert-success">
                        He thong da san sang. Vao trang <a href="Pages/TestApi.aspx"><strong>Test API</strong></a> de thu nghiem cac chuc nang.
                    </div>
                <% } %>
            </div>

            <div class="card">
                <h2>Huong dan nhanh</h2>
                <table class="data-table">
                    <tr>
                        <th style="width:40px">TT</th>
                        <th>Buoc</th>
                        <th>Mo ta</th>
                    </tr>
                    <tr>
                        <td>1</td>
                        <td><strong>Dang ky app_id</strong></td>
                        <td>Lien he MISA de nhan app_id tich hop</td>
                    </tr>
                    <tr>
                        <td>2</td>
                        <td><strong>Lay access_code</strong></td>
                        <td>Dang nhap AMIS Ke toan &rarr; Thiet lap &rarr; Tich hop &rarr; Sao chep Access Code</td>
                    </tr>
                    <tr>
                        <td>3</td>
                        <td><strong>Cau hinh</strong></td>
                        <td>Nhap app_id, access_code, org_company_code vao trang Cau hinh</td>
                    </tr>
                    <tr>
                        <td>4</td>
                        <td><strong>Test ket noi</strong></td>
                        <td>Bam nut "Test ket noi" de kiem tra</td>
                    </tr>
                    <tr>
                        <td>5</td>
                        <td><strong>Tich hop</strong></td>
                        <td>Su dung thu vien AMis.Lib trong code cua ban</td>
                    </tr>
                </table>
            </div>
        </div>
    </form>
</body>
</html>
