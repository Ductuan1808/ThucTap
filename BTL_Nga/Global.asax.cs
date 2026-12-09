using System;
using System.IO;
using System.Web;
using BTL_WebDatLich.DAL;

namespace BTL_WebDatLich
{
    /// <summary>
    /// Xử lý sự kiện toàn cục của ứng dụng Web (Phụ trách: SV 1)
    /// Sử dụng đối tượng nội tại Application, Session, Server và Text File trên Server
    /// </summary>
    public class Global : HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            // 1. Tự động kiểm tra và khởi tạo CSDL SQL Server nếu chưa chạy script
            DatabaseHelper.EnsureDatabaseInitialized();

            // 2. Đọc tổng lượt truy cập đã lưu từ Text File phía Server (App_Data/VisitCount.txt)
            int savedVisits = FileLogHelper.ReadVisitCount();

            // 3. Lưu vào đối tượng nội tại Application
            Application["TotalVisits"] = savedVisits;
            Application["OnlineUsers"] = 0;

            FileLogHelper.WriteSystemLog("HeThong", "Khoi dong ung dung Web Aura Spa & Salon. Tong luot truy cap hien tai: " + savedVisits);
        }

        protected void Session_Start(object sender, EventArgs e)
        {
            // Mỗi khi có người dùng mới truy cập, khóa Application để cập nhật an toàn
            Application.Lock();
            int total = Application["TotalVisits"] != null ? Convert.ToInt32(Application["TotalVisits"]) : 0;
            int online = Application["OnlineUsers"] != null ? Convert.ToInt32(Application["OnlineUsers"]) : 0;

            total++;
            online++;

            Application["TotalVisits"] = total;
            Application["OnlineUsers"] = online;

            // Ghi tổng số lượt truy cập mới xuống Text File trên Server
            FileLogHelper.SaveVisitCount(total);
            Application.UnLock();
        }

        protected void Session_End(object sender, EventArgs e)
        {
            Application.Lock();
            int online = Application["OnlineUsers"] != null ? Convert.ToInt32(Application["OnlineUsers"]) : 1;
            if (online > 0)
            {
                online--;
            }
            Application["OnlineUsers"] = online;
            Application.UnLock();
        }
    }
}
