using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using BTL_WebDatLich.DAL;

namespace BTL_WebDatLich
{
    /// <summary>
    /// Trang chủ Website (Phụ trách: Sinh viên 1)
    /// Hiển thị danh sách dịch vụ nổi bật từ SQL Server và form đặt lịch nhanh
    /// </summary>
    public partial class TrangChu : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadFeaturedServices();
            }
        }

        private void LoadFeaturedServices()
        {
            string sql = @"
                SELECT TOP 6 s.ServiceID, s.CategoryID, s.ServiceName, s.Price, s.DurationMinutes,
                             s.ShortDesc, s.BadgeText, c.CategoryName
                FROM Services s
                INNER JOIN Categories c ON s.CategoryID = c.CategoryID
                WHERE s.IsActive = 1
                ORDER BY s.ServiceID ASC";

            DataTable dt = DatabaseHelper.ExecuteQuery(sql);

            StringBuilder sbCards = new StringBuilder();
            StringBuilder sbOptions = new StringBuilder();

            foreach (DataRow row in dt.Rows)
            {
                int id = Convert.ToInt32(row["ServiceID"]);
                int catId = Convert.ToInt32(row["CategoryID"]);
                string name = Convert.ToString(row["ServiceName"]);
                decimal price = Convert.ToDecimal(row["Price"]);
                int duration = Convert.ToInt32(row["DurationMinutes"]);
                string shortDesc = Convert.ToString(row["ShortDesc"]);
                string badge = Convert.ToString(row["BadgeText"]);

                sbOptions.AppendFormat("<option value='{0}'>{1} ({2:N0}đ - {3} phút)</option>",
                    id, HttpUtility.HtmlEncode(name), price, duration);

                sbCards.AppendLine("<article class='service-card'>");
                if (!string.IsNullOrEmpty(badge))
                {
                    sbCards.AppendFormat("  <span class='service-badge'>{0}</span>", HttpUtility.HtmlEncode(badge));
                }
                sbCards.AppendLine(LayoutHelper.GetServiceIllustration(id, catId, name));
                sbCards.AppendLine("  <div class='service-body'>");
                sbCards.AppendFormat("    <h3 class='service-title'><a href='ChiTietDichVu.aspx?id={0}'>{1}</a></h3>", id, HttpUtility.HtmlEncode(name));
                sbCards.AppendFormat("    <p class='service-desc'>{0}</p>", HttpUtility.HtmlEncode(shortDesc));
                sbCards.AppendLine("    <div class='service-meta'>");
                sbCards.AppendFormat("      <span class='service-price'>{0:N0} VNĐ</span>", price);
                sbCards.AppendFormat("      <span class='service-duration'>⏱ {0} phút</span>", duration);
                sbCards.AppendLine("    </div>");
                sbCards.AppendLine("    <div class='service-actions'>");
                sbCards.AppendFormat("      <a href='ChiTietDichVu.aspx?id={0}' class='btn btn-outline btn-sm'>Chi tiết</a>", id);
                sbCards.AppendFormat("      <a href='DatLich.aspx?serviceId={0}' class='btn btn-primary btn-sm'>Đặt lịch</a>", id);
                sbCards.AppendLine("    </div>");
                sbCards.AppendLine("  </div>");
                sbCards.AppendLine("</article>");
            }

            litQuickServiceOptions.Text = sbOptions.ToString();
            litFeaturedServices.Text = sbCards.ToString();
        }
    }
}
