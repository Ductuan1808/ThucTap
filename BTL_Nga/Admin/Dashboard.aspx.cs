using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using BTL_WebDatLich.DAL;

namespace BTL_WebDatLich.Admin
{
    /// <summary>
    /// Trang Tổng quan Quản trị - Dashboard (Phụ trách: SV 3 & SV 1)
    /// Kiểm tra phân quyền Admin, thống kê SQL Server, Application và đọc File Text trên Server
    /// </summary>
    public partial class Dashboard : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Kiểm tra xác thực và phân quyền Admin qua đối tượng nội tại Session
            if (Session["UserID"] == null || Convert.ToString(Session["Role"]) != "Admin")
            {
                Response.Redirect("../DangNhap.aspx?msg=admin_required");
                return;
            }

            LoadStatistics();
            LoadRecentBookings();
            LoadServerTextFiles();
        }

        private void LoadStatistics()
        {
            int totalBookings = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM Bookings"));
            int pendingBookings = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM Bookings WHERE Status = N'Chờ xác nhận'"));
            object revObj = DatabaseHelper.ExecuteScalar("SELECT ISNULL(SUM(TotalPrice), 0) FROM Bookings WHERE Status IN (N'Đã xác nhận', N'Hoàn thành')");
            decimal revenue = Convert.ToDecimal(revObj);

            int totalServices = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM Services WHERE IsActive = 1"));
            int totalUsers = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM Users"));

            int totalVisits = Application["TotalVisits"] != null ? Convert.ToInt32(Application["TotalVisits"]) : FileLogHelper.ReadVisitCount();
            int onlineUsers = Application["OnlineUsers"] != null ? Convert.ToInt32(Application["OnlineUsers"]) : 1;

            litStatBookings.Text = string.Format("{0} <small style='font-size:14px; color:var(--warning);'>({1} chờ duyệt)</small>", totalBookings, pendingBookings);
            litStatRevenue.Text = string.Format("{0:N0}đ", revenue);
            litStatServicesUsers.Text = string.Format("{0} DV / {1} TK", totalServices, totalUsers);
            litStatVisits.Text = string.Format("{0:N0} <small style='font-size:14px; color:var(--success);'>({1} online)</small>", totalVisits, onlineUsers);
        }

        private void LoadRecentBookings()
        {
            string sql = @"
                SELECT TOP 5 b.BookingID, b.CustomerName, b.CustomerPhone, b.BookingDate,
                             b.TimeSlot, b.TotalPrice, b.Status, s.ServiceName
                FROM Bookings b
                INNER JOIN Services s ON b.ServiceID = s.ServiceID
                ORDER BY b.BookingID DESC";

            DataTable dt = DatabaseHelper.ExecuteQuery(sql);
            StringBuilder sb = new StringBuilder();

            foreach (DataRow row in dt.Rows)
            {
                int id = Convert.ToInt32(row["BookingID"]);
                string custName = Convert.ToString(row["CustomerName"]);
                string phone = Convert.ToString(row["CustomerPhone"]);
                string svcName = Convert.ToString(row["ServiceName"]);
                DateTime date = Convert.ToDateTime(row["BookingDate"]);
                string time = Convert.ToString(row["TimeSlot"]);
                decimal total = Convert.ToDecimal(row["TotalPrice"]);
                string status = Convert.ToString(row["Status"]);

                sb.AppendLine("<tr>");
                sb.AppendFormat("  <td><strong>#{0}</strong></td>", id);
                sb.AppendFormat("  <td><strong>{0}</strong><br/><small>{1}</small></td>", HttpUtility.HtmlEncode(custName), HttpUtility.HtmlEncode(phone));
                sb.AppendFormat("  <td>{0}</td>", HttpUtility.HtmlEncode(svcName));
                sb.AppendFormat("  <td>{0:dd/MM/yyyy} - <strong>{1}</strong></td>", date, HttpUtility.HtmlEncode(time));
                sb.AppendFormat("  <td><strong>{0:N0}đ</strong></td>", total);
                sb.AppendFormat("  <td>{0}</td>", LayoutHelper.RenderStatusBadge(status));
                sb.AppendFormat("  <td><a href='QuanLyLichHen.aspx?status={0}' class='btn btn-outline btn-sm'>Xử lý</a></td>", HttpUtility.UrlEncode(status));
                sb.AppendLine("</tr>");
            }

            litRecentBookings.Text = sb.ToString();
        }

        private void LoadServerTextFiles()
        {
            litBookingFileContent.Text = HttpUtility.HtmlEncode(FileLogHelper.ReadBookingHistoryText());
            litSystemFileContent.Text = HttpUtility.HtmlEncode(FileLogHelper.ReadSystemLogText());
        }
    }
}
