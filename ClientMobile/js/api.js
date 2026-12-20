function getApiBaseUrl() {
    if (window.VIVU_USE_SAME_ORIGIN) return location.origin;
    return localStorage.getItem("API_BASE_URL") || location.protocol + "//" + location.hostname + ":59948";
}

function setApiBaseUrl(url) {
    const input = url.trim();
    if (!input) {
        if (localStorage.getItem("API_BASE_URL")) localStorage.removeItem("AUTH_USER");
        localStorage.removeItem("API_BASE_URL");
        return;
    }
    const address = new URL(input);
    if (!["http:", "https:"].includes(address.protocol) || address.username || address.password
        || address.search || address.hash) {
        throw new Error("Nhập địa chỉ API bắt đầu bằng http:// hoặc https://.");
    }
    if (getApiBaseUrl() !== address.href.replace(/\/+$/, "")) {
        localStorage.removeItem("AUTH_USER");
    }
    localStorage.setItem("API_BASE_URL", address.href.replace(/\/+$/, ""));
}

function escapeHtml(value) {
    return String(value == null ? "" : value).replace(/[&<>"']/g, character => ({
        "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;"
    })[character]);
}

function localDateValue(date) {
    const month = String(date.getMonth() + 1).padStart(2, "0");
    const day = String(date.getDate()).padStart(2, "0");
    return date.getFullYear() + "-" + month + "-" + day;
}

function getAuthUser() {
    try {
        const raw = localStorage.getItem("AUTH_USER");
        return raw ? JSON.parse(raw) : null;
    } catch {
        return null;
    }
}

function saveAuthUser(user) {
    localStorage.setItem("AUTH_USER", JSON.stringify(user));
}

function logoutUser() {
    localStorage.removeItem("AUTH_USER");
    window.location.href = "login.html";
}

// Hàm gọi REST API dùng chung cho toàn bộ Mobile/Tablet Client
async function apiRequest(endpoint, method = "GET", body = null, requireAuth = false) {
    const url = getApiBaseUrl() + endpoint;
    const headers = { Accept: "application/json" };

    const user = getAuthUser();
    if (requireAuth || (user && user.Token)) {
        if (user && user.Token) {
            headers["Authorization"] = "Bearer " + user.Token;
        }
    }

    const options = { method, headers };
    if (body !== null) {
        headers["Content-Type"] = "application/json";
        options.body = JSON.stringify(body);
    }

    const controller = new AbortController();
    const timeout = setTimeout(() => controller.abort(), 10000);
    options.signal = controller.signal;
    let response, json;
    try {
        response = await fetch(url, options);
        json = await response.json();
    } catch (error) {
        if (response) throw new Error("Máy chủ trả về dữ liệu không hợp lệ (HTTP " + response.status + ").");
        const connectionError = new Error("Không kết nối được máy chủ. Kiểm tra Wi-Fi và địa chỉ API rồi thử lại.");
        connectionError.code = "NETWORK";
        throw connectionError;
    } finally {
        clearTimeout(timeout);
    }

    if (!response.ok || (json.Code && json.Code >= 400)) {
        const err = new Error(json.Message || "Có lỗi xảy ra khi gọi API!");
        err.code = json.Code || response.status;
        err.detail = json.Detail || "";
        throw err;
    }

    return json;
}

function formatMoney(amount) {
    return Number(amount || 0).toLocaleString("vi-VN") + " đ";
}

function formatDateVN(isoDate) {
    if (!isoDate) return "";
    const d = new Date(isoDate);
    if (isNaN(d.getTime())) return isoDate;
    return d.toLocaleDateString("vi-VN");
}

function getCarImageUrl(path) {
    if (!path) return "";
    if (path.startsWith("http")) return path;
    return getApiBaseUrl() + (path.startsWith("/") ? path : "/" + path);
}

function renderOrderStatusBadge(status) {
    const map = {
        "ChoDuyet": { text: "Chờ duyệt", cls: "bg-warning text-dark" },
        "DaDuyet": { text: "Đã duyệt", cls: "bg-primary" },
        "DangThue": { text: "Đang thuê", cls: "bg-info text-dark" },
        "HoanThanh": { text: "Hoàn thành", cls: "bg-success" },
        "DaHuy": { text: "Đã hủy", cls: "bg-secondary" }
    };
    const item = map[status] || { text: status, cls: "bg-dark" };
    return `<span class="badge ${item.cls}">${escapeHtml(item.text)}</span>`;
}
