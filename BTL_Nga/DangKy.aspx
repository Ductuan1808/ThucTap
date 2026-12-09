<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DangKy.aspx.cs" Inherits="BTL_WebDatLich.DangKy" %>
<!DOCTYPE html>
<html lang="vi">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Đăng Ký Tài Khoản Khách Hàng - Aura Spa &amp; Hair Salon</title>
    <meta name="description" content="Đăng ký tài khoản thành viên tại Aura Spa & Hair Salon để đặt lịch làm đẹp trực tuyến và quản lý lịch hẹn." />
    <link rel="stylesheet" href="Assets/css/style.css?v=2" />
</head>
<body>
    <%= BTL_WebDatLich.DAL.LayoutHelper.RenderHeader("DangKy") %>

    <main>
        <section class="page-banner">
            <div class="container">
                <h1>Đăng Ký Tài Khoản Thành Viên</h1>
                <p>Tạo tài khoản miễn phí để đặt lịch hẹn nhanh và lưu lịch sử chăm sóc tại Aura Spa &amp; Salon</p>
            </div>
        </section>

        <section class="container" style="max-width: 640px;">
            <div class="card-box">
                <asp:Literal ID="litMessage" runat="server"></asp:Literal>
                <div id="clientRegError" class="alert alert-error" style="display:none;"></div>

                <form method="post" action="DangKy.aspx" onsubmit="return validateRegisterForm();">
                    <div class="form-grid">
                        <div class="form-group full-width">
                            <label class="form-label" for="txtFullName">Họ và tên đầy đủ <span class="req">*</span></label>
                            <input type="text" id="txtFullName" name="txtFullName" class="form-control" placeholder="VD: Nguyễn Thị Minh Anh" value="<%= Server.HtmlEncode(Request.Form["txtFullName"] ?? "") %>" />
                        </div>

                        <div class="form-group">
                            <label class="form-label" for="txtUsername">Tên đăng nhập <span class="req">*</span></label>
                            <input type="text" id="txtUsername" name="txtUsername" class="form-control" placeholder="Từ 4-30 ký tự chữ/số" value="<%= Server.HtmlEncode(Request.Form["txtUsername"] ?? "") %>" />
                        </div>

                        <div class="form-group">
                            <label class="form-label" for="txtPhone">Số điện thoại (10 số) <span class="req">*</span></label>
                            <input type="text" id="txtPhone" name="txtPhone" class="form-control" placeholder="VD: 0912345678" value="<%= Server.HtmlEncode(Request.Form["txtPhone"] ?? "") %>" />
                        </div>

                        <div class="form-group full-width">
                            <label class="form-label" for="txtEmail">Địa chỉ Email <span class="req">*</span></label>
                            <input type="email" id="txtEmail" name="txtEmail" class="form-control" placeholder="VD: minhanh@gmail.com" value="<%= Server.HtmlEncode(Request.Form["txtEmail"] ?? "") %>" />
                        </div>

                        <div class="form-group">
                            <label class="form-label" for="txtPassword">Mật khẩu (tối thiểu 6 ký tự) <span class="req">*</span></label>
                            <input type="password" id="txtPassword" name="txtPassword" class="form-control" placeholder="Nhập mật khẩu" />
                        </div>

                        <div class="form-group">
                            <label class="form-label" for="txtConfirmPassword">Nhập lại mật khẩu <span class="req">*</span></label>
                            <input type="password" id="txtConfirmPassword" name="txtConfirmPassword" class="form-control" placeholder="Xác nhận mật khẩu" />
                        </div>
                    </div>

                    <button type="submit" class="btn btn-primary btn-block">✨ Hoàn tất đăng ký tài khoản</button>
                </form>

                <p style="margin-top: 16px; text-align: center; font-size: 14px;">
                    Đã có tài khoản? <a href="DangNhap.aspx"><strong>Đăng nhập ngay tại đây</strong></a>
                </p>
            </div>
        </section>
    </main>

    <%= BTL_WebDatLich.DAL.LayoutHelper.RenderFooter() %>
    <script src="Assets/js/main.js"></script>
</body>
</html>
