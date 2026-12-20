# TÀI LIỆU KIẾN TRÚC & KỊCH BẢN BẢO VỆ ĐỒ ÁN: HỆ THỐNG THUÊ XE DU LỊCH

## 1. Sơ đồ kiến trúc tổng thể (Multi-Client SOA)

```mermaid
flowchart TD
    DB[("QLThueXeDuLich\nSQL Server")] <--> API["ThueXeAPI\nC# ASP.NET Web API 2\n(Port 59948)"]
    API -- "JSON: Code / Message / Detail / Data" --> DESK["Desktop / Laptop Admin\nC# ASP.NET Web Forms (Port 63856)"]
    API -- "HTTP + CORS + Fetch JS" --> MOB["Mobile Client\nHTML5 + Bootstrap 5 + JS"]
    API -- "HTTP + CORS + Fetch JS" --> TAB["Tablet Client (tab)\nResponsive Dashboard"]
```

---

## 2. Sequence Diagram: Luồng Đặt thuê xe trên Mobile -> Admin duyệt trên Laptop

```mermaid
sequenceDiagram
    actor Khach as Khách hàng (Mobile)
    participant API as ThueXeAPI (Web API 2)
    participant DB as SQL Server (QLThueXeDuLich)
    actor Admin as Quản trị (Web Forms Laptop)

    Khach->>API: POST /api/auth/login (khach01 / 123456)
    API->>DB: Kiểm tra TaiKhoan (SHA-256)
    DB-->>API: Hợp lệ (VaiTro = KhachHang)
    API-->>Khach: 200 OK { Code: 200, Data: { Token } }

    Khach->>API: POST /api/donthue (Bearer Token + MaXe, NgayNhan, NgayTra)
    API->>API: RequireAuth kiểm tra Token
    API->>DB: Kiểm tra trùng lịch & lấy GiaThueNgay
    alt Trùng lịch hoặc ngày không hợp lệ
        API-->>Khach: 400 Bad Request { Code: 400, Message: "Xe đã có người đặt..." }
    else Hợp lệ
        API->>API: Tự tính TongTien = SoNgay * GiaThueNgay
        API->>DB: INSERT DonThueXe (TrangThaiDon = 'ChoDuyet')
        API-->>Khach: 201 Created { Code: 201, Message: "Đặt thuê xe thành công!" }
    end

    Admin->>API: GET /api/donthue (Bearer Admin Token)
    API->>DB: Truy vấn danh sách DonThueXe
    API-->>Admin: 200 OK (Hiển thị đơn mới trạng thái ChoDuyet)

    Admin->>API: PUT /api/donthue/{maDon}/trangthai { TrangThaiDon: "DaDuyet" }
    API->>DB: UPDATE DonThueXe SET TrangThaiDon = 'DaDuyet'
    API-->>Admin: 200 OK { Code: 200, Message: "Cập nhật thành công!" }

    Khach->>API: GET /api/donthue/cuatoi
    API-->>Khach: 200 OK (Trạng thái đơn đã chuyển thành DaDuyet)
```

---

## 3. Kịch bản Demo 5 phút khi bảo vệ

1. **Giới thiệu kiến trúc (1 phút):** Mở sơ đồ trên + giải thích 1 DB `QLThueXeDuLich` $\leftrightarrow$ 1 `ThueXeAPI` $\leftrightarrow$ 2 công nghệ Client khác nhau (`C# Web Forms` trên Laptop và `HTML/JS` trên Mobile/Tablet).
2. **Test API trực tiếp (1 phút):** Mở Postman chạy `POST /api/auth/login` lấy Token, thử gọi `POST /api/xe` không có Token để chứng minh API trả về `401 Unauthorized` theo chuẩn `{ Code, Message, Detail, Data }`.
3. **Demo đồng bộ đa thiết bị (3 phút):**
   - Mở `ClientMobile/login.html` bằng trình duyệt (bật F12 chế độ Mobile/iPad), đăng nhập `khach01` / `123456`.
   - Tìm xe trống theo ngày, đặt thuê 1 chiếc xe $\rightarrow$ kiểm tra mục **Đơn của tôi** thấy trạng thái **Chờ duyệt**.
   - Chuyển sang **Web Admin (`ViVu.Admin`)** trên Laptop (`admin` / `123456`), vào **Quản lý Đơn thuê** $\rightarrow$ thấy ngay đơn vừa đặt $\rightarrow$ bấm **Duyệt**.
   - Quay lại **Mobile** bấm F5 $\rightarrow$ trạng thái đơn tự động chuyển thành **Đã duyệt**.
