<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="QuanLyNguoiDung.aspx.cs" Inherits="BTL_WebDatLich.Admin.QuanLyNguoiDung" %>
<!DOCTYPE html>
<html lang="vi">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Quản Lý Tài Khoản &amp; Phân Quyền - Aura Spa &amp; Salon Admin</title>
    <link rel="stylesheet" href="../Assets/css/style.css?v=2" />
</head>
<body>
    <div class="admin-wrapper">
        <%= BTL_WebDatLich.DAL.LayoutHelper.RenderAdminSidebar("QuanLyNguoiDung") %>

        <main class="admin-main">
            <div class="admin-header">
                <div>
                    <h1>👥 Quản Lý Tài Khoản &amp; Phân Quyền Người Dùng</h1>
                    <p style="color: var(--text-muted);">Quản lý tài khoản khách hàng, cấp quyền Admin hoặc khóa/mở khóa tài khoản</p>
                </div>
            </div>

            <asp:Literal ID="litMessage" runat="server"></asp:Literal>

            <!-- FORM THÊM TÀI KHOẢN MỚI -->
            <div class="card-box">
                <h2 style="margin-bottom: 14px; color: var(--primary-dark);">➕ Tạo Tài Khoản Người Dùng Mới</h2>
                <form method="post" action="QuanLyNguoiDung.aspx">
                    <div class="form-grid">
                        <div class="form-group">
                            <label class="form-label" for="txtUsername">Tên đăng nhập <span class="req">*</span></label>
                            <input type="text" id="txtUsername" name="txtUsername" class="form-control" placeholder="VD: nhanvien1" required />
                        </div>
                        <div class="form-group">
                            <label class="form-label" for="txtPassword">Mật khẩu <span class="req">*</span></label>
                            <input type="text" id="txtPassword" name="txtPassword" class="form-control" value="123456" required />
                        </div>
                        <div class="form-group">
                            <label class="form-label" for="txtFullName">Họ và tên <span class="req">*</span></label>
                            <input type="text" id="txtFullName" name="txtFullName" class="form-control" placeholder="Nhập họ tên đầy đủ" required />
                        </div>
                        <div class="form-group">
                            <label class="form-label" for="txtPhone">Số điện thoại <span class="req">*</span></label>
                            <input type="text" id="txtPhone" name="txtPhone" class="form-control" placeholder="VD: 0912345678" required />
                        </div>
                        <div class="form-group">
                            <label class="form-label" for="txtEmail">Email <span class="req">*</span></label>
                            <input type="email" id="txtEmail" name="txtEmail" class="form-control" placeholder="VD: user@aurasalon.vn" required />
                        </div>
                        <div class="form-group">
                            <label class="form-label" for="ddlRole">Phân quyền hệ thống</label>
                            <select id="ddlRole" name="ddlRole" class="form-control">
                                <option value="Customer">Khách hàng (Customer)</option>
                                <option value="Admin">Quản trị viên (Admin)</option>
                            </select>
                        </div>
                    </div>
                    <button type="submit" class="btn btn-primary">+ Thêm tài khoản</button>
                </form>
            </div>

            <!-- DANH SÁCH NGƯỜI DÙNG -->
            <div class="card-box">
                <h2 style="margin-bottom: 14px;">📋 Danh Sách Tài Khoản Hệ Thống</h2>
                <div class="table-responsive">
                    <table class="data-table">
                        <thead>
                            <tr>
                                <th>ID</th>
                                <th>Tên đăng nhập</th>
                                <th>Họ và tên</th>
                                <th>Số điện thoại</th>
                                <th>Email</th>
                                <th>Quyền hạn (Role)</th>
                                <th>Trạng thái</th>
                                <th>Thao tác phân quyền</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Literal ID="litUsersTable" runat="server"></asp:Literal>
                        </tbody>
                    </table>
                </div>
            </div>
        </main>
    </div>
    <script src="../Assets/js/main.js"></script>
</body>
</html>
