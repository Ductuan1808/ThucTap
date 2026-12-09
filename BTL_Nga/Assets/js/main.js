/* ==========================================================================
   XỬ LÝ TƯƠNG TÁC PHÍA CLIENT (VANILLA JAVASCRIPT THUẦN)
   MÔN: LẬP TRÌNH WEB CĂN BẢN - NHÓM 3 SINH VIÊN (SV1, SV2, SV3)
   ========================================================================== */

/* --------------------------------------------------------------------------
   PHẦN 1: SINH VIÊN 1 PHỤ TRÁCH
   - Bật/tắt menu Responsive trên thiết bị di động
   - Kiểm tra dữ liệu (Validate) Form Đăng nhập, Đăng ký, Quản lý Người dùng
   - Ẩn/hiện mật khẩu
   -------------------------------------------------------------------------- */
function toggleMobileNav() {
    var nav = document.getElementById("mainNav");
    if (nav) {
        nav.classList.toggle("open");
    }
}

function togglePasswordVisibility(inputId, btnElement) {
    var input = document.getElementById(inputId);
    if (!input) return;
    if (input.type === "password") {
        input.type = "text";
        if (btnElement) btnElement.textContent = "Ẩn";
    } else {
        input.type = "password";
        if (btnElement) btnElement.textContent = "Hiện";
    }
}

function showClientError(boxId, message) {
    var box = document.getElementById(boxId);
    if (box) {
        box.style.display = "block";
        box.textContent = "⚠️ " + message;
        box.scrollIntoView({ behavior: "smooth", block: "center" });
    } else {
        alert(message);
    }
}

function validateLoginForm() {
    var user = document.getElementById("txtUsername");
    var pass = document.getElementById("txtPassword");

    if (!user || user.value.trim() === "") {
        showClientError("clientLoginError", "Vui lòng nhập Tên đăng nhập!");
        if (user) user.focus();
        return false;
    }
    if (!pass || pass.value.trim() === "") {
        showClientError("clientLoginError", "Vui lòng nhập Mật khẩu!");
        if (pass) pass.focus();
        return false;
    }
    return true;
}

function validateRegisterForm() {
    var fullName = document.getElementById("txtFullName");
    var username = document.getElementById("txtUsername");
    var email = document.getElementById("txtEmail");
    var phone = document.getElementById("txtPhone");
    var pass = document.getElementById("txtPassword");
    var confirmPass = document.getElementById("txtConfirmPassword");

    if (!fullName || fullName.value.trim().length < 3) {
        showClientError("clientRegError", "Họ và tên phải có ít nhất 3 ký tự!");
        if (fullName) fullName.focus();
        return false;
    }

    var userRegex = /^[a-zA-Z0-9_]{4,30}$/;
    if (!username || !userRegex.test(username.value.trim())) {
        showClientError("clientRegError", "Tên đăng nhập gồm 4-30 ký tự chữ hoặc số, không chứa khoảng trắng!");
        if (username) username.focus();
        return false;
    }

    var emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
    if (!email || !emailRegex.test(email.value.trim())) {
        showClientError("clientRegError", "Địa chỉ Email không đúng định dạng (VD: ten@gmail.com)!");
        if (email) email.focus();
        return false;
    }

    var phoneRegex = /^0[0-9]{9}$/;
    if (!phone || !phoneRegex.test(phone.value.trim())) {
        showClientError("clientRegError", "Số điện thoại phải gồm đúng 10 chữ số và bắt đầu bằng số 0!");
        if (phone) phone.focus();
        return false;
    }

    if (!pass || pass.value.length < 6) {
        showClientError("clientRegError", "Mật khẩu phải có từ 6 ký tự trở lên!");
        if (pass) pass.focus();
        return false;
    }

    if (!confirmPass || pass.value !== confirmPass.value) {
        showClientError("clientRegError", "Mật khẩu nhập lại không khớp với mật khẩu đã nhập!");
        if (confirmPass) confirmPass.focus();
        return false;
    }

    return true;
}

/* --------------------------------------------------------------------------
   PHẦN 2: SINH VIÊN 2 PHỤ TRÁCH
   - Tìm kiếm tức thời (Live Search), lọc theo danh mục & sắp xếp giá trên trang Dịch vụ
   - Tính chi phí theo số lượng khách trên trang Chi tiết dịch vụ
   - Kiểm tra dữ liệu (Validate) Form Thêm/Sửa Dịch vụ trong trang Admin
   -------------------------------------------------------------------------- */
