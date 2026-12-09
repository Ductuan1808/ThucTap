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
    /// Trang Đặt lịch hẹn dịch vụ (Phụ trách: Sinh viên 3)
    /// Kiểm tra xác thực Session, lưu lịch hẹn vào SQL Server và ghi vào file text BookingHistory.txt
    /// </summary>
    public partial class DatLich : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Kiểm tra đăng nhập qua đối tượng nội tại Session
            if (Session["UserID"] == null)
            {
                string returnUrl = "DatLich.aspx" + (Request.Url.Query ?? "");
                Response.Redirect("DangNhap.aspx?msg=login_required&returnUrl=" + Server.UrlEncode(returnUrl));
                return;
            }

            if (Request.HttpMethod == "POST")
            {
                ProcessBooking();
            }

            LoadServiceDropdown();
            PopulateDefaultValues();
        }

        private void PopulateDefaultValues()
        {
            litDefaultName.Text = HttpUtility.HtmlAttributeEncode(
                Request.Form["txtCustomerName"] ?? Convert.ToString(Session["FullName"] ?? ""));
            litDefaultPhone.Text = HttpUtility.HtmlAttributeEncode(
                Request.Form["txtCustomerPhone"] ?? Convert.ToString(Session["Phone"] ?? ""));

            string qsDate = Request.QueryString["date"];
            string formDate = Request.Form["txtBookingDate"];
            string defaultDate = !string.IsNullOrEmpty(formDate)
                ? formDate
                : (!string.IsNullOrEmpty(qsDate) ? qsDate : DateTime.Now.ToString("yyyy-MM-dd"));
            litDefaultDate.Text = HttpUtility.HtmlAttributeEncode(defaultDate);
        }

        private void LoadServiceDropdown()
        {
            string selectedId = Request.Form["ddlService"] ?? (Request.QueryString["serviceId"] ?? "");
            string sql = @"
                SELECT s.ServiceID, s.ServiceName, s.Price, s.DurationMinutes, c.CategoryName
                FROM Services s
                INNER JOIN Categories c ON s.CategoryID = c.CategoryID
                WHERE s.IsActive = 1
                ORDER BY s.CategoryID ASC, s.ServiceID ASC";

            DataTable dt = DatabaseHelper.ExecuteQuery(sql);
            StringBuilder sb = new StringBuilder();

            foreach (DataRow row in dt.Rows)
            {
                string id = Convert.ToString(row["ServiceID"]);
                string name = Convert.ToString(row["ServiceName"]);
                string cat = Convert.ToString(row["CategoryName"]);
                decimal price = Convert.ToDecimal(row["Price"]);
                int duration = Convert.ToInt32(row["DurationMinutes"]);

                sb.AppendFormat(
                    "<option value='{0}' data-title='{1}' data-price='{2}' data-duration='{3}' {4}>[{5}] {1} — {2:N0} VNĐ ({3} phút)</option>",
                    id,
                    HttpUtility.HtmlAttributeEncode(name),
                    price,
                    duration,
                    id == selectedId ? "selected='selected'" : "",
                    HttpUtility.HtmlEncode(cat));
            }

            litServiceOptions.Text = sb.ToString();
        }

        private void ProcessBooking()
        {
            int userId = Convert.ToInt32(Session["UserID"]);
            int serviceId = 0;
            int.TryParse(Request.Form["ddlService"], out serviceId);

            string customerName = (Request.Form["txtCustomerName"] ?? "").Trim();
            string customerPhone = (Request.Form["txtCustomerPhone"] ?? "").Trim();
            string bookingDateStr = (Request.Form["txtBookingDate"] ?? "").Trim();
            string timeSlot = (Request.Form["ddlTimeSlot"] ?? "").Trim();
            string staffName = (Request.Form["ddlStaffName"] ?? "Cơ sở tự sắp xếp").Trim();
            string notes = (Request.Form["txtNotes"] ?? "").Trim();

            int guestCount = 1;
            int.TryParse(Request.Form["ddlGuestCount"], out guestCount);
            if (guestCount < 1) guestCount = 1;

            DateTime bookingDate;
            if (serviceId <= 0 || string.IsNullOrEmpty(customerName) || string.IsNullOrEmpty(customerPhone) ||
                !DateTime.TryParse(bookingDateStr, out bookingDate) || string.IsNullOrEmpty(timeSlot))
            {
                litMessage.Text = "<div class='alert alert-error'>⚠️ Vui lòng nhập đầy đủ và hợp lệ các thông tin đặt lịch!</div>";
                return;
            }

            if (bookingDate.Date < DateTime.Now.Date)
            {
                litMessage.Text = "<div class='alert alert-error'>⚠️ Ngày đặt lịch không được nhỏ hơn ngày hiện tại!</div>";
                return;
            }

            // Lấy thông tin dịch vụ từ SQL Server để tính tổng tiền chuẩn phía Server
            DataTable dtService = DatabaseHelper.ExecuteQuery(
                "SELECT ServiceName, Price FROM Services WHERE ServiceID = @ServiceID",
                new SqlParameter("@ServiceID", serviceId));

            if (dtService.Rows.Count == 0)
            {
                litMessage.Text = "<div class='alert alert-error'>⚠️ Dịch vụ đã chọn không tồn tại!</div>";
                return;
            }

            string serviceName = Convert.ToString(dtService.Rows[0]["ServiceName"]);
            decimal unitPrice = Convert.ToDecimal(dtService.Rows[0]["Price"]);
            decimal discountRate = guestCount >= 3 ? 0.10m : (guestCount == 2 ? 0.05m : 0m);
            decimal totalPrice = Math.Round(unitPrice * guestCount * (1m - discountRate), 0);

            // Kiểm tra xem khách đã có lịch trùng ngày & giờ chưa
            object dupCount = DatabaseHelper.ExecuteScalar(@"
                SELECT COUNT(*) FROM Bookings
                WHERE UserID = @UserID AND BookingDate = @BookingDate AND TimeSlot = @TimeSlot
                  AND Status <> N'Đã hủy'",
                new SqlParameter("@UserID", userId),
                new SqlParameter("@BookingDate", bookingDate.Date),
                new SqlParameter("@TimeSlot", timeSlot));

            if (Convert.ToInt32(dupCount) > 0)
            {
                litMessage.Text = "<div class='alert alert-error'>⚠️ Bạn đã có một lịch hẹn khác vào đúng ngày và khung giờ này! Vui lòng chọn khung giờ khác.</div>";
                return;
            }

            string insertSql = @"
                INSERT INTO Bookings (UserID, ServiceID, CustomerName, CustomerPhone, BookingDate, TimeSlot, StaffName, GuestCount, TotalPrice, Notes, Status)
                VALUES (@UserID, @ServiceID, @CustomerName, @CustomerPhone, @BookingDate, @TimeSlot, @StaffName, @GuestCount, @TotalPrice, @Notes, N'Chờ xác nhận')";

            DatabaseHelper.ExecuteNonQuery(insertSql,
                new SqlParameter("@UserID", userId),
                new SqlParameter("@ServiceID", serviceId),
                new SqlParameter("@CustomerName", customerName),
                new SqlParameter("@CustomerPhone", customerPhone),
                new SqlParameter("@BookingDate", bookingDate.Date),
                new SqlParameter("@TimeSlot", timeSlot),
                new SqlParameter("@StaffName", staffName),
                new SqlParameter("@GuestCount", guestCount),
                new SqlParameter("@TotalPrice", totalPrice),
                new SqlParameter("@Notes", notes));

            // Ghi lịch sử đặt lịch vào Text File trên Server (App_Data/BookingHistory.txt)
            FileLogHelper.WriteBookingLog("DAT LICH MOI", customerName, customerPhone, serviceName,
                bookingDate.ToString("yyyy-MM-dd"), timeSlot, guestCount, totalPrice, "Chờ xác nhận");

            Response.Redirect("LichHenCuaToi.aspx?msg=booked");
        }
    }
}
