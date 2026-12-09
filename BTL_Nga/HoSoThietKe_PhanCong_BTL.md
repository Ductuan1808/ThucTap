# HỒ SƠ THIẾT KẾ GIAO DIỆN, PHÂN CÔNG NHÓM 3 SV & HƯỚNG DẪN CHẠY TRÊN VISUAL STUDIO TÍM
**Môn học:** Lập trình Web Căn bản  
**Đề tài:** Website Đặt lịch và Quản lý Dịch vụ cho 1 Cơ sở Kinh doanh (**Aura Spa & Hair Salon**)  
**Công nghệ:** HTML5, CSS3 thuần, JavaScript thuần (Vanilla JS), ASP.NET Web Forms (.NET Framework 4.7.2), CSDL Microsoft SQL Server + Text File (`~/App_Data/*.txt`).

---

## 1. HỒ SƠ THIẾT KẾ GIAO DIỆN (CHỨNG MINH TỰ THIẾT KẾ - RESPONSIVE - SEO)

### 1.1. Bảng màu (Color Palette) & Font chữ
- **Màu chủ đạo (`--primary`):** `#8e3a59` (Đỏ mận Rose Plum sang trọng, phù hợp ngành Spa & Salon).
- **Màu nhấn (`--accent`):** `#d49a6a` (Vàng đồng ấm).
- **Màu nền (`--bg-body`):** `#faf8f6` (Kem sáng dịu mắt).
- **Font chữ:** `"Segoe UI", Roboto, Arial, sans-serif` hỗ trợ tiếng Việt rõ nét.
- **File nguồn tự thiết kế:** `Assets/css/style.css` (100% tự viết bằng CSS3 Flexbox & CSS Grid, không sử dụng thư viện Bootstrap hay template có sẵn).

### 1.2. Sơ đồ bố cục (Wireframe)
```text
+-----------------------------------------------------------------------+
| TOPBAR: Địa chỉ | Hotline | Xin chào [Session] | Đăng nhập / Đăng xuất |
+-----------------------------------------------------------------------+
| HEADER: [Logo AURA SPA & SALON]   Trang chủ | Dịch vụ | Đặt lịch | ... |
+-----------------------------------------------------------------------+
| HERO BANNER / PAGE BANNER (Tiêu đề H1 chuẩn SEO + Đặt lịch nhanh)     |
+-----------------------------------------------------------------------+
| MAIN CONTENT (CSS Grid 3 cột cho Dịch vụ / 2 cột cho Đặt lịch + Tóm tắt)|
| +-------------------+  +-------------------+  +-------------------+   |
| | Card Dịch vụ 1    |  | Card Dịch vụ 2    |  | Card Dịch vụ 3    |   |
| | Giá - Thời lượng  |  | Giá - Thời lượng  |  | Giá - Thời lượng  |   |
| | [Chi tiết] [Đặt]  |  | [Chi tiết] [Đặt]  |  | [Chi tiết] [Đặt]  |   |
| +-------------------+  +-------------------+  +-------------------+   |
+-----------------------------------------------------------------------+
| FOOTER: Thông tin cơ sở | Liên kết | Đang online & Tổng truy cập (App)|
+-----------------------------------------------------------------------+
```

### 1.3. Tiêu chuẩn Responsive & SEO đã áp dụng
- **Responsive Design (`Assets/css/style.css`):**
  - **Desktop (`> 992px`):** Lưới dịch vụ 3 cột (`.services-grid`), bố cục đặt lịch 2 cột (`.booking-layout`), trang Admin có Sidebar cố định bên trái (`.admin-wrapper`).
  - **Tablet (`max-width: 992px`):** Lưới dịch vụ tự động co xuống 2 cột, thống kê 2 cột.
  - **Mobile (`max-width: 768px`):** Lưới dịch vụ & form chuyển về 1 cột, menu chính thu gọn thành nút Hamburger (`☰ Menu`) đóng/mở bằng hàm JS `toggleMobileNav()`.
