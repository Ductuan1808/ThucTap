<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="QuanLyDichVu.aspx.cs" Inherits="BTL_WebDatLich.Admin.QuanLyDichVu" %>
<!DOCTYPE html>
<html lang="vi">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Quản Lý Dịch Vụ &amp; Bảng Giá - Aura Spa &amp; Salon Admin</title>
    <link rel="stylesheet" href="../Assets/css/style.css?v=2" />
</head>
<body>
    <div class="admin-wrapper">
        <%= BTL_WebDatLich.DAL.LayoutHelper.RenderAdminSidebar("QuanLyDichVu") %>

        <main class="admin-main">
            <div class="admin-header">
                <div>
                    <h1>💆 Quản Lý Danh Mục &amp; Dịch Vụ</h1>
                    <p style="color: var(--text-muted);">Thêm dịch vụ mới, cập nhật bảng giá, thời lượng hoặc tạm ngưng/kích hoạt dịch vụ</p>
                </div>
            </div>

            <asp:Literal ID="litMessage" runat="server"></asp:Literal>
            <div id="clientAdminServiceError" class="alert alert-error" style="display:none;"></div>

            <!-- FORM THÊM / SỬA DỊCH VỤ -->
            <div class="card-box">
                <h2 style="margin-bottom: 14px; color: var(--primary-dark);">
                    <asp:Literal ID="litFormTitle" runat="server"></asp:Literal>
                </h2>

                <form method="post" action="QuanLyDichVu.aspx" onsubmit="return validateServiceAdminForm();">
                    <input type="hidden" name="hdnServiceID" value="<asp:Literal ID='litEditID' runat='server'></asp:Literal>" />

                    <div class="form-grid">
                        <div class="form-group">
                            <label class="form-label" for="txtServiceName">Tên dịch vụ <span class="req">*</span></label>
                            <input type="text" id="txtServiceName" name="txtServiceName" class="form-control" placeholder="VD: Gội Đầu Dưỡng Sinh Thảo Dược" value="<asp:Literal ID='litEditName' runat='server'></asp:Literal>" />
                        </div>

                        <div class="form-group">
                            <label class="form-label" for="ddlCategoryID">Danh mục dịch vụ <span class="req">*</span></label>
                            <select id="ddlCategoryID" name="ddlCategoryID" class="form-control">
                                <asp:Literal ID="litCategoryOptions" runat="server"></asp:Literal>
                            </select>
                        </div>

                        <div class="form-group">
                            <label class="form-label" for="txtPrice">Giá niêm yết (VNĐ) <span class="req">*</span></label>
                            <input type="number" id="txtPrice" name="txtPrice" class="form-control" placeholder="VD: 250000" value="<asp:Literal ID='litEditPrice' runat='server'></asp:Literal>" />
                        </div>

                        <div class="form-group">
                            <label class="form-label" for="txtDuration">Thời lượng thực hiện (phút) <span class="req">*</span></label>
                            <input type="number" id="txtDuration" name="txtDuration" class="form-control" placeholder="Từ 15 đến 360 phút" value="<asp:Literal ID='litEditDuration' runat='server'></asp:Literal>" />
                        </div>

                        <div class="form-group">
                            <label class="form-label" for="txtBadge">Nhãn nổi bật (Tùy chọn)</label>
                            <input type="text" id="txtBadge" name="txtBadge" class="form-control" placeholder="VD: Bán chạy, Hot, Mới..." value="<asp:Literal ID='litEditBadge' runat='server'></asp:Literal>" />
                        </div>

                        <div class="form-group">
                            <label class="form-label" for="ddlIsActive">Trạng thái phục vụ</label>
                            <select id="ddlIsActive" name="ddlIsActive" class="form-control">
                                <asp:Literal ID="litActiveOptions" runat="server"></asp:Literal>
                            </select>
                        </div>

                        <div class="form-group full-width">
                            <label class="form-label" for="txtShortDesc">Mô tả ngắn <span class="req">*</span></label>
                            <input type="text" id="txtShortDesc" name="txtShortDesc" class="form-control" placeholder="Tóm tắt lợi ích của dịch vụ trong 1-2 câu" value="<asp:Literal ID='litEditShortDesc' runat='server'></asp:Literal>" />
                        </div>

                        <div class="form-group full-width">
                            <label class="form-label" for="txtDetailDesc">Quy trình thực hiện chi tiết (Mỗi bước 1 dòng)</label>
                            <textarea id="txtDetailDesc" name="txtDetailDesc" rows="4" class="form-control" placeholder="Bước 1: ...&#10;Bước 2: ..."><asp:Literal ID="litEditDetailDesc" runat="server"></asp:Literal></textarea>
                        </div>
                    </div>

                    <div style="display:flex; gap:10px;">
                        <button type="submit" class="btn btn-primary">💾 Lưu thông tin dịch vụ</button>
                        <a href="QuanLyDichVu.aspx" class="btn btn-outline">Hủy / Nhập mới</a>
                    </div>
                </form>
            </div>

            <!-- BẢNG DANH SÁCH DỊCH VỤ -->
            <div class="card-box">
                <h2 style="margin-bottom: 14px;">📋 Danh Sách Toàn Bộ Dịch Vụ Trong CSDL</h2>
                <div class="table-responsive">
                    <table class="data-table">
                        <thead>
                            <tr>
                                <th>Mã DV</th>
                                <th>Tên dịch vụ</th>
                                <th>Danh mục</th>
                                <th>Giá (VNĐ)</th>
                                <th>Thời lượng</th>
                                <th>Nhãn</th>
                                <th>Trạng thái</th>
                                <th>Thao tác</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Literal ID="litServiceTable" runat="server"></asp:Literal>
                        </tbody>
                    </table>
                </div>
            </div>
        </main>
    </div>
    <script src="../Assets/js/main.js"></script>
</body>
</html>
