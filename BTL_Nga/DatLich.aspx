<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DatLich.aspx.cs" Inherits="BTL_WebDatLich.DatLich" %>
<!DOCTYPE html>
<html lang="vi">
<head>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Đặt Lịch Hẹn Dịch Vụ Trực Tuyến - Aura Spa &amp; Hair Salon</title>
    <meta name="description" content="Đặt lịch hẹn làm tóc, chăm sóc da mặt, massage cổ vai gáy và nail trực tuyến tại Aura Spa & Hair Salon." />
    <link rel="stylesheet" href="Assets/css/style.css?v=2" />
</head>
<body onload="updateBookingSummary()">
    <%= BTL_WebDatLich.DAL.LayoutHelper.RenderHeader("DatLich") %>

    <main>
        <section class="page-banner">
            <div class="container">
                <h1>Đặt Lịch Hẹn Dịch Vụ Trực Tuyến</h1>
                <p>Điền thông tin lịch hẹn bên dưới — Hệ thống tự động tính thời lượng, giờ kết thúc dự kiến và chi phí</p>
            </div>
        </section>

        <section class="container">
            <asp:Literal ID="litMessage" runat="server"></asp:Literal>
            <div id="clientBookingError" class="alert alert-error" style="display:none;"></div>

            <div class="booking-layout">
                <!-- FORM ĐẶT LỊCH -->
                <div class="card-box">
                    <h2 style="margin-bottom: 16px; color: var(--primary-dark);">📝 Thông Tin Đặt Lịch Hẹn</h2>

                    <form method="post" action="DatLich.aspx" onsubmit="return validateBookingForm();">
                        <div class="form-grid">
                            <div class="form-group full-width">
                                <label class="form-label" for="ddlService">Chọn dịch vụ muốn đặt <span class="req">*</span></label>
                                <select id="ddlService" name="ddlService" class="form-control" onchange="updateBookingSummary()">
                                    <asp:Literal ID="litServiceOptions" runat="server"></asp:Literal>
                                </select>
                            </div>

                            <div class="form-group">
                                <label class="form-label" for="txtCustomerName">Họ và tên khách hàng <span class="req">*</span></label>
                                <input type="text" id="txtCustomerName" name="txtCustomerName" class="form-control" value="<asp:Literal ID='litDefaultName' runat='server'></asp:Literal>" placeholder="Nhập họ tên của bạn" />
                            </div>

                            <div class="form-group">
                                <label class="form-label" for="txtCustomerPhone">Số điện thoại liên hệ (10 số) <span class="req">*</span></label>
                                <input type="text" id="txtCustomerPhone" name="txtCustomerPhone" class="form-control" value="<asp:Literal ID='litDefaultPhone' runat='server'></asp:Literal>" placeholder="VD: 0912345678" />
                            </div>

                            <div class="form-group">
                                <label class="form-label" for="txtBookingDate">Ngày hẹn đến cơ sở <span class="req">*</span></label>
                                <input type="date" id="txtBookingDate" name="txtBookingDate" class="form-control" value="<asp:Literal ID='litDefaultDate' runat='server'></asp:Literal>" onchange="updateBookingSummary()" />
                            </div>

                            <div class="form-group">
                                <label class="form-label" for="ddlTimeSlot">Khung giờ bắt đầu <span class="req">*</span></label>
                                <select id="ddlTimeSlot" name="ddlTimeSlot" class="form-control" onchange="updateBookingSummary()">
                                    <option value="08:30">08:30 (Ca sáng)</option>
                                    <option value="09:00" selected="selected">09:00 (Ca sáng)</option>
                                    <option value="10:00">10:00 (Ca sáng)</option>
                                    <option value="11:00">11:00 (Ca trưa)</option>
                                    <option value="13:30">13:30 (Ca chiều)</option>
                                    <option value="14:30">14:30 (Ca chiều)</option>
                                    <option value="15:30">15:30 (Ca chiều)</option>
                                    <option value="16:30">16:30 (Ca chiều)</option>
                                    <option value="17:30">17:30 (Ca tối)</option>
                                    <option value="18:30">18:30 (Ca tối)</option>
                                    <option value="19:30">19:30 (Ca tối)</option>
                                </select>
                            </div>

                            <div class="form-group">
                                <label class="form-label" for="ddlStaffName">Chọn chuyên viên phụ trách</label>
                                <select id="ddlStaffName" name="ddlStaffName" class="form-control">
                                    <option value="Cơ sở tự sắp xếp">Để cơ sở tự sắp xếp chuyên viên tốt nhất</option>
                                    <option value="Chuyên viên Minh Anh">Chuyên viên Minh Anh (Tóc &amp; Da)</option>
                                    <option value="Chuyên viên Lan Hương">Chuyên viên Lan Hương (Dưỡng sinh &amp; Spa)</option>
                                    <option value="Chuyên viên Hoàng Nam">Chuyên viên Hoàng Nam (Tạo mẫu tóc &amp; Massage)</option>
                                    <option value="Chuyên viên Thu Hà">Chuyên viên Thu Hà (Nail Art &amp; Chăm sóc da)</option>
                                </select>
                            </div>

                            <div class="form-group">
                                <label class="form-label" for="ddlGuestCount">Số lượng khách</label>
                                <select id="ddlGuestCount" name="ddlGuestCount" class="form-control" onchange="updateBookingSummary()">
                                    <option value="1">1 khách (Tiêu chuẩn)</option>
                                    <option value="2">2 khách (Ưu đãi giảm 5%)</option>
                                    <option value="3">3 khách (Ưu đãi giảm 10%)</option>
                                    <option value="4">4 khách (Ưu đãi giảm 10%)</option>
                                </select>
                            </div>

                            <div class="form-group full-width">
                                <label class="form-label" for="txtNotes">Ghi chú yêu cầu thêm (nếu có)</label>
                                <textarea id="txtNotes" name="txtNotes" rows="3" class="form-control" placeholder="VD: Da nhạy cảm, muốn ngồi gần nhau, yêu cầu kiểu tóc..."></textarea>
                            </div>
                        </div>

                        <button type="submit" class="btn btn-primary btn-block">✅ Xác nhận gửi yêu cầu đặt lịch</button>
                    </form>
                </div>

                <!-- KHUNG TÓM TẮT TỰ ĐỘNG TÍNH TOÁN BẰNG JAVASCRIPT PHÍA CLIENT -->
                <aside class="summary-box">
                    <h3 style="color: var(--primary-dark); margin-bottom: 12px;">📋 Tóm Tắt Phiếu Đặt Lịch</h3>
                    <p style="font-size: 13px; color: var(--text-muted); margin-bottom: 14px;">
                        Tự động tính toán tức thời bằng JavaScript phía Client khi bạn thay đổi lựa chọn:
                    </p>

                    <div class="summary-row">
                        <span>Dịch vụ đã chọn:</span>
                        <strong id="sumServiceName" style="text-align:right; max-width: 60%;">--</strong>
                    </div>
                    <div class="summary-row">
                        <span>Đơn giá niêm yết:</span>
                        <strong id="sumUnitPrice">0 VNĐ</strong>
                    </div>
                    <div class="summary-row">
                        <span>Thời lượng liệu trình:</span>
                        <strong id="sumDuration">0 phút</strong>
                    </div>
                    <div class="summary-row">
                        <span>Thời gian dự kiến:</span>
                        <strong id="sumDateTime" style="text-align:right;">--</strong>
                    </div>
                    <div class="summary-row">
                        <span>Số lượng khách:</span>
                        <strong id="sumGuests">1 khách</strong>
                    </div>

                    <div class="summary-total">
                        <span>Tổng thanh toán dự kiến:</span>
                        <span id="sumTotalPrice">0 VNĐ</span>
                    </div>

                    <div style="margin-top: 16px; font-size: 13px; color: var(--text-muted); background: #fff; padding: 12px; border-radius: 8px; border: 1px solid var(--border-color);">
                        💡 <strong>Lưu ý:</strong> Bạn chỉ thanh toán tại quầy sau khi đã trải nghiệm xong dịch vụ. Có thể hủy lịch miễn phí trước giờ hẹn.
                    </div>
                </aside>
            </div>
        </section>
    </main>

    <%= BTL_WebDatLich.DAL.LayoutHelper.RenderFooter() %>
    <script src="Assets/js/main.js"></script>
</body>
</html>
