// ============================================================
// CẤU HÌNH ĐƯỜNG DẪN API TRUNG TÂM
// Khi test trên điện thoại thật cùng Wi-Fi, đổi localhost thành IP LAN của Laptop
// (ví dụ: "http://192.168.1.15:59948") hoặc bấm biểu tượng Cài đặt trên giao diện.
// ============================================================
const DEFAULT_API_URL = "http://localhost:59948";

function getApiBaseUrl() {
    const saved = localStorage.getItem("API_BASE_URL");
    return (saved && saved.trim() !== "") ? saved.trim().replace(/\/+$/, "") : DEFAULT_API_URL;
}

function setApiBaseUrl(url) {
    if (!url || !url.trim()) {
        localStorage.removeItem("API_BASE_URL");
    } else {
        localStorage.setItem("API_BASE_URL", url.trim().replace(/\/+$/, ""));
    }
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
    const headers = { "Content-Type": "application/json" };

    const user = getAuthUser();
    if (requireAuth || (user && user.Token)) {
        if (user && user.Token) {
            headers["Authorization"] = "Bearer " + user.Token;
        }
    }

    const options = { method, headers };
    if (body !== null) {
        options.body = JSON.stringify(body);
    }

    const response = await fetch(url, options);
    const json = await response.json();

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

function getCarFallbackSvg(tenXe) {
    const text = encodeURIComponent(tenXe || "Xe du lich");
    return `data:image/svg+xml;utf8,<svg xmlns='http://www.w3.org/2000/svg' width='600' height='360'><rect width='100%25' height='100%25' fill='%23e9ecef'/><text x='50%25' y='50%25' dominant-baseline='middle' text-anchor='middle' fill='%23495057' font-family='Arial' font-size='22'>${text}</text></svg>`;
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
    return `<span class="badge ${item.cls}">${item.text}</span>`;
}
