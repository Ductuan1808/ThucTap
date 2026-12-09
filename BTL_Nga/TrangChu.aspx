<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TrangChu.aspx.cs" Inherits="BTL_WebDatLich.TrangChu" %>
<!DOCTYPE html>
<html lang="vi">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Aura Spa &amp; Hair Salon - Website Đặt Lịch Làm Đẹp &amp; Chăm Sóc Sắc Đẹp</title>
    <meta name="description" content="Hệ thống đặt lịch và quản lý dịch vụ chăm sóc sắc đẹp, cắt tạo mẫu tóc, gội đầu dưỡng sinh, spa trị liệu tại Aura Spa & Hair Salon Hà Nội." />
    <meta name="keywords" content="đặt lịch spa, đặt lịch cắt tóc, aura spa salon, chăm sóc da, gội đầu dưỡng sinh" />
    <meta property="og:title" content="Aura Spa & Hair Salon - Đặt lịch dịch vụ trực tuyến" />
    <meta property="og:description" content="Chủ động chọn khung giờ, chuyên viên yêu thích và nhận ưu đãi tới 10% khi đặt lịch nhóm." />
    <link rel="stylesheet" href="Assets/css/style.css?v=2" />
</head>
<body>
    <%= BTL_WebDatLich.DAL.LayoutHelper.RenderHeader("TrangChu") %>

    <main>
        <!-- HERO BANNER -->
        <section class="hero-section">
            <div class="container hero-grid">
                <div>
                    <span class="hero-badge">✦ CƠ SỞ CHĂM SÓC SẮC ĐẸP &amp; TẠO MẪU TÓC UY TÍN</span>
                    <h1 class="hero-title">Đặt Lịch Làm Đẹp Nhanh Chóng, Không Lo Chờ Đợi</h1>
                    <p class="hero-desc">
                        Chủ động lựa chọn dịch vụ, khung giờ phục vụ và chuyên viên yêu thích chỉ trong 30 giây.
                        Ưu đãi giảm ngay 5% - 10% khi đặt lịch đi theo nhóm từ 2 khách trở lên!
                    </p>
                    <div class="hero-actions">
                        <a href="DatLich.aspx" class="btn btn-primary">📅 Đặt lịch hẹn ngay</a>
                        <a href="DichVu.aspx" class="btn btn-outline" style="background: rgba(255,255,255,0.12); color:#fff; border-color:#fff;">💆 Xem bảng giá dịch vụ</a>
                    </div>
                </div>

                <!-- KHUNG TRA CỨU / ĐẶT LỊCH NHANH -->
                <div class="hero-card">
                    <h2>⚡ Đặt Lịch Hẹn Nhanh</h2>
                    <p style="font-size:13px; color:#6c5e64; margin-bottom:14px;">Chọn dịch vụ và ngày muốn đến để chuyển tới trang đặt lịch:</p>
                    <form action="DatLich.aspx" method="get">
                        <div class="form-group">
                            <label class="form-label" for="quickService">Chọn dịch vụ quan tâm:</label>
                            <select name="serviceId" id="quickService" class="form-control">
                                <asp:Literal ID="litQuickServiceOptions" runat="server"></asp:Literal>
                            </select>
                        </div>
                        <div class="form-group">
                            <label class="form-label" for="quickDate">Ngày dự kiến đến:</label>
                            <input type="date" name="date" id="quickDate" class="form-control" value="<%= DateTime.Now.ToString("yyyy-MM-dd") %>" />
                        </div>
                        <button type="submit" class="btn btn-primary btn-block">Tiếp tục chọn khung giờ →</button>
                    </form>
                </div>
            </div>
        </section>

        <!-- DANH MỤC DỊCH VỤ NỔI BẬT -->
        <section class="section">
            <div class="container">
                <div class="section-header">
                    <h2>Dịch Vụ Nổi Bật Tại Aura Spa &amp; Salon</h2>
                    <p>Các liệu trình chăm sóc tóc, da mặt, massage trị liệu và làm nail được khách hàng yêu thích nhất</p>
                </div>

                <div class="services-grid">
                    <asp:Literal ID="litFeaturedServices" runat="server"></asp:Literal>
                </div>

                <div style="text-align:center; margin-top:28px;">
                    <a href="DichVu.aspx" class="btn btn-outline">Xem tất cả dịch vụ &amp; bảng giá chi tiết →</a>
                </div>
            </div>
        </section>

        <!-- QUY TRÌNH 4 BƯỚC ĐẶT LỊCH -->
        <section class="section section-alt">
            <div class="container">
                <div class="section-header">
                    <h2>Quy Trình Đặt Lịch Chỉ 4 Bước</h2>
                    <p>Đơn giản, minh bạch chi phí và thời gian thực hiện</p>
                </div>

                <div class="steps-grid">
                    <article class="step-card">
                        <span class="step-num">1</span>
                        <h3>Chọn Dịch Vụ</h3>
                        <p>Xem bảng giá niêm yết, quy trình thực hiện và thời lượng cụ thể của từng dịch vụ.</p>
                    </article>
                    <article class="step-card">
                        <span class="step-num">2</span>
                        <h3>Chọn Ngày &amp; Khung Giờ</h3>
                        <p>Lựa chọn ngày hẹn, khung giờ trống từ 08:00 đến 20:00 và chuyên viên phụ trách.</p>
                    </article>
                    <article class="step-card">
                        <span class="step-num">3</span>
                        <h3>Xác Nhận Lịch Hẹn</h3>
                        <p>Hệ thống ghi nhận lịch hẹn vào CSDL và thông báo trạng thái xác nhận tức thì.</p>
                    </article>
                    <article class="step-card">
                        <span class="step-num">4</span>
                        <h3>Trải Nghiệm Dịch Vụ</h3>
                        <p>Đến cơ sở đúng giờ hẹn, được đón tiếp ngay mà không phải xếp hàng chờ đợi.</p>
                    </article>
                </div>
            </div>
        </section>
    </main>

    <%= BTL_WebDatLich.DAL.LayoutHelper.RenderFooter() %>
    <script src="Assets/js/main.js"></script>
</body>
</html>
