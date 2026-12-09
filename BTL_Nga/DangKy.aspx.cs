using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using BTL_WebDatLich.DAL;

namespace BTL_WebDatLich
{
    /// <summary>
    /// Trang Đăng ký tài khoản khách hàng (Phụ trách: Sinh viên 1)
    /// Xử lý nhận dữ liệu từ Request.Form, kiểm tra hợp lệ, lưu SQL Server và ghi File Log
    /// </summary>
    public partial class DangKy : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.HttpMethod == "POST")
            {
                ProcessRegister();
            }
        }

        private void ProcessRegister()
        {
            string fullName = (Request.Form["txtFullName"] ?? "").Trim();
            string username = (Request.Form["txtUsername"] ?? "").Trim();
            string phone = (Request.Form["txtPhone"] ?? "").Trim();
            string email = (Request.Form["txtEmail"] ?? "").Trim();
            string password = (Request.Form["txtPassword"] ?? "").Trim();
            string confirm = (Request.Form["txtConfirmPassword"] ?? "").Trim();

            if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(username) ||
                string.IsNullOrEmpty(phone) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                litMessage.Text = "<div class='alert alert-error'>⚠️ Vui lòng điền đầy đủ các trường thông tin bắt buộc!</div>";
                return;
            }

            if (password != confirm)
            {
                litMessage.Text = "<div class='alert alert-error'>⚠️ Mật khẩu xác nhận không khớp!</div>";
                return;
            }

            // Kiểm tra trùng tên đăng nhập trong SQL Server
            object existCount = DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Users WHERE Username = @Username",
                new SqlParameter("@Username", username));

            if (Convert.ToInt32(existCount) > 0)
            {
                litMessage.Text = "<div class='alert alert-error'>❌ Tên đăng nhập này đã được sử dụng. Vui lòng chọn tên đăng nhập khác!</div>";
                return;
            }

            string insertSql = @"
                INSERT INTO Users (Username, Password, FullName, Email, Phone, Role, IsActive)
                VALUES (@Username, @Password, @FullName, @Email, @Phone, 'Customer', 1)";

            DatabaseHelper.ExecuteNonQuery(insertSql,
                new SqlParameter("@Username", username),
                new SqlParameter("@Password", password),
                new SqlParameter("@FullName", fullName),
                new SqlParameter("@Email", email),
                new SqlParameter("@Phone", phone));

            // Ghi log vào Text File trên Server
            FileLogHelper.WriteSystemLog("DangKy",
                string.Format("Khach hang moi dang ky tai khoan: '{0}' - Ho ten: {1} - SDT: {2}", username, fullName, phone));

            Response.Redirect("DangNhap.aspx?msg=registered");
        }
    }
}
