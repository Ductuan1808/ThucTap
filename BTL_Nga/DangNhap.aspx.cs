using System;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;
using BTL_WebDatLich.DAL;

namespace BTL_WebDatLich
{
    /// <summary>
    /// Trang Đăng nhập & Phân quyền người dùng (Phụ trách: Sinh viên 1)
    /// Sử dụng đối tượng nội tại Request, Response, Session, Server
    /// </summary>
    public partial class DangNhap : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString["msg"] == "registered")
            {
                litMessage.Text = "<div class='alert alert-success'>✅ Đăng ký tài khoản thành công! Vui lòng đăng nhập.</div>";
            }
            else if (Request.QueryString["msg"] == "login_required")
            {
                litMessage.Text = "<div class='alert alert-info'>ℹ️ Vui lòng đăng nhập tài khoản để thực hiện chức năng này.</div>";
            }
            else if (Request.QueryString["msg"] == "admin_required")
            {
                litMessage.Text = "<div class='alert alert-error'>⛔ Khu vực Quản trị chỉ dành cho tài khoản có quyền Admin!</div>";
            }

            if (Request.HttpMethod == "POST")
            {
                ProcessLogin();
            }
        }

        private void ProcessLogin()
        {
            // Lấy dữ liệu từ Client gửi lên qua đối tượng nội tại Request.Form
            string username = (Request.Form["txtUsername"] ?? "").Trim();
            string password = (Request.Form["txtPassword"] ?? "").Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                litMessage.Text = "<div class='alert alert-error'>⚠️ Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!</div>";
                return;
            }

            string sql = @"
                SELECT UserID, Username, FullName, Email, Phone, Role, IsActive
                FROM Users
                WHERE Username = @Username AND Password = @Password";

            DataTable dt = DatabaseHelper.ExecuteQuery(sql,
                new SqlParameter("@Username", username),
                new SqlParameter("@Password", password));

            if (dt.Rows.Count == 0)
            {
                litMessage.Text = "<div class='alert alert-error'>❌ Tên đăng nhập hoặc mật khẩu không chính xác!</div>";
                return;
            }

            DataRow user = dt.Rows[0];
            bool isActive = Convert.ToBoolean(user["IsActive"]);
            if (!isActive)
            {
                litMessage.Text = "<div class='alert alert-error'>⛔ Tài khoản này hiện đang bị khóa. Vui lòng liên hệ quản trị viên!</div>";
                return;
            }

            // Lưu thông tin xác thực và phân quyền vào đối tượng nội tại Session
            Session["UserID"] = Convert.ToInt32(user["UserID"]);
            Session["Username"] = Convert.ToString(user["Username"]);
            Session["FullName"] = Convert.ToString(user["FullName"]);
            Session["Email"] = Convert.ToString(user["Email"]);
            Session["Phone"] = Convert.ToString(user["Phone"]);
            Session["Role"] = Convert.ToString(user["Role"]);

            // Ghi log đăng nhập vào Text File trên Server
            FileLogHelper.WriteSystemLog("DangNhap",
                string.Format("Tai khoan '{0}' ({1} - Quyen: {2}) dang nhap thanh cong.",
                    Session["Username"], Session["FullName"], Session["Role"]));

            // Kiểm tra điều hướng theo phân quyền hoặc returnUrl
            string returnUrl = Request.QueryString["returnUrl"];
            if (!string.IsNullOrEmpty(returnUrl))
            {
                Response.Redirect(returnUrl);
                return;
            }

            if (Convert.ToString(Session["Role"]) == "Admin")
            {
                Response.Redirect("Admin/Dashboard.aspx");
            }
            else
            {
                Response.Redirect("TrangChu.aspx");
            }
        }
    }
}
