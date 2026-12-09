using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BTL_WebDatLich.DAL
{
    /// <summary>
    /// Lớp kết nối và truy vấn CSDL SQL Server cơ bản bằng ADO.NET (SqlConnection, SqlCommand, SqlDataAdapter)
    /// Dùng chung cho cả 3 thành viên trong nhóm (SV1, SV2, SV3)
    /// </summary>
    public static class DatabaseHelper
    {
        private static string _resolvedConnectionString = null;
        private static readonly object _initLock = new object();

        /// <summary>
        /// Lấy chuỗi kết nối SQL Server từ Web.config (hoặc tự động dò instance SQL Server trên máy)
        /// </summary>
        public static string GetConnectionString()
        {
            if (!string.IsNullOrEmpty(_resolvedConnectionString))
            {
                return _resolvedConnectionString;
            }

            EnsureDatabaseInitialized();
            return _resolvedConnectionString;
        }

        /// <summary>
        /// Tự động kiểm tra kết nối SQL Server và khởi tạo CSDL QLDatLichDichVu nếu máy chưa chạy file .sql
        /// Giúp sinh viên bấm F5 trên Visual Studio chạy được ngay trên mọi máy!
        /// </summary>
        public static void EnsureDatabaseInitialized()
        {
            if (!string.IsNullOrEmpty(_resolvedConnectionString))
            {
                return;
            }

            lock (_initLock)
            {
                if (!string.IsNullOrEmpty(_resolvedConnectionString))
                {
                    return;
                }

                string configConn = ConfigurationManager.ConnectionStrings["QLDatLichConn"] != null
                    ? ConfigurationManager.ConnectionStrings["QLDatLichConn"].ConnectionString
                    : "Data Source=.\\SQLEXPRESS;Initial Catalog=QLDatLichDichVu;Integrated Security=True";

                // 1. Thử kết nối trực tiếp vào CSDL QLDatLichDichVu theo cấu hình Web.config
                if (CanOpenConnection(configConn))
                {
                    _resolvedConnectionString = configConn;
                    return;
                }

                // 2. Danh sách các tên SQL Server phổ biến trên máy sinh viên
                string[] candidateServers = new string[]
                {
                    ".\\SQLEXPRESS",
                    "(localdb)\\MSSQLLocalDB",
                    ".",
                    "localhost",
                    "(local)"
                };

                foreach (string server in candidateServers)
                {
                    string targetConn = string.Format("Data Source={0};Initial Catalog=QLDatLichDichVu;Integrated Security=True;Connect Timeout=3", server);
                    if (CanOpenConnection(targetConn))
                    {
                        _resolvedConnectionString = targetConn;
                        return;
                    }

                    // Nếu Server tồn tại nhưng chưa tạo Database QLDatLichDichVu -> Tự động tạo DB và dữ liệu mẫu
                    string masterConn = string.Format("Data Source={0};Initial Catalog=master;Integrated Security=True;Connect Timeout=3", server);
                    if (CanOpenConnection(masterConn))
                    {
                        try
                        {
                            CreateDatabaseAndSeed(masterConn, targetConn);
                            if (CanOpenConnection(targetConn))
                            {
                                _resolvedConnectionString = targetConn;
                                return;
                            }
                        }
                        catch
                        {
                            // Tiếp tục thử instance tiếp theo nếu không đủ quyền tạo trên instance này
                        }
                    }
                }

                // Mặc định trả về chuỗi kết nối trong Web.config
                _resolvedConnectionString = configConn;
            }
        }

        private static bool CanOpenConnection(string connStr)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Tự động tạo Database QLDatLichDichVu, các bảng và dữ liệu mẫu nếu người dùng chưa chạy script SQL
        /// </summary>
        private static void CreateDatabaseAndSeed(string masterConnStr, string dbConnStr)
        {
            using (SqlConnection masterConn = new SqlConnection(masterConnStr))
            {
                masterConn.Open();
                string createDbSql = @"
                    IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'QLDatLichDichVu')
                    BEGIN
                        CREATE DATABASE QLDatLichDichVu;
                    END";
                using (SqlCommand cmd = new SqlCommand(createDbSql, masterConn))
                {
                    cmd.ExecuteNonQuery();
                }
            }

            // Chờ SQL Server kích hoạt DB vừa tạo
            System.Threading.Thread.Sleep(500);

            using (SqlConnection dbConn = new SqlConnection(dbConnStr))
            {
                dbConn.Open();
                string schemaAndSeedSql = @"
                IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND type in (N'U'))
                BEGIN
                    CREATE TABLE Users (
                        UserID INT IDENTITY(1,1) PRIMARY KEY,
                        Username VARCHAR(50) NOT NULL UNIQUE,
                        Password VARCHAR(100) NOT NULL,
                        FullName NVARCHAR(100) NOT NULL,
                        Email VARCHAR(100) NOT NULL,
                        Phone VARCHAR(20) NOT NULL,
                        Role VARCHAR(20) NOT NULL DEFAULT 'Customer',
                        IsActive BIT NOT NULL DEFAULT 1,
                        CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
                    );

                    CREATE TABLE Categories (
                        CategoryID INT IDENTITY(1,1) PRIMARY KEY,
                        CategoryName NVARCHAR(100) NOT NULL,
                        Description NVARCHAR(300) NULL
                    );

                    CREATE TABLE Services (
                        ServiceID INT IDENTITY(1,1) PRIMARY KEY,
                        CategoryID INT NOT NULL,
                        ServiceName NVARCHAR(150) NOT NULL,
                        Price DECIMAL(18,0) NOT NULL,
                        DurationMinutes INT NOT NULL,
                        ShortDesc NVARCHAR(250) NOT NULL,
                        DetailDesc NVARCHAR(MAX) NULL,
                        BadgeText NVARCHAR(50) NULL,
                        IsActive BIT NOT NULL DEFAULT 1,
                        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
                        CONSTRAINT FK_Services_Categories FOREIGN KEY (CategoryID) REFERENCES Categories(CategoryID)
                    );

                    CREATE TABLE Bookings (
                        BookingID INT IDENTITY(1,1) PRIMARY KEY,
                        UserID INT NOT NULL,
                        ServiceID INT NOT NULL,
                        CustomerName NVARCHAR(100) NOT NULL,
                        CustomerPhone VARCHAR(20) NOT NULL,
                        BookingDate DATE NOT NULL,
                        TimeSlot VARCHAR(20) NOT NULL,
                        StaffName NVARCHAR(100) NULL,
                        GuestCount INT NOT NULL DEFAULT 1,
                        TotalPrice DECIMAL(18,0) NOT NULL,
                        Notes NVARCHAR(500) NULL,
                        Status NVARCHAR(50) NOT NULL DEFAULT N'Chờ xác nhận',
                        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
                        CONSTRAINT FK_Bookings_Users FOREIGN KEY (UserID) REFERENCES Users(UserID),
                        CONSTRAINT FK_Bookings_Services FOREIGN KEY (ServiceID) REFERENCES Services(ServiceID)
                    );

                    INSERT INTO Users (Username, Password, FullName, Email, Phone, Role, IsActive) VALUES
                    ('admin', '123456', N'Nguyễn Quản Trị (Admin)', 'admin@aurasalon.vn', '0901234567', 'Admin', 1),
                    ('khach1', '123456', N'Trần Thị Thu Nga', 'thunga@gmail.com', '0912345678', 'Customer', 1),
                    ('khach2', '123456', N'Lê Minh Tuấn', 'minhtuan@gmail.com', '0987654321', 'Customer', 1),
                    ('khach3', '123456', N'Phạm Hoàng Hương', 'hoanghuong@gmail.com', '0933445566', 'Customer', 1);

                    INSERT INTO Categories (CategoryName, Description) VALUES
                    (N'Cắt & Tạo mẫu tóc', N'Dịch vụ cắt, gội, sấy tạo kiểu, uốn và nhuộm tóc chuyên nghiệp'),
                    (N'Chăm sóc da & Facial', N'Làm sạch sâu, cấp ẩm, trẻ hóa làn da với mỹ phẩm thiên nhiên'),
                    (N'Massage & Thư giãn Body', N'Massage trị liệu cổ vai gáy, đá nóng giải tỏa căng thẳng'),
                    (N'Chăm sóc Móng & Nail Art', N'Cắt da, sơn gel, đắp móng và thiết kế nail nghệ thuật');

                    INSERT INTO Services (CategoryID, ServiceName, Price, DurationMinutes, ShortDesc, DetailDesc, BadgeText, IsActive) VALUES
                    (1, N'Combo Cắt Gội Tạo Kiểu Hàn Quốc', 180000, 45,
                     N'Tư vấn dáng tóc phù hợp khuôn mặt, cắt tạo kiểu, gội đầu massage và sấy tạo phồng.',
                     N'Bước 1: Chuyên viên tư vấn kiểu tóc theo khuôn mặt.\nBước 2: Gội đầu làm sạch với dầu gội thảo dược.\nBước 3: Cắt tạo kiểu chuẩn form Hàn Quốc.\nBước 4: Sấy tạo kiểu và xịt dưỡng bóng tóc.',
                     N'Bán chạy', 1),
                    (1, N'Uốn Sóng Nước / Layer Cao Cấp', 550000, 120,
                     N'Uốn tóc công nghệ nhiệt lạnh giữ nếp bền đẹp, tặng kèm hấp phục hồi collagen.',
                     N'Bước 1: Kiểm tra chất tóc và tỉa form layer.\nBước 2: Bôi dưỡng chất bảo vệ tóc trước khi mềm hóa.\nBước 3: Uốn trục nhiệt chuẩn sóng lơi tự nhiên.\nBước 4: Hấp phục hồi Collagen tươi giúp tóc mềm mượt.',
                     N'Hot', 1),
                    (1, N'Gội Đầu Dưỡng Sinh Thảo Dược Cổ Truyền', 150000, 60,
                     N'Gội đầu bằng nước bồ kết, vỏ bưởi, sả chanh kết hợp bấm huyệt đầu - cổ - vai - gáy.',
                     N'Bước 1: Khai thiên môn, ấn huyệt thư giãn vùng đầu.\nBước 2: Rửa mặt và massage nâng cơ mặt.\nBước 3: Gội đầu 2 lần bằng canh thảo dược nấu tươi.\nBước 4: Massage cổ vai gáy và sấy khô dưỡng tóc.',
                     N'Yêu thích', 1),
                    (2, N'Chăm Sóc Da Chuyên Sâu Detox Oxy Tươi', 320000, 75,
                     N'Thanh lọc độc tố, hút bã nhờn, phun oxy tươi cấp ẩm và đắp mặt nạ tảo biển.',
                     N'Bước 1: Tẩy trang và rửa mặt dịu nhẹ.\nBước 2: Tẩy tế bào chết sinh học và xông hơi hút bã nhờn.\nBước 3: Phun Oxy tươi nguyên chất kích thích tuần hoàn da.\nBước 4: Điện di tinh chất HA và đắp mặt nạ tảo xoắn.',
                     N'Nổi bật', 1),
                    (2, N'Liệu Trình Cấp Ẩm Phục Hồi Da Vitamin C', 280000, 60,
                     N'Làm sáng da xỉn màu, mờ thâm và tăng sinh collagen nhờ điện di Vitamin C tươi.',
                     N'Bước 1: Làm sạch sâu 3 bước chuẩn y khoa.\nBước 2: Massage nâng cơ mặt 15 phút.\nBước 3: Điện di lạnh tinh chất Vitamin C tươi.\nBước 4: Chiếu ánh sáng sinh học Omega Light và thoa kem chống nắng.',
                     N'Mới', 1),
                    (3, N'Massage Trị Liệu Cổ Vai Gáy & Đá Nóng', 250000, 60,
                     N'Đánh tan đau mỏi cổ vai gáy cho dân văn phòng bằng kỹ thuật ấn huyệt và chườm đá bazan.',
                     N'Bước 1: Ngâm chân thảo dược muối hồng Himalaya.\nBước 2: Khởi động làm mềm cơ vùng lưng, cổ, vai, gáy.\nBước 3: Ấn huyệt đả thông kinh lạc và miết đá nóng núi lửa.\nBước 4: Chườm túi thảo mộc nóng và thưởng thức trà hoa cúc.',
                     N'Bán chạy', 1),
                    (3, N'Massage Toàn Thân Tinh Dầu Thảo Mộc Aroma', 390000, 90,
                     N'Thư giãn toàn thân với tinh dầu thiên nhiên oải hương/sả chanh, phục hồi năng lượng.',
                     N'Bước 1: Tắm tráng thư giãn và xông hơi ướt 10 phút.\nBước 2: Massage toàn thân với tinh dầu thiên nhiên nguyên chất.\nBước 3: Chườm đá nóng dọc sống lưng và lòng bàn chân.\nBước 4: Lau khăn ấm và dùng trà gừng mật ong.',
                     N'Cao cấp', 1),
                    (4, N'Combo Cắt Da + Sơn Gel Hàn Quốc Bền Đẹp', 160000, 50,
                     N'Chăm sóc móng tay/chân, nhặt da sạch êm và sơn gel chính hãng hơn 200 màu lựa chọn.',
                     N'Bước 1: Ngâm mềm da tay/chân và cắt tỉa form móng.\nBước 2: Nhặt da chuyên nghiệp, dưỡng viền móng.\nBước 3: Sơn liên kết, sơn màu gel 2 lớp và phủ bóng Top Coat.\nBước 4: Thoa dầu dưỡng viền móng và kem dưỡng da tay.',
                     N'Phổ biến', 1);

                    INSERT INTO Bookings (UserID, ServiceID, CustomerName, CustomerPhone, BookingDate, TimeSlot, StaffName, GuestCount, TotalPrice, Notes, Status) VALUES
                    (2, 1, N'Trần Thị Thu Nga', '0912345678', CAST(GETDATE() AS DATE), '09:00', N'Chuyên viên Minh Anh', 1, 180000, N'Mình muốn cắt tỉa mái bay Hàn Quốc', N'Đã xác nhận'),
                    (2, 3, N'Trần Thị Thu Nga', '0912345678', DATEADD(DAY, 1, CAST(GETDATE() AS DATE)), '15:30', N'Chuyên viên Lan Hương', 2, 300000, N'Đi 2 người cùng bạn, chuẩn bị giúp 2 giường cạnh nhau', N'Chờ xác nhận'),
                    (3, 6, N'Lê Minh Tuấn', '0987654321', DATEADD(DAY, 2, CAST(GETDATE() AS DATE)), '17:00', N'Chuyên viên Hoàng Nam', 1, 250000, N'Đau mỏi vai gáy bên phải nhiều', N'Chờ xác nhận'),
                    (4, 4, N'Phạm Hoàng Hương', '0933445566', DATEADD(DAY, -1, CAST(GETDATE() AS DATE)), '10:30', N'Chuyên viên Minh Anh', 1, 320000, N'Da nhạy cảm, dùng sản phẩm dịu nhẹ', N'Hoàn thành');
                END";
                using (SqlCommand cmd = new SqlCommand(schemaAndSeedSql, dbConn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Thực thi câu lệnh SELECT và trả về bảng dữ liệu DataTable
        /// </summary>
        public static DataTable ExecuteQuery(string sql, params SqlParameter[] parameters)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(GetConnectionString()))
            {
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    if (parameters != null && parameters.Length > 0)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }

        /// <summary>
        /// Thực thi câu lệnh INSERT, UPDATE, DELETE và trả về số dòng bị ảnh hưởng
        /// </summary>
        public static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    if (parameters != null && parameters.Length > 0)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Thực thi câu lệnh trả về 1 giá trị đơn (COUNT, SUM, MAX...)
        /// </summary>
        public static object ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    if (parameters != null && parameters.Length > 0)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    return cmd.ExecuteScalar();
                }
            }
        }
    }
}
