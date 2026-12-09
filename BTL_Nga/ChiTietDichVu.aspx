<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ChiTietDichVu.aspx.cs" Inherits="BTL_WebDatLich.ChiTietDichVu" %>
<!DOCTYPE html>
<html lang="vi">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Chi Tiết Dịch Vụ &amp; Quy Trình Thực Hiện - Aura Spa &amp; Hair Salon</title>
    <meta name="description" content="Xem chi tiết quy trình thực hiện, thời lượng, giá dịch vụ và ước tính chi phí ưu đãi nhóm tại Aura Spa & Hair Salon." />
    <link rel="stylesheet" href="Assets/css/style.css?v=2" />
</head>
<body>
    <%= BTL_WebDatLich.DAL.LayoutHelper.RenderHeader("DichVu") %>

    <main>
        <section class="page-banner">
            <div class="container">
                <h1>Thông Tin Chi Tiết Dịch Vụ</h1>
                <p><a href="DichVu.aspx" style="color:#ffd8e6;">← Quay lại danh sách dịch vụ</a></p>
            </div>
        </section>

        <section class="container">
            <asp:Literal ID="litServiceDetail" runat="server"></asp:Literal>

            <!-- DỊCH VỤ LIÊN QUAN CÙNG DANH MỤC -->
            <div style="margin-top: 40px;">
                <h2 style="margin-bottom: 18px; color: var(--primary-dark);">Các Dịch Vụ Khác Bạn Có Thể Quan Tâm</h2>
                <div class="services-grid">
                    <asp:Literal ID="litRelatedServices" runat="server"></asp:Literal>
                </div>
            </div>
        </section>
    </main>

    <%= BTL_WebDatLich.DAL.LayoutHelper.RenderFooter() %>
    <script src="Assets/js/main.js"></script>
</body>
</html>