function filterServicesClient() {
    var kwInput = document.getElementById("txtSearchService");
    var catSelect = document.getElementById("ddlFilterCategory");
    var sortSelect = document.getElementById("ddlSortPrice");
    var grid = document.getElementById("servicesGrid");
    var countLabel = document.getElementById("lblServiceCount");

    if (!grid) return;

    var keyword = kwInput ? kwInput.value.trim().toLowerCase() : "";
    var categoryId = catSelect ? catSelect.value : "0";
    var sortType = sortSelect ? sortSelect.value : "default";

    var cards = Array.prototype.slice.call(grid.querySelectorAll(".service-card"));
    var visibleCount = 0;

    cards.forEach(function (card) {
        var name = (card.getAttribute("data-name") || "").toLowerCase();
        var desc = (card.getAttribute("data-desc") || "").toLowerCase();
        var cat = card.getAttribute("data-cat") || "0";

        var matchKw = keyword === "" || name.indexOf(keyword) !== -1 || desc.indexOf(keyword) !== -1;
        var matchCat = categoryId === "0" || cat === categoryId;

        if (matchKw && matchCat) {
            card.style.display = "flex";
            visibleCount++;
        } else {
            card.style.display = "none";
        }
    });

    if (sortType === "asc" || sortType === "desc") {
        cards.sort(function (a, b) {
            var priceA = parseFloat(a.getAttribute("data-price") || "0");
            var priceB = parseFloat(b.getAttribute("data-price") || "0");
            return sortType === "asc" ? priceA - priceB : priceB - priceA;
        });
        cards.forEach(function (c) {
            grid.appendChild(c);
        });
    }

    if (countLabel) {
        countLabel.textContent = "Đang hiển thị " + visibleCount + " dịch vụ phù hợp";
    }
}

function calculateDetailEstimate() {
    var priceEl = document.getElementById("hdnBasePrice");
    var guestEl = document.getElementById("ddlEstimateGuests");
    var resultEl = document.getElementById("lblEstimateTotal");
    var discountEl = document.getElementById("lblEstimateDiscount");

    if (!priceEl || !guestEl || !resultEl) return;

    var basePrice = parseFloat(priceEl.value || "0");
    var guests = parseInt(guestEl.value || "1", 10);
    var total = basePrice * guests;
    var discountRate = 0;

    if (guests >= 3) {
        discountRate = 0.10; // Giảm 10% khi đi nhóm từ 3 người
    } else if (guests === 2) {
        discountRate = 0.05; // Giảm 5% khi đi 2 người
    }

    var finalPrice = total * (1 - discountRate);
    resultEl.textContent = finalPrice.toLocaleString("vi-VN") + " VNĐ";
    if (discountEl) {
        if (discountRate > 0) {
            discountEl.textContent = "(Đã giảm " + (discountRate * 100) + "% ưu đãi đặt nhóm " + guests + " khách)";
        } else {
            discountEl.textContent = "(Đặt từ 2 khách trở lên được giảm 5% - 10%)";
        }
    }
}

function validateServiceAdminForm() {
    var name = document.getElementById("txtServiceName");
    var price = document.getElementById("txtPrice");
    var duration = document.getElementById("txtDuration");
    var shortDesc = document.getElementById("txtShortDesc");

    if (!name || name.value.trim().length < 4) {
        showClientError("clientAdminServiceError", "Tên dịch vụ phải có ít nhất 4 ký tự!");
        if (name) name.focus();
        return false;
    }

    var priceVal = price ? parseFloat(price.value) : 0;
    if (isNaN(priceVal) || priceVal < 10000) {
        showClientError("clientAdminServiceError", "Giá dịch vụ phải từ 10,000 VNĐ trở lên!");
        if (price) price.focus();
        return false;
    }

    var durVal = duration ? parseInt(duration.value, 10) : 0;
    if (isNaN(durVal) || durVal < 15 || durVal > 360) {
        showClientError("clientAdminServiceError", "Thời lượng thực hiện phải nằm trong khoảng 15 đến 360 phút!");
        if (duration) duration.focus();
        return false;
    }

    if (!shortDesc || shortDesc.value.trim().length < 10) {
        showClientError("clientAdminServiceError", "Vui lòng nhập mô tả ngắn cho dịch vụ (ít nhất 10 ký tự)!");
        if (shortDesc) shortDesc.focus();
        return false;
    }

    return true;
}

/* --------------------------------------------------------------------------
   PHẦN 3: SINH VIÊN 3 PHỤ TRÁCH
   - Tự động tính tổng tiền, thời lượng dự kiến & giờ kết thúc khi khách chọn dịch vụ/giờ trên trang Đặt lịch
   - Kiểm tra dữ liệu (Validate) Form Đặt lịch hẹn (ngày không ở quá khứ, SĐT 10 số)
   - Lọc bảng lịch hẹn cá nhân theo trạng thái
   -------------------------------------------------------------------------- */
