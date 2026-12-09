using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web;
using System.Web.UI;
using BTL_WebDatLich.DAL;

namespace BTL_WebDatLich.Admin
{
    /// <summary>
    /// Trang Quản lý Người dùng & Phân quyền (Phụ trách: Sinh viên 1)
    /// Cho phép thêm người dùng, đổi quyền Admin/Customer, khóa/mở khóa tài khoản
    /// </summary>
    public partial class QuanLyNguoiDung : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null || Convert.ToString(Session["Role"]) != "Admin")
            {
                Response.Redirect("../DangNhap.aspx?msg=admin_required");
                return;
            }

            if (Request.HttpMethod == "POST")
            {
                AddNewUser();
            }
            else if (!string.IsNullOrEmpty(Request.QueryString["action"]) && !string.IsNullOrEmpty(Request.QueryString["id"]))
            {
                int targetId;
                if (int.TryParse(Request.QueryString["id"], out targetId))
                {
                    HandleUserAction(Request.QueryString["action"], targetId);
                }
            }

            LoadUsersTable();
        }

        private void AddNewUser()
        {
            string username = (Request.Form["txtUsername"] ?? "").Trim();
            string password = (Request.Form["txtPassword"] ?? "").Trim();
            string fullName = (Request.Form["txtFullName"] ?? "").Trim();
            string phone = (Request.Form["txtPhone"] ?? "").Trim();
            string email = (Request.Form["txtEmail"] ?? "").Trim();
            string role = (Request.Form["ddlRole"] ?? "Customer").Trim();
            if (role != "Admin" && role != "Customer") role = "Customer";

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(fullName))
            {
                litMessage.Text = "<div class='alert alert-error'>⚠️ Vui lòng nhập đầy đủ thông tin tài khoản!</div>";
                return;
            }

            int exist = Convert.ToInt32(DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Users WHERE Username = @U",
                new SqlParameter("@U", username)));

            if (exist > 0)
            {
                litMessage.Text = "<div class='alert alert-error'>❌ Tên đăng nhập đã tồn tại trong CSDL!</div>";
                return;
            }

            string sql = @"
                INSERT INTO Users (Username, Password, FullName, Email, Phone, Role, IsActive)
                VALUES (@U, @P, @F, @E, @Ph, @R, 1)";

            DatabaseHelper.ExecuteNonQuery(sql,
                new SqlParameter("@U", username),
                new SqlParameter("@P", password),
                new SqlParameter("@F", fullName),
                new SqlParameter("@E", email),
                new SqlParameter("@Ph", phone),
                new SqlParameter("@R", role));

            FileLogHelper.WriteSystemLog("Admin_User",
                string.Format("Admin '{0}' tao tai khoan moi '{1}' voi quyen '{2}'.", Session["Username"], username, role));

            litMessage.Text = "<div class='alert alert-success'>✅ Đã tạo tài khoản <strong>" + HttpUtility.HtmlEncode(username) + "</strong> thành công!</div>";
        }

        private void HandleUserAction(string action, int targetId)
        {
            int currentUserId = Convert.ToInt32(Session["UserID"]);
            if (targetId == currentUserId)
            {
                litMessage.Text = "<div class='alert alert-error'>⚠️ Bạn không thể tự khóa hoặc hạ quyền tài khoản đang đăng nhập của chính mình!</div>";
                return;
            }

            if (action == "toggle_active")
            {
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE Users SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END WHERE UserID = @ID",
                    new SqlParameter("@ID", targetId));
                FileLogHelper.WriteSystemLog("Admin_User", "Admin '" + Session["Username"] + "' khoa/mo khoa user ID #" + targetId);
                litMessage.Text = "<div class='alert alert-success'>✅ Đã thay đổi trạng thái hoạt động của tài khoản #" + targetId + "!</div>";
            }
            else if (action == "toggle_role")
            {
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE Users SET Role = CASE WHEN Role = 'Admin' THEN 'Customer' ELSE 'Admin' END WHERE UserID = @ID",
                    new SqlParameter("@ID", targetId));
                FileLogHelper.WriteSystemLog("Admin_User", "Admin '" + Session["Username"] + "' thay doi quyen user ID #" + targetId);
                litMessage.Text = "<div class='alert alert-success'>✅ Đã cập nhật phân quyền cho tài khoản #" + targetId + "!</div>";
            }
        }

        private void LoadUsersTable()
        {
            DataTable dt = DatabaseHelper.ExecuteQuery("SELECT * FROM Users ORDER BY UserID ASC");
            StringBuilder sb = new StringBuilder();

            foreach (DataRow row in dt.Rows)
            {
                int id = Convert.ToInt32(row["UserID"]);
                string username = Convert.ToString(row["Username"]);
                string fullName = Convert.ToString(row["FullName"]);
                string phone = Convert.ToString(row["Phone"]);
                string email = Convert.ToString(row["Email"]);
                string role = Convert.ToString(row["Role"]);
                bool active = Convert.ToBoolean(row["IsActive"]);

                sb.AppendLine("<tr>");
                sb.AppendFormat("  <td><strong>#{0}</strong></td>", id);
                sb.AppendFormat("  <td><code>{0}</code></td>", HttpUtility.HtmlEncode(username));
                sb.AppendFormat("  <td><strong>{0}</strong></td>", HttpUtility.HtmlEncode(fullName));
                sb.AppendFormat("  <td>{0}</td>", HttpUtility.HtmlEncode(phone));
                sb.AppendFormat("  <td>{0}</td>", HttpUtility.HtmlEncode(email));
                sb.AppendFormat("  <td>{0}</td>", role == "Admin"
                    ? "<span class='status-badge badge-confirmed'>Quản trị viên (Admin)</span>"
                    : "<span class='status-badge badge-pending'>Khách hàng (Customer)</span>");
                sb.AppendFormat("  <td>{0}</td>", active
                    ? "<span class='status-badge badge-completed'>Hoạt động</span>"
                    : "<span class='status-badge badge-cancelled'>Đã khóa</span>");

                sb.AppendLine("  <td><div style='display:flex; gap:6px;'>");
                sb.AppendFormat("    <a href='QuanLyNguoiDung.aspx?action=toggle_role&id={0}' class='btn btn-outline btn-sm' onclick=\"return confirm('Đổi quyền hạn của tài khoản {1}?');\">Đổi quyền</a>", id, HttpUtility.HtmlAttributeEncode(username));
                sb.AppendFormat("    <a href='QuanLyNguoiDung.aspx?action=toggle_active&id={0}' class='btn {1} btn-sm'>{2}</a>",
                    id, active ? "btn-danger" : "btn-success", active ? "Khóa TK" : "Mở khóa");
                sb.AppendLine("  </div></td>");
                sb.AppendLine("</tr>");
            }

            litUsersTable.Text = sb.ToString();
        }
    }
}
