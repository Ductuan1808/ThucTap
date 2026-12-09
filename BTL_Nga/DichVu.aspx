<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DichVu.aspx.cs" Inherits="BTL_WebDatLich.DichVu" %>
<!DOCTYPE html>
<html lang="vi">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Danh Sách Dịch Vụ &amp; Bảng Giá - Aura Spa &amp; Hair Salon</title>
    <meta name="description" content="Bảng giá niêm yết các dịch vụ cắt tạo mẫu tóc, gội đầu dưỡng sinh, chăm sóc da mặt, massage body và làm nail tại Aura Spa & Hair Salon." />
    <link rel="stylesheet" href="Assets/css/style.css?v=2" />
</head>
<body>
    <%= BTL_WebDatLich.DAL.LayoutHelper.RenderHeader("DichVu") %>

    <main>
        <section class="page-banner">
            <div class="container">
                <h1>Danh Sách Dịch Vụ &amp; Bảng Giá Niêm Yết</h1>
                <p>Tìm kiếm, lọc theo danh mục hoặc sắp xếp theo mức giá để lựa chọn liệu trình phù hợp</p>
            </div>
        </section>

        <section class="container">
            <!-- THANH TÌM KIẾM & LỌC TỨC THỜI PHÍA CLIENT (JAVASCRIPT) -->
            <div class="filter-bar">
                <input type="text" id="txtSearchService" class="form-control" placeholder="🔍 Nhập tên dịch vụ cần tìm (VD: gội đầu, massage, cắt tóc...)" oninput="filterServicesClient()" />

                <select id="ddlFilterCategory" class="form-control" onchange="filterServicesClient()">
                    <option value="0">-- Tất cả danh mục dịch vụ --</option>
                    <asp:Literal ID="litCategoryOptions" runat="server"></asp:Literal>
                </select>

                <select id="ddlSortPrice" class="form-control" onchange="filterServicesClient()">
                    <option value="default">-- Sắp xếp mặc định --</option>
                    <option value="asc">Giá: Từ thấp đến cao</option>
                    <option value="desc">Giá: Từ cao xuống thấp</option>
                </select>
            </div>

            <p id="lblServiceCount" style="margin-bottom: 16px; font-weight: 600; color: var(--text-muted);">
                <asp:Literal ID="litTotalCount" runat="server"></asp:Literal>
            </p>

            <!-- LƯỚI HIỂN THỊ DỊCH VỤ -->
            <div class="services-grid" id="servicesGrid">
                <asp:Literal ID="litServicesList" runat="server"></asp:Literal>
            </div>
        </section>
    </main>

    <%= BTL_WebDatLich.DAL.LayoutHelper.RenderFooter() %>
    <script src="Assets/js/main.js"></script>
</body>
</html>
