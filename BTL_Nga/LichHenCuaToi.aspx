<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="LichHenCuaToi.aspx.cs" Inherits="BTL_WebDatLich.LichHenCuaToi" %>
<!DOCTYPE html>
<html lang="vi">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Lịch Hẹn Của Tôi - Aura Spa &amp; Hair Salon</title>
    <meta name="description" content="Tra cứu danh sách lịch hẹn đã đặt, theo dõi trạng thái xác nhận và quản lý lịch hẹn cá nhân tại Aura Spa & Hair Salon." />
    <link rel="stylesheet" href="Assets/css/style.css?v=2" />
</head>
<body>
    <%= BTL_WebDatLich.DAL.LayoutHelper.RenderHeader("LichHenCuaToi") %>

    <main>
        <section class="page-banner">
            <div class="container">
                <h1>Quản Lý Lịch Hẹn Của Tôi</h1>
                <p>Theo dõi trạng thái các lịch hẹn bạn đã đặt tại Aura Spa &amp; Hair Salon</p>
            </div>
        </section>

        <section class="container">
            <asp:Literal ID="litMessage" runat="server"></asp:Literal>

            <div class="filter-bar">
                <div style="font-weight:700;">Lọc nhanh theo trạng thái lịch hẹn (Client JS):</div>
                <select id="ddlFilterStatus" class="form-control" style="max-width:260px;" onchange="filterMyBookingsClient()">
                    <option value="ALL">-- Tất cả trạng thái --</option>
                    <option value="Chờ xác nhận">Chờ xác nhận</option>
                    <option value="Đã xác nhận">Đã xác nhận</option>
                    <option value="Hoàn thành">Hoàn thành</option>
                    <option value="Đã hủy">Đã hủy</option>
                </select>
                <a href="DatLich.aspx" class="btn btn-primary">+ Đặt lịch hẹn mới</a>
            </div>

            <div class="card-box">
                <div class="table-responsive">
                    <table class="data-table" id="tblMyBookings">
                        <thead>
                            <tr>
                                <th>Mã LH</th>
                                <th>Dịch vụ đăng ký</th>
                                <th>Ngày &amp; Giờ hẹn</th>
                                <th>Chuyên viên</th>
                                <th>Số khách</th>
                                <th>Tổng tiền</th>
                                <th>Ghi chú</th>
                                <th>Trạng thái</th>
                                <th>Thao tác</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Literal ID="litBookingRows" runat="server"></asp:Literal>
                        </tbody>
                    </table>
                </div>
            </div>
        </section>
    </main>

    <%= BTL_WebDatLich.DAL.LayoutHelper.RenderFooter() %>
    <script src="Assets/js/main.js"></script>
</body>
</html>
