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
    /// Trang Chi tiết Dịch vụ (Phụ trách: Sinh viên 2)
    /// Lấy mã dịch vụ từ Request.QueryString["id"] và hỗ trợ công cụ tính nhẩm chi phí nhóm bằng JS
    /// </summary>
    public partial class ChiTietDichVu : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            int serviceId = 1;
            if (!int.TryParse(Request.QueryString["id"], out serviceId))
            {
                serviceId = 1;
            }

            LoadServiceDetail(serviceId);
        }

        private void LoadServiceDetail(int serviceId)
        {
            string sql = @"
                SELECT s.ServiceID, s.CategoryID, s.ServiceName, s.Price, s.DurationMinutes,
                       s.ShortDesc, s.DetailDesc, s.BadgeText, c.CategoryName
                FROM Services s
                INNER JOIN Categories c ON s.CategoryID = c.CategoryID
                WHERE s.ServiceID = @ServiceID";

            DataTable dt = DatabaseHelper.ExecuteQuery(sql, new SqlParameter("@ServiceID", serviceId));
            if (dt.Rows.Count == 0)
            {
                litServiceDetail.Text = "<div class='alert alert-error'>Không tìm thấy dịch vụ yêu cầu! <a href='DichVu.aspx'>Quay lại danh sách</a></div>";
                return;
            }

            DataRow row = dt.Rows[0];
            int id = Convert.ToInt32(row["ServiceID"]);
            int catId = Convert.ToInt32(row["CategoryID"]);
            string name = Convert.ToString(row["ServiceName"]);
            string catName = Convert.ToString(row["CategoryName"]);
            decimal price = Convert.ToDecimal(row["Price"]);
            int duration = Convert.ToInt32(row["DurationMinutes"]);
            string shortDesc = Convert.ToString(row["ShortDesc"]);
            string detailDesc = Convert.ToString(row["DetailDesc"]).Replace("\\n", "\n");

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("<div class='booking-layout'>");
            sb.AppendLine("  <div class='card-box'>");
            sb.AppendLine(LayoutHelper.GetServiceIllustration(id, catId, name));
            sb.AppendFormat("    <p style='margin-top:16px; color:var(--primary); font-weight:700;'>Danh mục: {0}</p>", HttpUtility.HtmlEncode(catName));
            sb.AppendFormat("    <h2 style='font-size:26px; margin:6px 0 12px 0;'>{0}</h2>", HttpUtility.HtmlEncode(name));
            sb.AppendFormat("    <p style='font-size:16px; color:var(--text-muted); margin-bottom:18px;'>{0}</p>", HttpUtility.HtmlEncode(shortDesc));

            sb.AppendLine("    <div style='display:flex; gap:20px; flex-wrap:wrap; background:var(--primary-light); padding:14px 18px; border-radius:10px; margin-bottom:20px;'>");
            sb.AppendFormat("      <div><strong>💰 Giá niêm yết:</strong> <span style='font-size:20px; color:var(--primary); font-weight:800;'>{0:N0} VNĐ</span></div>", price);
            sb.AppendFormat("      <div><strong>⏱ Thời lượng thực hiện:</strong> <span>{0} phút</span></div>", duration);
            sb.AppendLine("    </div>");

            sb.AppendLine("    <h3 style='margin-bottom:10px;'>📋 Quy trình các bước thực hiện</h3>");
            sb.AppendLine("    <div style='background:#faf8f6; padding:16px; border-radius:8px; border:1px solid var(--border-color);'>");
            string[] lines = detailDesc.Split(new char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string line in lines)
            {
                sb.AppendFormat("      <p style='margin-bottom:8px;'>✔ {0}</p>", HttpUtility.HtmlEncode(line.Trim()));
            }
            sb.AppendLine("    </div>");
            sb.AppendLine("  </div>");

            // Khung tính nhẩm chi phí phía Client (JS)
            sb.AppendLine("  <aside class='summary-box'>");
            sb.AppendLine("    <h3 style='color:var(--primary-dark); margin-bottom:12px;'>🧮 Ước Tính Chi Phí Đặt Nhóm (Xử lý Client JS)</h3>");
            sb.AppendFormat("    <input type='hidden' id='hdnBasePrice' value='{0}' />", price);
            sb.AppendLine("    <div class='form-group'>");
            sb.AppendLine("      <label class='form-label' for='ddlEstimateGuests'>Số lượng khách đi cùng:</label>");
            sb.AppendLine("      <select id='ddlEstimateGuests' class='form-control' onchange='calculateDetailEstimate()'>");
            sb.AppendLine("        <option value='1'>Đi 1 người (Giá tiêu chuẩn)</option>");
            sb.AppendLine("        <option value='2'>Đi nhóm 2 người (Giảm ngay 5%)</option>");
            sb.AppendLine("        <option value='3'>Đi nhóm 3 người (Giảm ngay 10%)</option>");
            sb.AppendLine("        <option value='4'>Đi nhóm 4 người (Giảm ngay 10%)</option>");
            sb.AppendLine("      </select>");
            sb.AppendLine("    </div>");
            sb.AppendLine("    <div class='summary-row'><span>Đơn giá 1 khách:</span><strong>" + price.ToString("N0") + " VNĐ</strong></div>");
            sb.AppendLine("    <div class='summary-row'><span>Thời gian dự kiến:</span><strong>" + duration + " phút</strong></div>");
            sb.AppendLine("    <div class='summary-total'>");
            sb.AppendLine("      <span>Tổng tạm tính:</span>");
            sb.AppendFormat("      <span id='lblEstimateTotal'>{0:N0} VNĐ</span>", price);
            sb.AppendLine("    </div>");
            sb.AppendLine("    <p id='lblEstimateDiscount' style='font-size:12px; color:var(--success); margin-top:6px; font-weight:600;'>(Đặt từ 2 khách trở lên được giảm 5% - 10%)</p>");
            sb.AppendFormat("    <a href='DatLich.aspx?serviceId={0}' class='btn btn-primary btn-block' style='margin-top:18px;'>📅 Đặt lịch dịch vụ này ngay</a>", id);
            sb.AppendLine("  </aside>");
            sb.AppendLine("</div>");

            litServiceDetail.Text = sb.ToString();

            // Load dịch vụ liên quan
            string relSql = @"
                SELECT TOP 3 ServiceID, CategoryID, ServiceName, Price, DurationMinutes, ShortDesc
                FROM Services
                WHERE IsActive = 1 AND ServiceID <> @ServiceID
                ORDER BY CASE WHEN CategoryID = @CategoryID THEN 0 ELSE 1 END, ServiceID ASC";

            DataTable dtRel = DatabaseHelper.ExecuteQuery(relSql,
                new SqlParameter("@ServiceID", serviceId),
                new SqlParameter("@CategoryID", catId));

            StringBuilder sbRel = new StringBuilder();
            foreach (DataRow r in dtRel.Rows)
            {
                int rId = Convert.ToInt32(r["ServiceID"]);
                int rCat = Convert.ToInt32(r["CategoryID"]);
                string rName = Convert.ToString(r["ServiceName"]);
                decimal rPrice = Convert.ToDecimal(r["Price"]);
                int rDur = Convert.ToInt32(r["DurationMinutes"]);
                string rDesc = Convert.ToString(r["ShortDesc"]);

                sbRel.AppendLine("<article class='service-card'>");
                sbRel.AppendLine(LayoutHelper.GetServiceIllustration(rId, rCat, rName));
                sbRel.AppendLine("  <div class='service-body'>");
                sbRel.AppendFormat("    <h3 class='service-title'><a href='ChiTietDichVu.aspx?id={0}'>{1}</a></h3>", rId, HttpUtility.HtmlEncode(rName));
                sbRel.AppendFormat("    <p class='service-desc'>{0}</p>", HttpUtility.HtmlEncode(rDesc));
                sbRel.AppendLine("    <div class='service-meta'>");
                sbRel.AppendFormat("      <span class='service-price'>{0:N0} VNĐ</span>", rPrice);
                sbRel.AppendFormat("      <span class='service-duration'>⏱ {0} phút</span>", rDur);
                sbRel.AppendLine("    </div>");
                sbRel.AppendLine("    <div class='service-actions'>");
                sbRel.AppendFormat("      <a href='ChiTietDichVu.aspx?id={0}' class='btn btn-outline btn-sm'>Chi tiết</a>", rId);
                sbRel.AppendFormat("      <a href='DatLich.aspx?serviceId={0}' class='btn btn-primary btn-sm'>Đặt lịch</a>", rId);
                sbRel.AppendLine("    </div>");
                sbRel.AppendLine("  </div>");
                sbRel.AppendLine("</article>");
            }
            litRelatedServices.Text = sbRel.ToString();
        }
    }
}
