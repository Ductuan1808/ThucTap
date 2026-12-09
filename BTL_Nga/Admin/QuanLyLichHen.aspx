<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="QuanLyLichHen.aspx.cs" Inherits="BTL_WebDatLich.Admin.QuanLyLichHen" %>
<!DOCTYPE html>
<html lang="vi">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Quản Lý Lịch Hẹn Khách Hàng - Aura Spa &amp; Salon Admin</title>
    <link rel="stylesheet" href="../Assets/css/style.css?v=2" />
</head>
<body>
    <div class="admin-wrapper">
        <%= BTL_WebDatLich.DAL.LayoutHelper.RenderAdminSidebar("QuanLyLichHen") %>

        <main class="admin-main">
            <div class="admin-header">
                <div>
                    <h1>📅 Quản Lý &amp; Duyệt Lịch Hẹn Khách Hàng</h1>
                    <p style="color: var(--text-muted);">Xác nhận lịch hẹn, đánh dấu hoàn thành hoặc hủy lịch hẹn của khách hàng</p>
                </div>
            </div>

            <asp:Literal ID="litMessage" runat="server"></asp:Literal>

            <!-- BỘ LỌC LỊCH HẸN -->
            <form method="get" action="QuanLyLichHen.aspx" class="filter-bar">
                <input type="text" name="kw" class="form-control" placeholder="🔍 Tìm theo tên khách hàng hoặc số điện thoại..." value="<%= Server.HtmlEncode(Request.QueryString["kw"] ?? "") %>" />
                <select name="status" class="form-control" style="max-width:240px;">
                    <option value="">-- Tất cả trạng thái --</option>
                    <option value="Chờ xác nhận" <%= Request.QueryString["status"] == "Chờ xác nhận" ? "selected" : "" %>>Chờ xác nhận</option>
                    <option value="Đã xác nhận" <%= Request.QueryString["status"] == "Đã xác nhận" ? "selected" : "" %>>Đã xác nhận</option>
                    <option value="Hoàn thành" <%= Request.QueryString["status"] == "Hoàn thành" ? "selected" : "" %>>Hoàn thành</option>
                    <option value="Đã hủy" <%= Request.QueryString["status"] == "Đã hủy" ? "selected" : "" %>>Đã hủy</option>
                </select>
                <button type="submit" class="btn btn-primary">Lọc dữ liệu</button>
                <a href="QuanLyLichHen.aspx" class="btn btn-outline">Làm mới</a>
            </form>

            <!-- BẢNG DANH SÁCH LỊCH HẸN -->
            <div class="card-box">
                <div class="table-responsive">
                    <table class="data-table">
                        <thead>
                            <tr>
                                <th>Mã LH</th>
                                <th>Khách hàng &amp; SĐT</th>
                                <th>Dịch vụ đăng ký</th>
                                <th>Ngày &amp; Giờ hẹn</th>
                                <th>Chuyên viên</th>
                                <th>Số khách</th>
                                <th>Tổng tiền</th>
                                <th>Ghi chú</th>
                                <th>Trạng thái</th>
                                <th>Thao tác quản trị</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Literal ID="litBookingList" runat="server"></asp:Literal>
                        </tbody>
                    </table>
                </div>
            </div>
        </main>
    </div>
    <script src="../Assets/js/main.js"></script>
</body>
</html>
