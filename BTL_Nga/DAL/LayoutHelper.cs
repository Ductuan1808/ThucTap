using System;
using System.Text;
using System.Web;

namespace BTL_WebDatLich.DAL
{
    /// <summary>
    /// Lớp hỗ trợ dựng giao diện Header, Navigation, Footer chuẩn Semantic HTML5, SEO & Responsive
    /// Hiển thị thông tin từ đối tượng nội tại Session và Application
    /// </summary>
    public static class LayoutHelper
    {
        /// <summary>
        /// Tạo thanh Header & Menu điều hướng cho các trang phía Khách hàng (Front-End)
        /// </summary>
        public static string RenderHeader(string activePage)
        {
            var ctx = HttpContext.Current;
            bool isLoggedIn = ctx != null && ctx.Session["UserID"] != null;
            string fullName = isLoggedIn ? Convert.ToString(ctx.Session["FullName"]) : "";
            string role = isLoggedIn ? Convert.ToString(ctx.Session["Role"]) : "";

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("<div class='topbar'>");
            sb.AppendLine("  <div class='container topbar-inner'>");
            sb.AppendLine("    <div class='topbar-left'>");
            sb.AppendLine("      <span>📍 128 Nguyễn Trãi, Thanh Xuân, Hà Nội</span>");
            sb.AppendLine("      <span>📞 Hotline: <strong>0901 234 567</strong></span>");
            sb.AppendLine("      <span>⏰ Mở cửa: 08:00 - 20:30 (T2 - CN)</span>");
            sb.AppendLine("    </div>");
            sb.AppendLine("    <div class='topbar-right'>");
            if (isLoggedIn)
            {
                sb.AppendFormat("      <span class='user-welcome'>Xin chào, <strong>{0}</strong> ({1})</span>",
                    HttpUtility.HtmlEncode(fullName),
                    role == "Admin" ? "Quản trị viên" : "Khách hàng");
                if (role == "Admin")
                {
                    sb.AppendLine("      <a href='Admin/Dashboard.aspx' class='topbar-badge admin-link'>⚙️ Trang Quản Trị</a>");
                }
                sb.AppendLine("      <a href='DangXuat.aspx' class='topbar-link logout-link'>Đăng xuất</a>");
            }
            else
            {
                sb.AppendLine("      <a href='DangNhap.aspx' class='topbar-link'>Đăng nhập</a>");
                sb.AppendLine("      <a href='DangKy.aspx' class='topbar-badge'>Đăng ký tài khoản</a>");
            }
            sb.AppendLine("    </div>");
            sb.AppendLine("  </div>");
            sb.AppendLine("</div>");

            sb.AppendLine("<header class='site-header'>");
            sb.AppendLine("  <div class='container header-inner'>");
            sb.AppendLine("    <a href='TrangChu.aspx' class='brand-logo' title='Aura Spa & Hair Salon - Trang chủ'>");
            sb.AppendLine("      <img src='Assets/images/logo.jpg' alt='Logo Aura Spa &amp; Salon' class='brand-logo-img' width='44' height='44' style='width:44px;height:44px;object-fit:cover;border-radius:10px;' />");
            sb.AppendLine("      <div class='brand-text'>");
            sb.AppendLine("        <span class='brand-name'>AURA SPA &amp; SALON</span>");
            sb.AppendLine("        <span class='brand-tagline'>Đặt lịch làm đẹp &amp; Chăm sóc chuyên nghiệp</span>");
            sb.AppendLine("      </div>");
            sb.AppendLine("    </a>");

            sb.AppendLine("    <button type='button' class='mobile-menu-btn' id='btnMobileMenu' onclick='toggleMobileNav()' aria-label='Mở menu điều hướng'>☰ Menu</button>");

            sb.AppendLine("    <nav class='main-nav' id='mainNav' aria-label='Điều hướng chính'>");
            sb.AppendFormat("      <a href='TrangChu.aspx' class='nav-link {0}'>Trang chủ</a>", activePage == "TrangChu" ? "active" : "");
            sb.AppendFormat("      <a href='DichVu.aspx' class='nav-link {0}'>Dịch vụ &amp; Bảng giá</a>", activePage == "DichVu" ? "active" : "");
            sb.AppendFormat("      <a href='DatLich.aspx' class='nav-link {0}'>Đặt lịch hẹn</a>", activePage == "DatLich" ? "active" : "");
            sb.AppendFormat("      <a href='LichHenCuaToi.aspx' class='nav-link {0}'>Lịch hẹn của tôi</a>", activePage == "LichHenCuaToi" ? "active" : "");
            if (role == "Admin")
            {
                sb.AppendLine("      <a href='Admin/Dashboard.aspx' class='nav-link nav-admin-btn'>Quản trị (Admin)</a>");
            }
            sb.AppendLine("      <a href='DatLich.aspx' class='btn btn-primary nav-cta'>📅 Đặt lịch ngay</a>");
            sb.AppendLine("    </nav>");
            sb.AppendLine("  </div>");
            sb.AppendLine("</header>");

            return sb.ToString();
        }

