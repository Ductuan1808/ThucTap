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
    /// Trang Quản trị Dịch vụ (Thêm / Sửa / Xóa / Ẩn-Hiện dịch vụ) - Phụ trách: Sinh viên 2
    /// Kiểm tra quyền Admin, thực hiện CRUD trên bảng Services trong SQL Server & ghi log File Text
    /// </summary>
    public partial class QuanLyDichVu : Page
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
                SaveService();
            }
            else if (!string.IsNullOrEmpty(Request.QueryString["action"]) && !string.IsNullOrEmpty(Request.QueryString["id"]))
            {
                int id;
                if (int.TryParse(Request.QueryString["id"], out id))
                {
                    HandleGetAction(Request.QueryString["action"], id);
                }
            }

            LoadFormState();
            LoadServicesTable();
        }

        private void HandleGetAction(string action, int serviceId)
        {
            if (action == "toggle")
            {
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE Services SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END WHERE ServiceID = @ID",
                    new SqlParameter("@ID", serviceId));
                FileLogHelper.WriteSystemLog("Admin_DichVu", "Admin '" + Session["Username"] + "' doi trang thai phuc vu dich vu #" + serviceId);
                litMessage.Text = "<div class='alert alert-success'>✅ Đã cập nhật trạng thái phục vụ của dịch vụ #" + serviceId + "!</div>";
            }
            else if (action == "delete")
            {
                // Kiểm tra dịch vụ đã có trong Bookings chưa
                int count = Convert.ToInt32(DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM Bookings WHERE ServiceID = @ID",
                    new SqlParameter("@ID", serviceId)));

                if (count > 0)
                {
                    DatabaseHelper.ExecuteNonQuery("UPDATE Services SET IsActive = 0 WHERE ServiceID = @ID", new SqlParameter("@ID", serviceId));
                    litMessage.Text = "<div class='alert alert-info'>ℹ️ Dịch vụ này đã có lịch hẹn liên kết nên được chuyển sang trạng thái <strong>Tạm ngưng</strong> để bảo toàn lịch sử.</div>";
                }
                else
                {
                    DatabaseHelper.ExecuteNonQuery("DELETE FROM Services WHERE ServiceID = @ID", new SqlParameter("@ID", serviceId));
                    FileLogHelper.WriteSystemLog("Admin_DichVu", "Admin '" + Session["Username"] + "' da xoa dich vu #" + serviceId);
                    litMessage.Text = "<div class='alert alert-info'>🗑️ Đã xóa dịch vụ #" + serviceId + " khỏi CSDL.</div>";
                }
            }
        }

        private void SaveService()
        {
            int editId = 0;
            int.TryParse(Request.Form["hdnServiceID"], out editId);

            string name = (Request.Form["txtServiceName"] ?? "").Trim();
            int categoryId = 1;
            int.TryParse(Request.Form["ddlCategoryID"], out categoryId);

            decimal price = 0;
            decimal.TryParse(Request.Form["txtPrice"], out price);

            int duration = 45;
            int.TryParse(Request.Form["txtDuration"], out duration);

            string badge = (Request.Form["txtBadge"] ?? "").Trim();
            bool isActive = (Request.Form["ddlIsActive"] ?? "1") == "1";
            string shortDesc = (Request.Form["txtShortDesc"] ?? "").Trim();
            string detailDesc = (Request.Form["txtDetailDesc"] ?? "").Trim();

            if (string.IsNullOrEmpty(name) || price < 10000 || duration < 15 || string.IsNullOrEmpty(shortDesc))
            {
                litMessage.Text = "<div class='alert alert-error'>⚠️ Vui lòng nhập đầy đủ thông tin dịch vụ hợp lệ!</div>";
                return;
            }

            if (editId > 0)
            {
                string updateSql = @"
                    UPDATE Services
                    SET CategoryID = @CategoryID,
                        ServiceName = @ServiceName,
                        Price = @Price,
                        DurationMinutes = @Duration,
                        ShortDesc = @ShortDesc,
                        DetailDesc = @DetailDesc,
                        BadgeText = @BadgeText,
                        IsActive = @IsActive
                    WHERE ServiceID = @ServiceID";

                DatabaseHelper.ExecuteNonQuery(updateSql,
                    new SqlParameter("@CategoryID", categoryId),
                    new SqlParameter("@ServiceName", name),
                    new SqlParameter("@Price", price),
                    new SqlParameter("@Duration", duration),
                    new SqlParameter("@ShortDesc", shortDesc),
                    new SqlParameter("@DetailDesc", detailDesc),
                    new SqlParameter("@BadgeText", badge),
                    new SqlParameter("@IsActive", isActive),
                    new SqlParameter("@ServiceID", editId));

                FileLogHelper.WriteSystemLog("Admin_DichVu", "Admin '" + Session["Username"] + "' cap nhat dich vu #" + editId + ": " + name);
                litMessage.Text = "<div class='alert alert-success'>✅ Đã cập nhật thông tin dịch vụ <strong>" + HttpUtility.HtmlEncode(name) + "</strong> thành công!</div>";
            }
            else
            {
                string insertSql = @"
                    INSERT INTO Services (CategoryID, ServiceName, Price, DurationMinutes, ShortDesc, DetailDesc, BadgeText, IsActive)
                    VALUES (@CategoryID, @ServiceName, @Price, @Duration, @ShortDesc, @DetailDesc, @BadgeText, @IsActive)";

                DatabaseHelper.ExecuteNonQuery(insertSql,
                    new SqlParameter("@CategoryID", categoryId),
                    new SqlParameter("@ServiceName", name),
                    new SqlParameter("@Price", price),
                    new SqlParameter("@Duration", duration),
                    new SqlParameter("@ShortDesc", shortDesc),
                    new SqlParameter("@DetailDesc", detailDesc),
                    new SqlParameter("@BadgeText", badge),
                    new SqlParameter("@IsActive", isActive));

                FileLogHelper.WriteSystemLog("Admin_DichVu", "Admin '" + Session["Username"] + "' them dich vu moi: " + name);
                litMessage.Text = "<div class='alert alert-success'>🎉 Đã thêm dịch vụ mới <strong>" + HttpUtility.HtmlEncode(name) + "</strong> vào CSDL!</div>";
            }
        }

        private void LoadFormState()
        {
            int editId = 0;
            int selectedCat = 1;
            bool isActive = true;

            if (Request.QueryString["action"] == "edit" && int.TryParse(Request.QueryString["id"], out editId) && Request.HttpMethod == "GET")
            {
                DataTable dt = DatabaseHelper.ExecuteQuery("SELECT * FROM Services WHERE ServiceID = @ID", new SqlParameter("@ID", editId));
                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];
                    litFormTitle.Text = "✏️ Chỉnh Sửa Dịch Vụ #" + editId;
                    litEditID.Text = editId.ToString();
                    litEditName.Text = HttpUtility.HtmlAttributeEncode(Convert.ToString(r["ServiceName"]));
                    litEditPrice.Text = Convert.ToDecimal(r["Price"]).ToString("0");
                    litEditDuration.Text = Convert.ToString(r["DurationMinutes"]);
                    litEditBadge.Text = HttpUtility.HtmlAttributeEncode(Convert.ToString(r["BadgeText"]));
                    litEditShortDesc.Text = HttpUtility.HtmlAttributeEncode(Convert.ToString(r["ShortDesc"]));
                    litEditDetailDesc.Text = HttpUtility.HtmlEncode(Convert.ToString(r["DetailDesc"]).Replace("\\n", "\n"));
                    selectedCat = Convert.ToInt32(r["CategoryID"]);
                    isActive = Convert.ToBoolean(r["IsActive"]);
                }
            }
            else
            {
                litFormTitle.Text = "➕ Thêm Dịch Vụ Mới";
                litEditID.Text = "0";
                litEditName.Text = "";
                litEditPrice.Text = "200000";
                litEditDuration.Text = "60";
                litEditBadge.Text = "";
                litEditShortDesc.Text = "";
                litEditDetailDesc.Text = "";
            }

            DataTable dtCats = DatabaseHelper.ExecuteQuery("SELECT CategoryID, CategoryName FROM Categories ORDER BY CategoryID ASC");
            StringBuilder sbCats = new StringBuilder();
            foreach (DataRow c in dtCats.Rows)
            {
                int cId = Convert.ToInt32(c["CategoryID"]);
                string cName = Convert.ToString(c["CategoryName"]);
                sbCats.AppendFormat("<option value='{0}' {1}>{2}</option>", cId, cId == selectedCat ? "selected='selected'" : "", HttpUtility.HtmlEncode(cName));
            }
            litCategoryOptions.Text = sbCats.ToString();

            litActiveOptions.Text = string.Format(
                "<option value='1' {0}>Đang phục vụ (Hiển thị trên web)</option><option value='0' {1}>Tạm ngưng phục vụ</option>",
                isActive ? "selected='selected'" : "",
                !isActive ? "selected='selected'" : "");
        }

        private void LoadServicesTable()
        {
            string sql = @"
                SELECT s.ServiceID, s.ServiceName, s.Price, s.DurationMinutes, s.BadgeText, s.IsActive, c.CategoryName
                FROM Services s
                INNER JOIN Categories c ON s.CategoryID = c.CategoryID
                ORDER BY s.ServiceID DESC";

            DataTable dt = DatabaseHelper.ExecuteQuery(sql);
            StringBuilder sb = new StringBuilder();

            foreach (DataRow row in dt.Rows)
            {
                int id = Convert.ToInt32(row["ServiceID"]);
                string name = Convert.ToString(row["ServiceName"]);
                string cat = Convert.ToString(row["CategoryName"]);
                decimal price = Convert.ToDecimal(row["Price"]);
                int duration = Convert.ToInt32(row["DurationMinutes"]);
                string badge = Convert.ToString(row["BadgeText"]);
                bool active = Convert.ToBoolean(row["IsActive"]);

                sb.AppendLine("<tr>");
                sb.AppendFormat("  <td><strong>#{0}</strong></td>", id);
                sb.AppendFormat("  <td><strong>{0}</strong></td>", HttpUtility.HtmlEncode(name));
                sb.AppendFormat("  <td>{0}</td>", HttpUtility.HtmlEncode(cat));
                sb.AppendFormat("  <td><strong style='color:var(--primary);'>{0:N0}đ</strong></td>", price);
                sb.AppendFormat("  <td>{0} phút</td>", duration);
                sb.AppendFormat("  <td>{0}</td>", string.IsNullOrEmpty(badge) ? "-" : "<span class='status-badge badge-confirmed'>" + HttpUtility.HtmlEncode(badge) + "</span>");
                sb.AppendFormat("  <td>{0}</td>", active
                    ? "<span class='status-badge badge-completed'>Đang phục vụ</span>"
                    : "<span class='status-badge badge-cancelled'>Tạm ngưng</span>");
                sb.AppendLine("  <td><div style='display:flex; gap:6px;'>");
                sb.AppendFormat("    <a href='QuanLyDichVu.aspx?action=edit&id={0}' class='btn btn-primary btn-sm'>Sửa</a>", id);
                sb.AppendFormat("    <a href='QuanLyDichVu.aspx?action=toggle&id={0}' class='btn btn-outline btn-sm'>{1}</a>", id, active ? "Ẩn" : "Hiện");
                sb.AppendFormat("    <a href='QuanLyDichVu.aspx?action=delete&id={0}' class='btn btn-danger btn-sm' onclick=\"return confirm('Xóa dịch vụ #{0}?');\">Xóa</a>", id);
                sb.AppendLine("  </div></td>");
                sb.AppendLine("</tr>");
            }

            litServiceTable.Text = sb.ToString();
        }
    }
}