- **Tiêu chuẩn SEO:**
  - Sử dụng đầy đủ thẻ ngữ nghĩa HTML5: `<header>`, `<nav>`, `<main>`, `<section>`, `<article>`, `<aside>`, `<footer>`.
  - Mỗi trang đều có thẻ `<title>` riêng biệt, `<meta name="description">`, `<meta name="keywords">`, `<meta property="og:title">`, `<meta name="viewport">`.
  - Phân cấp tiêu đề chuẩn từ `<h1>` → `<h2>` → `<h3>`.

---

## 2. ĐẶC TẢ XỬ LÝ PHÍA CLIENT (JAVASCRIPT) & XỬ LÝ PHÍA SERVER (ASP.NET)

| Trang chức năng | Yêu cầu tương tác phía Client (`Assets/js/main.js`) | Xử lý phía Server (ASP.NET C# & Đối tượng nội tại) |
| :--- | :--- | :--- |
| **`TrangChu.aspx`** | Đóng/mở menu mobile (`toggleMobileNav`), chọn nhanh dịch vụ & ngày hẹn chuyển sang trang Đặt lịch. | Truy vấn Top 6 dịch vụ nổi bật từ SQL Server; hiển thị số người đang online (`Application["OnlineUsers"]`) và tổng lượt truy cập (`Application["TotalVisits"]`). |
| **`DangKy.aspx`** | Hàm `validateRegisterForm()`: Kiểm tra họ tên >= 3 ký tự, username 4-30 ký tự không dấu cách, định dạng Email, SĐT Việt Nam 10 số bắt đầu bằng `0`, mật khẩu >= 6 ký tự và khớp mật khẩu nhập lại. | Lấy dữ liệu qua `Request.Form`, kiểm tra trùng `Username` trong bảng `Users`, `INSERT` tài khoản mới với `Role = 'Customer'`, ghi log vào file `~/App_Data/SystemLog.txt`. |
| **`DangNhap.aspx`** | Hàm `validateLoginForm()`: Kiểm tra không để trống tài khoản/mật khẩu; hàm `togglePasswordVisibility()` ẩn/hiện mật khẩu. | Kiểm tra tài khoản trong bảng `Users`, lưu `Session["UserID"]`, `Session["Username"]`, `Session["FullName"]`, `Session["Role"]`. Phân quyền điều hướng (`Admin` → `Admin/Dashboard.aspx`, `Customer` → `TrangChu.aspx`). |
| **`DichVu.aspx`** | Hàm `filterServicesClient()`: Tìm kiếm tức thời (Live Search) theo tên/mô tả dịch vụ, lọc theo danh mục và sắp xếp giá tăng/giảm dần ngay trên trình duyệt không cần tải lại trang. | Truy vấn danh mục `Categories` và danh sách `Services` đang hoạt động từ SQL Server. |
| **`ChiTietDichVu.aspx`** | Hàm `calculateDetailEstimate()`: Tự động tính nhẩm tổng chi phí khi khách chọn đi nhóm 1–4 người (giảm 5% cho 2 người, giảm 10% cho 3–4 người). | Đọc mã dịch vụ qua `Request.QueryString["id"]`, truy vấn chi tiết quy trình thực hiện và 3 dịch vụ liên quan cùng danh mục. |
| **`DatLich.aspx`** | Hàm `updateBookingSummary()`: Tự động cập nhật đơn giá, thời lượng (phút), **tính giờ kết thúc dự kiến** từ giờ bắt đầu + thời lượng, và tính tổng tiền sau ưu đãi nhóm. Hàm `validateBookingForm()`: Chặn chọn ngày hẹn trong quá khứ, kiểm tra SĐT 10 số. | Kiểm tra đăng nhập qua `Session["UserID"]`, kiểm tra trùng ngày & khung giờ hẹn của khách, lưu vào bảng `Bookings` (SQL Server) và ghi lịch sử vào file text `~/App_Data/BookingHistory.txt`. |
| **`LichHenCuaToi.aspx`** | Hàm `filterMyBookingsClient()`: Lọc bảng lịch hẹn theo trạng thái; hộp thoại `confirm()` xác nhận trước khi hủy lịch. | Truy vấn lịch hẹn theo `Session["UserID"]`, cho phép khách hủy lịch khi trạng thái đang là `Chờ xác nhận`. |
| **`Admin/Dashboard.aspx`** | Hiển thị trực quan thẻ số liệu và khung cuộn xem nội dung 2 file text log. | Kiểm tra `Session["Role"] == "Admin"`, thống kê doanh thu/lịch hẹn từ SQL Server, đọc `Application` và đọc nội dung 2 file text `BookingHistory.txt`, `SystemLog.txt` bằng `Server.MapPath`. |
| **`Admin/QuanLyDichVu.aspx`** | Hàm `validateServiceAdminForm()`: Kiểm tra tên dịch vụ >= 4 ký tự, giá >= 10,000đ, thời lượng 15–360 phút, mô tả ngắn >= 10 ký tự; xác nhận trước khi xóa. | Kiểm tra quyền Admin, thực hiện Thêm mới (`INSERT`), Cập nhật (`UPDATE`), Ẩn/Hiện hoặc Xóa (`DELETE`) dịch vụ trong SQL Server và ghi log file text. |
| **`Admin/QuanLyLichHen.aspx`** | Xác nhận `confirm()` trước khi Hủy hoặc Xóa lịch hẹn. | Lọc lịch hẹn theo từ khóa và trạng thái (`Request.QueryString`), cập nhật trạng thái (`Đã xác nhận`, `Hoàn thành`, `Đã hủy`) và xóa lịch hẹn. |
| **`Admin/QuanLyNguoiDung.aspx`** | Kiểm tra dữ liệu form tạo người dùng mới và xác nhận trước khi đổi quyền / khóa tài khoản. | Quản lý danh sách bảng `Users`, tạo tài khoản mới, đổi quyền `Admin`/`Customer`, khóa/mở khóa tài khoản (chặn tự khóa chính mình). |

---

## 3. BẢNG PHÂN CÔNG NHIỆM VỤ 3 SINH VIÊN TRONG NHÓM
*(Mỗi sinh viên đều tham gia đủ cả 3 phần việc: (2) Thiết kế Giao diện, (3) Xử lý phía Client, (4) Xử lý phía Server)*

| Thành viên | Phần 2: Thiết kế Giao diện (HTML5/CSS3 Responsive & SEO) | Phần 3: Xử lý phía Client (JavaScript) | Phần 4: Xử lý phía Server (ASP.NET C#, SQL Server, File Text, Đối tượng nội tại) |
| :--- | :--- | :--- | :--- |
| **Sinh viên 1** *(Nhóm trưởng)* | Thiết kế khung Layout chung (`Header`, `Footer`, Responsive Menu), giao diện `TrangChu.aspx`, `DangNhap.aspx`, `DangKy.aspx`, `Admin/QuanLyNguoiDung.aspx`. | Viết JS đóng/mở menu mobile (`toggleMobileNav`), ẩn/hiện mật khẩu, kiểm tra hợp lệ form Đăng nhập (`validateLoginForm`) và Đăng ký (`validateRegisterForm`). | Xây dựng `Global.asax` (`Application["TotalVisits"]`, `Application["OnlineUsers"]`), `FileLogHelper.cs` đọc/ghi `VisitCount.txt` & `SystemLog.txt`, xử lý đăng nhập/đăng ký/đăng xuất với `Session`, phân quyền và quản lý người dùng. |
| **Sinh viên 2** | Thiết kế giao diện danh sách dịch vụ `DichVu.aspx`, chi tiết dịch vụ `ChiTietDichVu.aspx` và trang quản trị dịch vụ `Admin/QuanLyDichVu.aspx`. | Viết JS tìm kiếm tức thời (Live Search), lọc theo danh mục & sắp xếp theo giá (`filterServicesClient`), tính nhẩm chi phí nhóm (`calculateDetailEstimate`), validate form Dịch vụ (`validateServiceAdminForm`). | Xây dựng truy vấn danh mục & dịch vụ với SQL Server, xử lý trang Chi tiết dịch vụ qua `Request.QueryString["id"]`, và xử lý CRUD (Thêm/Sửa/Ẩn-Hiện/Xóa) dịch vụ tại `Admin/QuanLyDichVu.aspx.cs`. |
| **Sinh viên 3** | Thiết kế giao diện đặt lịch `DatLich.aspx`, lịch hẹn cá nhân `LichHenCuaToi.aspx`, bảng điều khiển `Admin/Dashboard.aspx` và `Admin/QuanLyLichHen.aspx`. | Viết JS tự động tính tổng tiền, thời lượng & giờ kết thúc dự kiến khi chọn dịch vụ (`updateBookingSummary`), kiểm tra ngày hẹn không ở quá khứ (`validateBookingForm`), lọc bảng lịch hẹn (`filterMyBookingsClient`). | Xử lý nghiệp vụ đặt lịch hẹn vào bảng `Bookings` (SQL Server), kiểm tra trùng khung giờ, ghi file text `BookingHistory.txt`, hủy lịch hẹn cá nhân, thống kê Dashboard và duyệt/hoàn thành/hủy lịch hẹn cho Admin. |

---

## 4. HƯỚNG DẪN CÁCH CHẠY PROJECT TRÊN VISUAL STUDIO TÍM (VISUAL STUDIO 2019 / 2022)

### Bước 1: Chuẩn bị CSDL SQL Server (Tự động hoặc Thủ công)
- **Cách 1 (Tự động 100% — Không cần mở SQL Server Management Studio):**
  - Trong file `DAL/DatabaseHelper.cs`, hệ thống đã được lập trình **tự động dò SQL Server** (`.\SQLEXPRESS`, `(localdb)\MSSQLLocalDB`, `.`, `localhost`) và **tự động tạo CSDL `QLDatLichDichVu` + tạo bảng + thêm dữ liệu mẫu** ngay lần đầu tiên bạn bấm chạy trên Visual Studio!
- **Cách 2 (Chạy script thủ công trên SSMS để xem sơ đồ bảng):**
  1. Mở **SQL Server Management Studio (SSMS)**.
  2. Mở file `Database/QLDatLichDichVu.sql` trong thư mục project.
  3. Bấm **Execute (F5)** để tạo CSDL `QLDatLichDichVu` và dữ liệu mẫu.
  4. *(Tùy chọn)* Nếu tên SQL Server của máy bạn khác `.\SQLEXPRESS`, bạn có thể sửa `Data Source=...` trong file `Web.config` (mặc dù `DatabaseHelper.cs` đã tự động dò giúp bạn).

### Bước 2: Mở và Chạy trên Visual Studio Tím (VS 2019 / VS 2022)
1. Mở **Visual Studio 2019** hoặc **Visual Studio 2022** (biểu tượng Visual Studio màu tím).
2. Chọn **Open a project or solution** (hoặc vào menu **File → Open → Project/Solution...**).
3. Trỏ tới thư mục `BTL_Nga` và chọn file **`BTL_WebDatLich.sln`**, sau đó bấm **Open**.
4. Trên thanh công cụ của Visual Studio, bấm tổ hợp phím **`Ctrl + Shift + B`** (hoặc **Build → Build Solution**) để biên dịch project.
5. Bấm phím **`F5`** hoặc **`Ctrl + F5`** (nút tam giác màu xanh **IIS Express** trên thanh công cụ) để chạy website trên trình duyệt!

### Bước 3: Tài khoản đăng nhập để chạy thử & bảo vệ BTL
- **Tài khoản Quản trị viên (Admin):**
  - Tên đăng nhập: `admin`
  - Mật khẩu: `123456`
  - *(Sau khi đăng nhập sẽ vào thẳng `Admin/Dashboard.aspx` để quản lý lịch hẹn, quản lý dịch vụ, quản lý người dùng và xem nội dung File Text Log trên Server).*
- **Tài khoản Khách hàng (Customer):**
  - Tên đăng nhập: `khach1` (hoặc `khach2`, hoặc tự đăng ký mới tại trang `DangKy.aspx`)
  - Mật khẩu: `123456`
  - *(Dùng để trải nghiệm đặt lịch tại `DatLich.aspx` và xem/hủy lịch hẹn tại `LichHenCuaToi.aspx`).*
