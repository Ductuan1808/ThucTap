<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="BTL_WebDatLich.Admin.Dashboard" %>
<!DOCTYPE html>
<html lang="vi">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Bảng Điều Khiển Quản Trị (Admin Dashboard) - Aura Spa &amp; Salon</title>
    <link rel="stylesheet" href="../Assets/css/style.css?v=2" />
</head>
<body>
    <div class="admin-wrapper">
        <%= BTL_WebDatLich.DAL.LayoutHelper.RenderAdminSidebar("Dashboard") %>

        <main class="admin-main">
            <div class="admin-header">
                <div>
                    <h1>📊 Bảng Điều Khiển Hệ Thống Quản Trị</h1>
                    <p style="color: var(--text-muted);">Tổng hợp số liệu từ CSDL SQL Server, đối tượng Application và File Text phía Server</p>
                </div>
                <div style="display:flex; gap:10px;">
                    <a href="QuanLyLichHen.aspx" class="btn btn-primary btn-sm">📅 Duyệt lịch hẹn</a>
                    <a href="QuanLyDichVu.aspx" class="btn btn-outline btn-sm">+ Thêm dịch vụ</a>
                </div>
            </div>

            <!-- 4 THẺ THỐNG KÊ TỔNG QUAN -->
            <div class="stats-grid">
                <div class="stat-card">
                    <div class="stat-label">Tổng số lịch hẹn (Chờ duyệt)</div>
                    <div class="stat-value"><asp:Literal ID="litStatBookings" runat="server"></asp:Literal></div>
                </div>
                <div class="stat-card">
                    <div class="stat-label">Doanh thu lịch đã duyệt &amp; hoàn thành</div>
                    <div class="stat-value"><asp:Literal ID="litStatRevenue" runat="server"></asp:Literal></div>
                </div>
                <div class="stat-card">
                    <div class="stat-label">Số dịch vụ / Khách hàng</div>
                    <div class="stat-value"><asp:Literal ID="litStatServicesUsers" runat="server"></asp:Literal></div>
                </div>
                <div class="stat-card">
                    <div class="stat-label">Lượt truy cập (Application &amp; Text File)</div>
                    <div class="stat-value"><asp:Literal ID="litStatVisits" runat="server"></asp:Literal></div>
                </div>
            </div>

            <!-- DANH SÁCH LỊCH HẸN MỚI NHẤT -->
            <div class="card-box">
                <div style="display:flex; justify-content:space-between; align-items:center; margin-bottom:14px;">
                    <h2>📅 Các Lịch Hẹn Mới Nhất</h2>
                    <a href="QuanLyLichHen.aspx" class="btn btn-outline btn-sm">Xem tất cả lịch hẹn →</a>
                </div>
                <div class="table-responsive">
                    <table class="data-table">
                        <thead>
                            <tr>
                                <th>Mã</th>
                                <th>Khách hàng</th>
                                <th>Dịch vụ</th>
                                <th>Ngày &amp; Giờ hẹn</th>
                                <th>Tổng tiền</th>
                                <th>Trạng thái</th>
                                <th>Xử lý nhanh</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Literal ID="litRecentBookings" runat="server"></asp:Literal>
                        </tbody>
                    </table>
                </div>
            </div>

            <!-- DỮ LIỆU LƯU TRỮ TRÊN TEXT FILE PHÍA SERVER (App_Data/*.txt) -->
            <div class="form-grid">
                <div class="card-box">
                    <h3 style="margin-bottom:8px;">📄 File Text: Lịch sử đặt lịch (<code>~/App_Data/BookingHistory.txt</code>)</h3>
                    <p style="font-size:13px; color:var(--text-muted); margin-bottom:10px;">
                        Minh chứng yêu cầu: <em>"Sử dụng text file (Phía server) và Application để lưu trữ dữ liệu"</em>
                    </p>
                    <div class="log-viewer"><asp:Literal ID="litBookingFileContent" runat="server"></asp:Literal></div>
                </div>

                <div class="card-box">
                    <h3 style="margin-bottom:8px;">📄 File Text: Nhật ký hệ thống (<code>~/App_Data/SystemLog.txt</code>)</h3>
                    <p style="font-size:13px; color:var(--text-muted); margin-bottom:10px;">
                        Đọc trực tiếp từ đĩa cứng phía Server thông qua <code>Server.MapPath("~/App_Data/SystemLog.txt")</code>
                    </p>
                    <div class="log-viewer"><asp:Literal ID="litSystemFileContent" runat="server"></asp:Literal></div>
                </div>
            </div>
        </main>
    </div>
    <script src="../Assets/js/main.js"></script>
</body>
</html>
