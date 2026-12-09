using System;
using System.Web.UI;
using BTL_WebDatLich.DAL;

namespace BTL_WebDatLich
{
    /// <summary>
    /// Trang Đăng xuất (Phụ trách: Sinh viên 1)
    /// Xóa phiên làm việc trong đối tượng nội tại Session và điều hướng về Trang chủ
    /// </summary>
    public partial class DangXuat : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Username"] != null)
            {
                FileLogHelper.WriteSystemLog("DangXuat", "Tai khoan '" + Session["Username"] + "' da dang xuat.");
            }
            Session.Clear();
            Session.Abandon();
            Response.Redirect("TrangChu.aspx");
        }
    }
}
