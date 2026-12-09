-- ============================================================================
-- BÀI TẬP LỚN MÔN LẬP TRÌNH WEB CĂN BẢN
-- ĐỀ TÀI: WEBSITE ĐẶT LỊCH VÀ QUẢN LÝ DỊCH VỤ CHO CƠ SỞ KINH DOANH (AURA SPA & SALON)
-- HỆ QUẢN TRỊ CSDL: MICROSOFT SQL SERVER
-- ============================================================================

USE master;
GO

IF EXISTS (SELECT name FROM sys.databases WHERE name = N'QLDatLichDichVu')
BEGIN
    ALTER DATABASE QLDatLichDichVu SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QLDatLichDichVu;
END
GO

CREATE DATABASE QLDatLichDichVu;
GO

USE QLDatLichDichVu;
GO

-- ============================================================================
-- 1. BẢNG USERS (NGƯỜI DÙNG & PHÂN QUYỀN: Admin / Customer)
-- ============================================================================
CREATE TABLE Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Username VARCHAR(50) NOT NULL UNIQUE,
    Password VARCHAR(100) NOT NULL,
    FullName NVARCHAR(100) NOT NULL,
    Email VARCHAR(100) NOT NULL,
    Phone VARCHAR(20) NOT NULL,
    Role VARCHAR(20) NOT NULL DEFAULT 'Customer', -- 'Admin' hoặc 'Customer'
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- ============================================================================
-- 2. BẢNG CATEGORIES (DANH MỤC DỊCH VỤ)
-- ============================================================================
CREATE TABLE Categories (
    CategoryID INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL,
    Description NVARCHAR(300) NULL
);
GO

-- ============================================================================
-- 3. BẢNG SERVICES (DỊCH VỤ CỦA CƠ SỞ KINH DOANH)
-- ============================================================================
CREATE TABLE Services (
    ServiceID INT IDENTITY(1,1) PRIMARY KEY,
    CategoryID INT NOT NULL,
    ServiceName NVARCHAR(150) NOT NULL,
    Price DECIMAL(18,0) NOT NULL,          -- Giá dịch vụ (VNĐ)
    DurationMinutes INT NOT NULL,          -- Thời lượng thực hiện (phút)
    ShortDesc NVARCHAR(250) NOT NULL,      -- Mô tả ngắn
    DetailDesc NVARCHAR(MAX) NULL,         -- Quy trình / Mô tả chi tiết
    BadgeText NVARCHAR(50) NULL,           -- Nhãn nổi bật (Hot, Best Seller, Mới...)
    IsActive BIT NOT NULL DEFAULT 1,       -- 1: Đang phục vụ, 0: Tạm ngưng
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Services_Categories FOREIGN KEY (CategoryID) REFERENCES Categories(CategoryID)
);
GO

-- ============================================================================
-- 4. BẢNG BOOKINGS (LỊCH HẸN ĐẶT DỊCH VỤ)
-- ============================================================================
CREATE TABLE Bookings (
    BookingID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL,
    ServiceID INT NOT NULL,
    CustomerName NVARCHAR(100) NOT NULL,
    CustomerPhone VARCHAR(20) NOT NULL,
    BookingDate DATE NOT NULL,             -- Ngày hẹn
    TimeSlot VARCHAR(20) NOT NULL,         -- Khung giờ hẹn (VD: '09:00', '10:30', '14:00'...)
    StaffName NVARCHAR(100) NULL,          -- Chuyên viên phụ trách
    GuestCount INT NOT NULL DEFAULT 1,     -- Số lượng khách
    TotalPrice DECIMAL(18,0) NOT NULL,     -- Tổng tiền dự kiến
    Notes NVARCHAR(500) NULL,              -- Ghi chú của khách hàng
    Status NVARCHAR(50) NOT NULL DEFAULT N'Chờ xác nhận', -- 'Chờ xác nhận', 'Đã xác nhận', 'Hoàn thành', 'Đã hủy'
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Bookings_Users FOREIGN KEY (UserID) REFERENCES Users(UserID),
    CONSTRAINT FK_Bookings_Services FOREIGN KEY (ServiceID) REFERENCES Services(ServiceID)
);
GO

-- ============================================================================
-- THÊM DỮ LIỆU MẪU (SEED DATA)
-- ============================================================================

-- 1. Tài khoản Quản trị viên (Admin) và Khách hàng (Customer)
INSERT INTO Users (Username, Password, FullName, Email, Phone, Role, IsActive)
VALUES
('admin', '123456', N'Nguyễn Quản Trị (Admin)', 'admin@aurasalon.vn', '0901234567', 'Admin', 1),
('khach1', '123456', N'Trần Thị Thu Nga', 'thunga@gmail.com', '0912345678', 'Customer', 1),
('khach2', '123456', N'Lê Minh Tuấn', 'minhtuan@gmail.com', '0987654321', 'Customer', 1),
('khach3', '123456', N'Phạm Hoàng Hương', 'hoanghuong@gmail.com', '0933445566', 'Customer', 1);
GO

-- 2. Danh mục dịch vụ
INSERT INTO Categories (CategoryName, Description)
VALUES
(N'Cắt & Tạo mẫu tóc', N'Dịch vụ cắt, gội, sấy tạo kiểu, uốn và nhuộm tóc chuyên nghiệp'),
(N'Chăm sóc da & Facial', N'Làm sạch sâu, cấp ẩm, trẻ hóa làn da với mỹ phẩm thiên nhiên'),
(N'Massage & Thư giãn Body', N'Massage trị liệu cổ vai gáy, đá nóng giải tỏa căng thẳng'),
(N'Chăm sóc Móng & Nail Art', N'Cắt da, sơn gel, đắp móng và thiết kế nail nghệ thuật');
GO

-- 3. Danh sách dịch vụ
INSERT INTO Services (CategoryID, ServiceName, Price, DurationMinutes, ShortDesc, DetailDesc, BadgeText, IsActive)
VALUES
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
GO

-- 4. Lịch hẹn mẫu
INSERT INTO Bookings (UserID, ServiceID, CustomerName, CustomerPhone, BookingDate, TimeSlot, StaffName, GuestCount, TotalPrice, Notes, Status)
VALUES
(2, 1, N'Trần Thị Thu Nga', '0912345678', CAST(GETDATE() AS DATE), '09:00', N'Chuyên viên Minh Anh', 1, 180000, N'Mình muốn cắt tỉa mái bay Hàn Quốc', N'Đã xác nhận'),
(2, 3, N'Trần Thị Thu Nga', '0912345678', DATEADD(DAY, 1, CAST(GETDATE() AS DATE)), '15:30', N'Chuyên viên Lan Hương', 2, 300000, N'Đi 2 người cùng bạn, chuẩn bị giúp 2 giường cạnh nhau', N'Chờ xác nhận'),
(3, 6, N'Lê Minh Tuấn', '0987654321', DATEADD(DAY, 2, CAST(GETDATE() AS DATE)), '17:00', N'Chuyên viên Hoàng Nam', 1, 250000, N'Đau mỏi vai gáy bên phải nhiều', N'Chờ xác nhận'),
(4, 4, N'Phạm Hoàng Hương', '0933445566', DATEADD(DAY, -1, CAST(GETDATE() AS DATE)), '10:30', N'Chuyên viên Minh Anh', 1, 320000, N'Da nhạy cảm, dùng sản phẩm dịu nhẹ', N'Hoàn thành');
GO