        /// <summary>
        /// Tạo Footer chuẩn SEO kèm thống kê lượt truy cập từ đối tượng nội tại Application
        /// </summary>
        public static string RenderFooter()
        {
            var ctx = HttpContext.Current;
            int totalVisits = 128;
            int onlineUsers = 1;
            if (ctx != null && ctx.Application != null)
            {
                if (ctx.Application["TotalVisits"] != null)
                    totalVisits = Convert.ToInt32(ctx.Application["TotalVisits"]);
                if (ctx.Application["OnlineUsers"] != null)
                    onlineUsers = Convert.ToInt32(ctx.Application["OnlineUsers"]);
            }

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("<footer class='site-footer'>");
            sb.AppendLine("  <div class='container footer-grid'>");
            sb.AppendLine("    <div class='footer-col'>");
            sb.AppendLine("      <h3>AURA SPA &amp; HAIR SALON</h3>");
            sb.AppendLine("      <p>Hệ thống đặt lịch và quản lý dịch vụ chăm sóc sắc đẹp, tạo mẫu tóc, spa trị liệu trực tuyến nhanh chóng, tiện lợi.</p>");
            sb.AppendLine("      <div class='app-stats-box'>");
            sb.AppendFormat("        <span>🟢 Đang trực tuyến (Application): <strong>{0}</strong></span>", onlineUsers);
            sb.AppendFormat("        <span>📊 Tổng lượt truy cập (File + App): <strong>{0:N0}</strong></span>", totalVisits);
            sb.AppendLine("      </div>");
            sb.AppendLine("    </div>");

            sb.AppendLine("    <div class='footer-col'>");
            sb.AppendLine("      <h4>Liên kết nhanh</h4>");
            sb.AppendLine("      <ul class='footer-links'>");
            sb.AppendLine("        <li><a href='TrangChu.aspx'>Trang chủ</a></li>");
            sb.AppendLine("        <li><a href='DichVu.aspx'>Danh sách dịch vụ</a></li>");
            sb.AppendLine("        <li><a href='DatLich.aspx'>Đặt lịch trực tuyến</a></li>");
            sb.AppendLine("        <li><a href='LichHenCuaToi.aspx'>Tra cứu lịch hẹn cá nhân</a></li>");
            sb.AppendLine("        <li><a href='DangNhap.aspx'>Đăng nhập / Quản trị</a></li>");
            sb.AppendLine("      </ul>");
            sb.AppendLine("    </div>");

            sb.AppendLine("    <div class='footer-col'>");
            sb.AppendLine("      <h4>Thông tin liên hệ &amp; Giờ mở cửa</h4>");
            sb.AppendLine("      <p>📍 Địa chỉ: 128 Nguyễn Trãi, Quận Thanh Xuân, Hà Nội</p>");
            sb.AppendLine("      <p>📞 Điện thoại: 0901 234 567 - (024) 3888 9999</p>");
            sb.AppendLine("      <p>✉️ Email: lienhe@aurasalon.vn</p>");
            sb.AppendLine("      <p>⏰ Giờ phục vụ: 08:00 - 20:30 (Tất cả các ngày trong tuần)</p>");
            sb.AppendLine("    </div>");
            sb.AppendLine("  </div>");

            sb.AppendLine("  <div class='footer-bottom'>");
            sb.AppendLine("    <div class='container'>");
            sb.AppendLine("      <p>© 2026 Bài Tập Lớn Môn Lập trình Web Căn bản - Đề tài: Website Đặt lịch và Quản lý Dịch vụ cho Cơ sở Kinh doanh (Nhóm 3 Sinh Viên).</p>");
            sb.AppendLine("    </div>");
            sb.AppendLine("  </div>");
            sb.AppendLine("</footer>");

            return sb.ToString();
        }

