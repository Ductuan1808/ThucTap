using System;
using System.IO;
using System.Text;
using System.Web;

namespace BTL_WebDatLich.DAL
{
    /// <summary>
    /// Lớp xử lý đọc/ghi dữ liệu trên Text File phía Server (Yêu cầu môn Lập trình Web Căn bản)
    /// Sử dụng đối tượng nội tại Server.MapPath("~/App_Data/...")
    /// </summary>
    public static class FileLogHelper
    {
        private static string GetFilePath(string fileName)
        {
            if (HttpContext.Current != null && HttpContext.Current.Server != null)
            {
                string folder = HttpContext.Current.Server.MapPath("~/App_Data");
                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }
                return Path.Combine(folder, fileName);
            }
            string fallbackFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App_Data");
            if (!Directory.Exists(fallbackFolder))
            {
                Directory.CreateDirectory(fallbackFolder);
            }
            return Path.Combine(fallbackFolder, fileName);
        }

        /// <summary>
        /// Đọc tổng lượt truy cập từ file App_Data/VisitCount.txt
        /// </summary>
        public static int ReadVisitCount()
        {
            try
            {
                string path = GetFilePath("VisitCount.txt");
                if (File.Exists(path))
                {
                    string content = File.ReadAllText(path, Encoding.UTF8).Trim();
                    int count;
                    if (int.TryParse(content, out count))
                    {
                        return count;
                    }
                }
            }
            catch
            {
            }
            return 100;
        }

        /// <summary>
        /// Lưu tổng lượt truy cập xuống file App_Data/VisitCount.txt
        /// </summary>
        public static void SaveVisitCount(int count)
        {
            try
            {
                string path = GetFilePath("VisitCount.txt");
                File.WriteAllText(path, count.ToString(), Encoding.UTF8);
            }
            catch
            {
            }
        }

        /// <summary>
        /// Ghi nhật ký đặt lịch hẹn của khách hàng vào file App_Data/BookingHistory.txt
        /// </summary>
        public static void WriteBookingLog(string actionType, string customerName, string phone, string serviceName, string date, string timeSlot, int guests, decimal totalPrice, string status)
        {
            try
            {
                string path = GetFilePath("BookingHistory.txt");
                string line = string.Format("[{0:yyyy-MM-dd HH:mm:ss}] [{1}] Khach hang: {2} ({3}) | Dich vu: {4} | Ngay hen: {5} - {6} | So khach: {7} | Tong tien: {8:N0} VND | Trang thai: {9}{10}",
                    DateTime.Now, actionType, customerName, phone, serviceName, date, timeSlot, guests, totalPrice, status, Environment.NewLine);
                File.AppendAllText(path, line, Encoding.UTF8);
            }
            catch
            {
            }
        }

        /// <summary>
        /// Ghi nhật ký hoạt động hệ thống vào file App_Data/SystemLog.txt
        /// </summary>
        public static void WriteSystemLog(string category, string message)
        {
            try
            {
                string path = GetFilePath("SystemLog.txt");
                string line = string.Format("[{0:yyyy-MM-dd HH:mm:ss}] [{1}] {2}{3}",
                    DateTime.Now, category, message, Environment.NewLine);
                File.AppendAllText(path, line, Encoding.UTF8);
            }
            catch
            {
            }
        }

        /// <summary>
        /// Đọc nội dung file BookingHistory.txt để hiển thị trong trang Quản trị
        /// </summary>
        public static string ReadBookingHistoryText()
        {
            try
            {
                string path = GetFilePath("BookingHistory.txt");
                if (File.Exists(path))
                {
                    return File.ReadAllText(path, Encoding.UTF8);
                }
            }
            catch
            {
            }
            return "Chưa có dữ liệu lịch sử đặt lịch trong file text.";
        }

        /// <summary>
        /// Đọc nội dung file SystemLog.txt để hiển thị trong trang Quản trị
        /// </summary>
        public static string ReadSystemLogText()
        {
            try
            {
                string path = GetFilePath("SystemLog.txt");
                if (File.Exists(path))
                {
                    return File.ReadAllText(path, Encoding.UTF8);
                }
            }
            catch
            {
            }
            return "Chưa có nhật ký hệ thống trong file text.";
        }
    }
}