function updateBookingSummary() {
    var ddlService = document.getElementById("ddlService");
    var ddlGuests = document.getElementById("ddlGuestCount");
    var ddlTime = document.getElementById("ddlTimeSlot");
    var txtDate = document.getElementById("txtBookingDate");

    if (!ddlService) return;

    var selectedOption = ddlService.options[ddlService.selectedIndex];
    var serviceName = selectedOption ? selectedOption.getAttribute("data-title") || selectedOption.text : "Chưa chọn";
    var unitPrice = selectedOption ? parseFloat(selectedOption.getAttribute("data-price") || "0") : 0;
    var duration = selectedOption ? parseInt(selectedOption.getAttribute("data-duration") || "0", 10) : 0;
    var guests = ddlGuests ? parseInt(ddlGuests.value || "1", 10) : 1;
    var timeSlot = ddlTime ? ddlTime.value : "";
    var dateVal = txtDate ? txtDate.value : "";

    // Tính ưu đãi nhóm
    var discountRate = 0;
    if (guests >= 3) discountRate = 0.10;
    else if (guests === 2) discountRate = 0.05;

    var subTotal = unitPrice * guests;
    var finalTotal = Math.round(subTotal * (1 - discountRate));

    // Tính giờ kết thúc dự kiến
    var timeRangeText = timeSlot || "Chưa chọn";
    if (timeSlot && duration > 0) {
        var parts = timeSlot.split(":");
        if (parts.length === 2) {
            var startMin = parseInt(parts[0], 10) * 60 + parseInt(parts[1], 10);
            var endMin = startMin + duration;
            var endH = Math.floor(endMin / 60);
            var endM = endMin % 60;
            var endFormatted = (endH < 10 ? "0" + endH : endH) + ":" + (endM < 10 ? "0" + endM : endM);
            timeRangeText = timeSlot + " → Khoảng " + endFormatted + " (" + duration + " phút)";
        }
    }

    var elName = document.getElementById("sumServiceName");
    var elPrice = document.getElementById("sumUnitPrice");
    var elDuration = document.getElementById("sumDuration");
    var elDateTime = document.getElementById("sumDateTime");
    var elGuests = document.getElementById("sumGuests");
    var elTotal = document.getElementById("sumTotalPrice");

    if (elName) elName.textContent = serviceName;
    if (elPrice) elPrice.textContent = unitPrice.toLocaleString("vi-VN") + " VNĐ";
    if (elDuration) elDuration.textContent = duration + " phút";
    if (elDateTime) elDateTime.textContent = (dateVal ? dateVal + " | " : "") + timeRangeText;
    if (elGuests) {
        elGuests.textContent = guests + " khách" + (discountRate > 0 ? " (-" + (discountRate * 100) + "%)" : "");
    }
    if (elTotal) elTotal.textContent = finalTotal.toLocaleString("vi-VN") + " VNĐ";
}

function validateBookingForm() {
    var ddlService = document.getElementById("ddlService");
    var txtName = document.getElementById("txtCustomerName");
    var txtPhone = document.getElementById("txtCustomerPhone");
    var txtDate = document.getElementById("txtBookingDate");
    var ddlTime = document.getElementById("ddlTimeSlot");

    if (!ddlService || ddlService.value === "" || ddlService.value === "0") {
        showClientError("clientBookingError", "Vui lòng chọn một dịch vụ bạn muốn đặt lịch!");
        if (ddlService) ddlService.focus();
        return false;
    }

    if (!txtName || txtName.value.trim().length < 2) {
        showClientError("clientBookingError", "Vui lòng nhập họ tên người đặt lịch!");
        if (txtName) txtName.focus();
        return false;
    }

    var phoneRegex = /^0[0-9]{9}$/;
    if (!txtPhone || !phoneRegex.test(txtPhone.value.trim())) {
        showClientError("clientBookingError", "Số điện thoại liên hệ phải gồm đúng 10 chữ số và bắt đầu bằng số 0!");
        if (txtPhone) txtPhone.focus();
        return false;
    }

    if (!txtDate || txtDate.value === "") {
        showClientError("clientBookingError", "Vui lòng chọn ngày hẹn!");
        if (txtDate) txtDate.focus();
        return false;
    }

    // Kiểm tra ngày hẹn không nằm trong quá khứ
    var today = new Date();
    today.setHours(0, 0, 0, 0);
    var parts = txtDate.value.split("-");
    var pickedDate = new Date(parseInt(parts[0], 10), parseInt(parts[1], 10) - 1, parseInt(parts[2], 10));
    if (pickedDate < today) {
        showClientError("clientBookingError", "Ngày đặt lịch không được nằm trong quá khứ! Vui lòng chọn từ ngày hôm nay trở đi.");
        txtDate.focus();
        return false;
    }

    if (!ddlTime || ddlTime.value === "") {
        showClientError("clientBookingError", "Vui lòng chọn khung giờ hẹn!");
        if (ddlTime) ddlTime.focus();
        return false;
    }

    return true;
}

function filterMyBookingsClient() {
    var ddl = document.getElementById("ddlFilterStatus");
    if (!ddl) return;
    var status = ddl.value;
    var rows = document.querySelectorAll("#tblMyBookings tbody tr[data-status]");
    rows.forEach(function (row) {
        var rowStatus = row.getAttribute("data-status");
        if (status === "ALL" || rowStatus === status) {
            row.style.display = "";
        } else {
            row.style.display = "none";
        }
    });
}
