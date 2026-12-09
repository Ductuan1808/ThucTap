using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web;
using System.Web.UI;
using BTL_WebDatLich.DAL;

namespace BTL_WebDatLich.Admin
{
    /// <summary>
    /// Trang Quản lý Lịch hẹn dành cho Admin (Phụ trách: Sinh viên 3)
    /// Cho phép duyệt lịch, đánh dấu hoàn thành, hủy hoặc xóa lịch hẹn trong SQL Server & ghi log Text File
    /// </summary>
    public partial class QuanLyLichHen : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null || Convert.ToString(Session["Role"]) != "Admin")
            {
                Response.Redirect("../DangNhap.aspx?msg=admin_required");
                return;
            }

            if (!string.IsNullOrEmpty(Request.QueryString["action"]) && !string.IsNullOrEmpty(Request.QueryString["id"]))
            {
                int bookingId;
                if (int.TryParse(Request.QueryString["id"], out bookingId))
                {
                    HandleBookingAction(Request.QueryString["action"], bookingId);
                }
            }

            LoadBookings();
        }

        private void HandleBookingAction(string action, int bookingId)
        {
            if (action == "delete")
            {
                DatabaseHelper.ExecuteNonQuery("DELETE FROM Bookings WHERE BookingID = @ID", new SqlParameter("@ID", bookingId));
                FileLogHelper.WriteSystemLog("Admin_LichHen", "Admin '" + Session["Username"] + "' da xoa lich hen #" + bookingId);
                litMessage.Text = "<div class='alert alert-info'>🗑️ Đã xóa lịch hẹn #" + bookingId + " khỏi hệ thống.</div>";
                return;
            }

            string newStatus = "";
            if (action == "confirm") newStatus = "Đã xác nhận";
            else if (action == "complete") newStatus = "Hoàn thành";
            else if (action == "cancel") newStatus = "Đã hủy";

            if (!string.IsNullOrEmpty(newStatus))
            {
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE Bookings SET Status = @Status WHERE BookingID = @ID",
                    new SqlParameter("@Status", newStatus),
                    new SqlParameter("@ID", bookingId));

                FileLogHelper.WriteSystemLog("Admin_LichHen",
                    string.Format("Admin '{0}' cap nhat trang thai lich hen #{1} thanh '{2}'.",
                        Session["Username"], bookingId, newStatus));

                litMessage.Text = string.Format("<div class='alert alert-success'>✅ Đã cập nhật trạng thái lịch hẹn #{0} thành <strong>{1}</strong>!</div>",
                    bookingId, HttpUtility.HtmlEncode(newStatus));
            }
        }

        private void LoadBookings()
        {
            string kw = (Request.QueryString["kw"] ?? "").Trim();
            string statusFilter = (Request.QueryString["status"] ?? "").Trim();

            StringBuilder sql = new StringBuilder(@"
                SELECT b.BookingID, b.CustomerName, b.CustomerPhone, b.BookingDate, b.TimeSlot,
                       b.StaffName, b.GuestCount, b.TotalPrice, b.Notes, b.Status, s.ServiceName
                FROM Bookings b
                INNER JOIN Services s ON b.ServiceID = s.ServiceID
                WHERE 1=1 ");

            List<SqlParameter> prms = new List<SqlParameter>();

            if (!string.IsNullOrEmpty(kw))
            {
                sql.Append(" AND (b.CustomerName LIKE @Kw OR b.CustomerPhone LIKE @Kw OR s.ServiceName LIKE @Kw) ");
                prms.Add(new SqlParameter("@Kw", "%" + kw + "%"));
            }

            if (!string.IsNullOrEmpty(statusFilter))
            {
                sql.Append(" AND b.Status = @Status ");
                prms.Add(new SqlParameter("@Status", statusFilter));
            }

            sql.Append(" ORDER BY b.BookingDate DESC, b.BookingID DESC");

            DataTable dt = DatabaseHelper.ExecuteQuery(sql.ToString(), prms.ToArray());
            StringBuilder sb = new StringBuilder();

            if (dt.Rows.Count == 0)
            {
                sb.AppendLine("<tr><td colspan='10' style='text-align:center; padding:20px;'>Không tìm thấy lịch hẹn nào phù hợp.</td></tr>");
            }
            else
            {
                foreach (DataRow row in dt.Rows)
                {
                    int id = Convert.ToInt32(row["BookingID"]);
                    string custName = Convert.ToString(row["CustomerName"]);
                    string phone = Convert.ToString(row["CustomerPhone"]);
                    string service = Convert.ToString(row["ServiceName"]);
                    DateTime date = Convert.ToDateTime(row["BookingDate"]);
                    string time = Convert.ToString(row["TimeSlot"]);
                    string staff = Convert.ToString(row["StaffName"]);
                    int guests = Convert.ToInt32(row["GuestCount"]);
                    decimal total = Convert.ToDecimal(row["TotalPrice"]);
                    string notes = Convert.ToString(row["Notes"]);
                    string status = Convert.ToString(row["Status"]);

                    sb.AppendLine("<tr>");
                    sb.AppendFormat("  <td><strong>#{0}</strong></td>", id);
                    sb.AppendFormat("  <td><strong>{0}</strong><br/><small>📞 {1}</small></td>", HttpUtility.HtmlEncode(custName), HttpUtility.HtmlEncode(phone));
                    sb.AppendFormat("  <td>{0}</td>", HttpUtility.HtmlEncode(service));
                    sb.AppendFormat("  <td>{0:dd/MM/yyyy}<br/><strong>{1}</strong></td>", date, HttpUtility.HtmlEncode(time));
                    sb.AppendFormat("  <td>{0}</td>", HttpUtility.HtmlEncode(staff));
                    sb.AppendFormat("  <td>{0}</td>", guests);
                    sb.AppendFormat("  <td><strong style='color:var(--primary);'>{0:N0}đ</strong></td>", total);
                    sb.AppendFormat("  <td>{0}</td>", string.IsNullOrEmpty(notes) ? "-" : HttpUtility.HtmlEncode(notes));
                    sb.AppendFormat("  <td>{0}</td>", LayoutHelper.RenderStatusBadge(status));

                    sb.AppendLine("  <td><div style='display:flex; gap:6px; flex-wrap:wrap;'>");
                    if (status == "Chờ xác nhận")
                    {
                        sb.AppendFormat("    <a href='QuanLyLichHen.aspx?action=confirm&id={0}' class='btn btn-primary btn-sm'>✔ Duyệt</a>", id);
                    }
                    if (status == "Chờ xác nhận" || status == "Đã xác nhận")
                    {
                        sb.AppendFormat("    <a href='QuanLyLichHen.aspx?action=complete&id={0}' class='btn btn-success btn-sm'>★ Hoàn thành</a>", id);
                        sb.AppendFormat("    <a href='QuanLyLichHen.aspx?action=cancel&id={0}' class='btn btn-warning btn-sm' onclick=\"return confirm('Hủy lịch hẹn #{0}?');\">Hủy</a>", id);
                    }
                    sb.AppendFormat("    <a href='QuanLyLichHen.aspx?action=delete&id={0}' class='btn btn-danger btn-sm' onclick=\"return confirm('Xóa vĩnh viễn lịch hẹn #{0}?');\">Xóa</a>", id);
                    sb.AppendLine("  </div></td>");
                    sb.AppendLine("</tr>");
                }
            }

            litBookingList.Text = sb.ToString();
        }
    }
}
