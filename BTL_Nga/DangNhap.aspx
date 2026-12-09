<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DangNhap.aspx.cs" Inherits="BTL_WebDatLich.DangNhap" %>
<!DOCTYPE html>
<html lang="vi">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Đăng Nhập Hệ Thống - Aura Spa &amp; Hair Salon</title>
    <meta name="description" content="Đăng nhập tài khoản khách hàng hoặc quản trị viên để đặt lịch hẹn và quản lý dịch vụ tại Aura Spa & Hair Salon." />
    <link rel="stylesheet" href="Assets/css/style.css?v=2" />
</head>
<body>
    <%= BTL_WebDatLich.DAL.LayoutHelper.RenderHeader("DangNhap") %>

    <main>
        <section class="page-banner">
            <div class="container">
                <h1>Đăng Nhập Tài Khoản</h1>
                <p>Đăng nhập để đặt lịch dịch vụ, theo dõi lịch hẹn cá nhân hoặc truy cập trang Quản trị</p>
            </div>
        </section>

        <section class="container" style="max-width: 520px;">
            <div class="card-box">
                <asp:Literal ID="litMessage" runat="server"></asp:Literal>
                <div id="clientLoginError" class="alert alert-error" style="display:none;"></div>

                <form method="post" action="DangNhap.aspx<%= Request.QueryString["returnUrl"] != null ? "?returnUrl=" + Server.UrlEncode(Request.QueryString["returnUrl"]) : "" %>" onsubmit="return validateLoginForm();">
                    <div class="form-group">
                        <label class="form-label" for="txtUsername">Tên đăng nhập <span class="req">*</span></label>
                        <input type="text" id="txtUsername" name="txtUsername" class="form-control" placeholder="Nhập tên đăng nhập (VD: khach1 hoặc admin)" value="<%= Server.HtmlEncode(Request.Form["txtUsername"] ?? "") %>" />
                    </div>

                    <div class="form-group">
                        <label class="form-label" for="txtPassword">Mật khẩu <span class="req">*</span></label>
                        <div style="display:flex; gap:8px;">
                            <input type="password" id="txtPassword" name="txtPassword" class="form-control" placeholder="Nhập mật khẩu" />
                            <button type="button" class="btn btn-outline btn-sm" onclick="togglePasswordVisibility('txtPassword', this)">Hiện</button>
                        </div>
                    </div>

                    <button type="submit" class="btn btn-primary btn-block">🔐 Đăng nhập hệ thống</button>
                </form>

                <div style="margin-top: 18px; padding-top: 14px; border-top: 1px solid var(--border-color); font-size: 13px;">
                    <p style="margin-bottom:8px;">Chưa có tài khoản? <a href="DangKy.aspx"><strong>Đăng ký tài khoản mới tại đây</strong></a></p>
                    <div style="background: var(--primary-light); padding: 10px 12px; border-radius: 8px; color: var(--text-main);">
                        <strong>💡 Tài khoản mẫu để giảng viên/sinh viên chấm bài:</strong><br />
                        • Quản trị viên (Admin): Tài khoản <code>admin</code> / Mật khẩu <code>123456</code><br />
                        • Khách hàng (Customer): Tài khoản <code>khach1</code> / Mật khẩu <code>123456</code>
                    </div>
                </div>
            </div>
        </section>
    </main>

    <%= BTL_WebDatLich.DAL.LayoutHelper.RenderFooter() %>
    <script src="Assets/js/main.js"></script>
</body>
</html>
