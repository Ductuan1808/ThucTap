using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using BTL_WebDatLich.DAL;

namespace BTL_WebDatLich
{
    /// <summary>
    /// Trang Danh sách Dịch vụ & Bảng giá (Phụ trách: Sinh viên 2)
    /// Kết hợp truy vấn SQL Server phía Server và lọc/tìm kiếm tức thời bằng JS phía Client
    /// </summary>
    public partial class DichVu : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCategories();
                LoadServices();
            }
        }

        private void LoadCategories()
        {
            string selectedCat = Request.QueryString["cat"] ?? "0";
            DataTable dt = DatabaseHelper.ExecuteQuery("SELECT CategoryID, CategoryName FROM Categories ORDER BY CategoryID ASC");
            StringBuilder sb = new StringBuilder();
            foreach (DataRow row in dt.Rows)
            {
                string id = Convert.ToString(row["CategoryID"]);
                string name = Convert.ToString(row["CategoryName"]);
                sb.AppendFormat("<option value='{0}' {1}>{2}</option>",
                    id, id == selectedCat ? "selected" : "", HttpUtility.HtmlEncode(name));
            }
            litCategoryOptions.Text = sb.ToString();
        }

        private void LoadServices()
        {
            string sql = @"
                SELECT s.ServiceID, s.CategoryID, s.ServiceName, s.Price, s.DurationMinutes,
                       s.ShortDesc, s.BadgeText, c.CategoryName
                FROM Services s
                INNER JOIN Categories c ON s.CategoryID = c.CategoryID
                WHERE s.IsActive = 1
                ORDER BY s.CategoryID ASC, s.ServiceID ASC";

            DataTable dt = DatabaseHelper.ExecuteQuery(sql);
            litTotalCount.Text = string.Format("Đang hiển thị {0} dịch vụ đang phục vụ", dt.Rows.Count);

            StringBuilder sb = new StringBuilder();
            foreach (DataRow row in dt.Rows)
            {
                int id = Convert.ToInt32(row["ServiceID"]);
                int catId = Convert.ToInt32(row["CategoryID"]);
                string name = Convert.ToString(row["ServiceName"]);
                decimal price = Convert.ToDecimal(row["Price"]);
                int duration = Convert.ToInt32(row["DurationMinutes"]);
                string shortDesc = Convert.ToString(row["ShortDesc"]);
                string badge = Convert.ToString(row["BadgeText"]);

                sb.AppendFormat("<article class='service-card' data-name='{0}' data-desc='{1}' data-cat='{2}' data-price='{3}'>",
                    HttpUtility.HtmlAttributeEncode(name),
                    HttpUtility.HtmlAttributeEncode(shortDesc),
                    catId,
                    price);

                if (!string.IsNullOrEmpty(badge))
                {
                    sb.AppendFormat("  <span class='service-badge'>{0}</span>", HttpUtility.HtmlEncode(badge));
                }
                sb.AppendLine(LayoutHelper.GetServiceIllustration(id, catId, name));
                sb.AppendLine("  <div class='service-body'>");
                sb.AppendFormat("    <h2 class='service-title'><a href='ChiTietDichVu.aspx?id={0}'>{1}</a></h2>", id, HttpUtility.HtmlEncode(name));
                sb.AppendFormat("    <p class='service-desc'>{0}</p>", HttpUtility.HtmlEncode(shortDesc));
                sb.AppendLine("    <div class='service-meta'>");
                sb.AppendFormat("      <span class='service-price'>{0:N0} VNĐ</span>", price);
                sb.AppendFormat("      <span class='service-duration'>⏱ {0} phút</span>", duration);
                sb.AppendLine("    </div>");
                sb.AppendLine("    <div class='service-actions'>");
                sb.AppendFormat("      <a href='ChiTietDichVu.aspx?id={0}' class='btn btn-outline btn-sm'>Xem quy trình</a>", id);
                sb.AppendFormat("      <a href='DatLich.aspx?serviceId={0}' class='btn btn-primary btn-sm'>📅 Đặt lịch</a>", id);
                sb.AppendLine("    </div>");
                sb.AppendLine("  </div>");
                sb.AppendLine("</article>");
            }

            litServicesList.Text = sb.ToString();
        }
    }
}