        /// <summary>
        /// Tạo thanh điều hướng cho phân hệ Quản trị viên (Back-End Admin)
        /// </summary>
        public static string RenderAdminSidebar(string activeMenu)
        {
            var ctx = HttpContext.Current;
            string adminName = ctx != null && ctx.Session["FullName"] != null
                ? Convert.ToString(ctx.Session["FullName"])
                : "Quản trị viên";

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("<aside class='admin-sidebar'>");
            sb.AppendLine("  <div class='admin-brand'>");
            sb.AppendLine("    <img src='../Assets/images/logo.jpg' alt='Logo Aura Spa &amp; Salon' class='brand-logo-img' width='44' height='44' style='width:44px;height:44px;object-fit:cover;border-radius:10px;' />");
            sb.AppendLine("    <div>");
            sb.AppendLine("      <strong>AURA ADMIN</strong>");
            sb.AppendLine("      <small>Hệ thống Quản trị Dịch vụ</small>");
            sb.AppendLine("    </div>");
            sb.AppendLine("  </div>");

            sb.AppendFormat("  <div class='admin-user-box'>👤 Xin chào, <strong>{0}</strong></div>", HttpUtility.HtmlEncode(adminName));

            sb.AppendLine("  <nav class='admin-nav' aria-label='Menu Quản trị'>");
            sb.AppendFormat("    <a href='Dashboard.aspx' class='admin-nav-link {0}'>📊 Tổng quan &amp; File Log</a>", activeMenu == "Dashboard" ? "active" : "");
            sb.AppendFormat("    <a href='QuanLyLichHen.aspx' class='admin-nav-link {0}'>📅 Quản lý Lịch hẹn</a>", activeMenu == "QuanLyLichHen" ? "active" : "");
            sb.AppendFormat("    <a href='QuanLyDichVu.aspx' class='admin-nav-link {0}'>💆 Quản lý Dịch vụ</a>", activeMenu == "QuanLyDichVu" ? "active" : "");
            sb.AppendFormat("    <a href='QuanLyNguoiDung.aspx' class='admin-nav-link {0}'>👥 Quản lý Người dùng</a>", activeMenu == "QuanLyNguoiDung" ? "active" : "");
            sb.AppendLine("    <hr class='admin-divider' />");
            sb.AppendLine("    <a href='../TrangChu.aspx' class='admin-nav-link'>🏠 Xem trang Khách hàng</a>");
            sb.AppendLine("    <a href='../DangXuat.aspx' class='admin-nav-link logout'>🚪 Đăng xuất</a>");
            sb.AppendLine("  </nav>");
            sb.AppendLine("</aside>");

            return sb.ToString();
        }

        /// <summary>
        /// Tạo ảnh minh họa dịch vụ lưu trong thư mục ~/Assets/images/
        /// </summary>
        public static string GetServiceIllustration(int categoryId, string serviceName)
        {
            return GetServiceIllustration(0, categoryId, serviceName);
        }

        public static string GetServiceIllustration(int serviceId, int categoryId, string serviceName)
        {
            string imgPath = "Assets/images/service-1.jpg";
            string label = "Tạo mẫu tóc";

            if (categoryId == 2)
            {
                imgPath = "Assets/images/service-4.jpg";
                label = "Chăm sóc da & Facial";
            }
            else if (categoryId == 3)
            {
                imgPath = "Assets/images/service-6.jpg";
                label = "Massage & Trị liệu";
            }
            else if (categoryId == 4)
            {
                imgPath = "Assets/images/service-8.jpg";
                label = "Chăm sóc Móng & Nail";
            }

            if (serviceId >= 1 && serviceId <= 8)
            {
                imgPath = string.Format("Assets/images/service-{0}.jpg", serviceId);
            }

            return string.Format(
                "<div class='service-illust'>" +
                "  <img src='{0}' alt='{1}' class='service-img' loading='lazy' style='width:100%;height:100%;object-fit:cover;display:block;' />" +
                "  <span class='illust-cat-tag'>{2}</span>" +
                "</div>",
                imgPath,
                HttpUtility.HtmlAttributeEncode(serviceName),
                label
            );
        }

        /// <summary>
        /// Tạo badge màu sắc cho trạng thái lịch hẹn
        /// </summary>
        public static string RenderStatusBadge(string status)
        {
            string css = "badge-pending";
            if (status == "Đã xác nhận") css = "badge-confirmed";
            else if (status == "Hoàn thành") css = "badge-completed";
            else if (status == "Đã hủy") css = "badge-cancelled";

            return string.Format("<span class='status-badge {0}'>{1}</span>", css, HttpUtility.HtmlEncode(status));
        }
    }
}
