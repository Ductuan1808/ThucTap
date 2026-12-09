using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web;
using System.Web.UI;
using BTL_WebDatLich.DAL;

namespace BTL_WebDatLich
{
    /// <summary>
    /// Trang Quản lý lịch hẹn cá nhân của khách hàng (Phụ trách: Sinh viên 3)
    /// Cho phép xem lịch sử đặt lịch và hủy lịch hẹn khi đang ở trạng thái "Chờ xác nhận"
    /// </summary>
    public partial class LichHenCuaToi : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("DangNhap.aspx?msg=login_required&returnUrl=LichHenCuaToi.aspx");
                return;
            }

            int userId = Convert.ToInt32(Session["UserID"]);

            // Xử lý yêu cầu hủy lịch hẹn từ khách hàng
            if (Request.QueryString["action"] == "cancel" && !string.IsNullOrEmpty(Request.QueryString["id"]))
            {
                int cancelId;
                if (int.TryParse(Request.QueryString["id"], out cancelId))
                {
                    CancelMyBooking(userId, cancelId);
                }
            }

            if (Request.QueryString["msg"] == "booked")
            {
                litMessage.Text = "<div class='alert alert-success'>🎉 Đặt lịch hẹn thành công! Lịch hẹn của bạn đã được lưu vào CSDL và đang chờ xác nhận.</div>";
            }
            else if (Request.QueryString["msg"] == "cancelled")
            {
                litMessage.Text = "<div class='alert alert-info'>ℹ️ Đã hủy lịch hẹn theo yêu cầu của bạn.</div>";
            }

            LoadMyBookings(userId);
        }

        private void CancelMyBooking(int userId, int bookingId)
        {
            string updateSql = @"
                UPDATE Bookings
                SET Status = N'Đã hủy'
                WHERE BookingID = @BookingID AND UserID = @UserID AND Status = N'Chờ xác nhận'";

            int affected = DatabaseHelper.ExecuteNonQuery(updateSql,
                new SqlParameter("@BookingID", bookingId),
                new SqlParameter("@UserID", userId));

            if (affected > 0)
            {
                FileLogHelper.WriteSystemLog("KhachHuyLich",
                    string.Format("Khach hang '{0}' da huy lich hen #{1}.", Session["Username"], bookingId));
                Response.Redirect("LichHenCuaToi.aspx?msg=cancelled");
            }
        }

        private void LoadMyBookings(int userId)
        {
            string sql = @"
                SELECT b.BookingID, b.BookingDate, b.TimeSlot, b.StaffName, b.GuestCount,
                       b.TotalPrice, b.Notes, b.Status, s.ServiceName, s.DurationMinutes
                FROM Bookings b
                INNER JOIN Services s ON b.ServiceID = s.ServiceID
                WHERE b.UserID = @UserID
                ORDER BY b.BookingDate DESC, b.BookingID DESC";

            DataTable dt = DatabaseHelper.ExecuteQuery(sql, new SqlParameter("@UserID", userId));
            StringBuilder sb = new StringBuilder();

            if (dt.Rows.Count == 0)
            {
                sb.AppendLine("<tr><td colspan='9' style='text-align:center; padding:24px;'>Bạn chưa có lịch hẹn nào. <a href='DatLich.aspx'><strong>Đặt lịch hẹn đầu tiên ngay!</strong></a></td></tr>");
            }
            else
            {
                foreach (DataRow row in dt.Rows)
                {
                    int id = Convert.ToInt32(row["BookingID"]);
                    string serviceName = Convert.ToString(row["ServiceName"]);
                    int duration = Convert.ToInt32(row["DurationMinutes"]);
                    DateTime date = Convert.ToDateTime(row["BookingDate"]);
                    string timeSlot = Convert.ToString(row["TimeSlot"]);
                    string staff = Convert.ToString(row["StaffName"]);
                    int guests = Convert.ToInt32(row["GuestCount"]);
                    decimal total = Convert.ToDecimal(row["TotalPrice"]);
                    string notes = Convert.ToString(row["Notes"]);
                    string status = Convert.ToString(row["Status"]);

                    sb.AppendFormat("<tr data-status='{0}'>", HttpUtility.HtmlAttributeEncode(status));
                    sb.AppendFormat("  <td><strong>#{0}</strong></td>", id);
                    sb.AppendFormat("  <td><strong>{0}</strong><br/><small style='color:var(--text-muted);'>⏱ {1} phút</small></td>",
                        HttpUtility.HtmlEncode(serviceName), duration);
                    sb.AppendFormat("  <td>{0:dd/MM/yyyy}<br/><strong>{1}</strong></td>", date, HttpUtility.HtmlEncode(timeSlot));
                    sb.AppendFormat("  <td>{0}</td>", HttpUtility.HtmlEncode(staff));
                    sb.AppendFormat("  <td>{0} khách</td>", guests);
                    sb.AppendFormat("  <td><strong style='color:var(--primary);'>{0:N0}đ</strong></td>", total);
                    sb.AppendFormat("  <td>{0}</td>", string.IsNullOrEmpty(notes) ? "<span style='color:#999;'>Không có</span>" : HttpUtility.HtmlEncode(notes));
                    sb.AppendFormat("  <td>{0}</td>", LayoutHelper.RenderStatusBadge(status));

                    if (status == "Chờ xác nhận")
                    {
                        sb.AppendFormat("  <td><a href='LichHenCuaToi.aspx?action=cancel&id={0}' class='btn btn-danger btn-sm' onclick=\"return confirm('Bạn có chắc chắn muốn hủy lịch hẹn #{0} này không?');\">Hủy lịch</a></td>", id);
                    }
                    else
                    {
                        sb.AppendLine("  <td><span style='color:#888; font-size:12px;'>Không khả dụng</span></td>");
                    }
                    sb.AppendLine("</tr>");
                }
            }

            litBookingRows.Text = sb.ToString();
        }
    }
}
