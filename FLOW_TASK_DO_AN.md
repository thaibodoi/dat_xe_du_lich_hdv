# LỘ TRÌNH & THIẾT KẾ ĐỒ ÁN: HỆ THỐNG THUÊ XE DU LỊCH (HƯỚNG DỊCH VỤ)

> **Kiến trúc chuẩn hóa từ form:** `kientruc-api-qlsv.docx` & `API/ViVu.sln`
> **Hình thức làm:** Cá nhân (1 người) — ưu tiên **ít ngôn ngữ, code ngắn gọn, dễ hiểu từng dòng để bảo vệ**.

---

## 1. Kiến trúc tổng thể Hệ thống Thuê xe du lịch

```mermaid
flowchart TD
    DB[("QLThueXeDuLich\nSQL Server")] <--> API["ThueXeAPI\n(C# ASP.NET Web API 2 - Port 59948)"]
    API -- "JSON Contract:\nCode / Message / Detail / Data" --> WEB["Desktop / Laptop Admin\n(C# ASP.NET Web Forms - Port 63856)"]
    API -- "HTTP + CORS + Fetch JS" --> MOB["Mobile Client\n(HTML5 + Bootstrap 5 + JS)"]
    API -- "HTTP + CORS + Fetch JS" --> TAB["Tablet Client (tab)\n(Responsive Dashboard)"]
```

### Bảng chốt công nghệ (2 nhóm kỹ năng chính)
| Thành phần | Công nghệ sử dụng | Đối tượng dùng | Ghi chú |
| :--- | :--- | :--- | :--- |
| **Database** | SQL Server (`QLThueXeDuLich`) | Lưu trữ tập trung | Chỉ `ThueXeAPI` được phép kết nối |
| **Tầng Service (`API`)** | **C# ASP.NET Web API 2** + LINQ to SQL | Trung tâm xử lý | Phát triển trên form `ViVu.Api`, bật CORS |
| **Nhánh `Desktop` (Laptop)** | **C# ASP.NET Web Forms** | Admin / Nhà xe | Phát triển trên form `ViVu.Admin`, gọi API bằng `HttpClient` |
| **Nhánh `Mobile` & `tab`** | **HTML5 + Bootstrap 5 + JavaScript (`fetch`)** | Khách hàng đặt xe | Mở trực tiếp trên điện thoại qua Wi-Fi LAN hoặc Chrome |

---

## 2. Thiết kế Database `QLThueXeDuLich` (Gọn – Đủ nghiệp vụ – Dễ giải thích)

Thiết kế **4 bảng có quan hệ khóa ngoại** (vừa sức làm một mình, vẫn đầy đủ chiều sâu đồ án):

### 2.1. `LoaiXe` (Phân loại xe du lịch)
| Cột | Kiểu dữ liệu | Ràng buộc | Mô tả |
| :--- | :--- | :--- | :--- |
| `MaLoai` | `VARCHAR(20)` | Primary Key | VD: `LX04`, `LX07`, `LX16`, `LX29`, `LX45` |
| `TenLoai` | `NVARCHAR(100)` | Not Null | VD: Xe 4 chỗ, Xe 7 chỗ, Xe 16 chỗ, Xe 29 chỗ, Xe 45 chỗ |
| `SoCho` | `INT` | Not Null | 4, 7, 16, 29, 45 |

### 2.2. `XeDuLich` (Danh sách xe)
| Cột | Kiểu dữ liệu | Ràng buộc | Mô tả |
| :--- | :--- | :--- | :--- |
| `MaXe` | `VARCHAR(20)` | Primary Key | VD: `XE001`, `XE002` |
| `TenXe` | `NVARCHAR(150)` | Not Null | VD: Toyota Fortuner 2024, Ford Transit 16 chỗ |
| `BienSo` | `VARCHAR(20)` | Unique, Not Null | VD: `51A-123.45` |
| `MaLoai` | `VARCHAR(20)` | Foreign Key -> `LoaiXe(MaLoai)` | Loại xe |
| `GiaThueNgay` | `DECIMAL(18,0)` | Not Null | Giá thuê theo ngày (VNĐ) |
| `TrangThai` | `NVARCHAR(50)` | Default `'SanSang'` | `'SanSang'` / `'DangThue'` / `'BaoTri'` |
| `HinhAnh` | `NVARCHAR(500)` | Null | Đường dẫn ảnh xe |
| `MoTa` | `NVARCHAR(500)` | Null | Tiện nghi (Wifi, máy lạnh, tài xế...) |

### 2.3. `TaiKhoan` (Admin & Khách hàng)
| Cột | Kiểu dữ liệu | Ràng buộc | Mô tả |
| :--- | :--- | :--- | :--- |
| `TenDangNhap` | `VARCHAR(50)` | Primary Key | Username |
| `MatKhau` | `VARCHAR(255)` | Not Null | Lưu hash (hoặc SHA256) |
| `HoTen` | `NVARCHAR(100)` | Not Null | Họ tên hiển thị |
| `SoDienThoai` | `VARCHAR(15)` | Not Null | SĐT liên hệ |
| `Email` | `NVARCHAR(150)` | Null | Email |
| `VaiTro` | `VARCHAR(20)` | Not Null | `'Admin'` hoặc `'KhachHang'` |

### 2.4. `DonThueXe` (Đơn đặt thuê xe)
| Cột | Kiểu dữ liệu | Ràng buộc | Mô tả |
| :--- | :--- | :--- | :--- |
| `MaDon` | `INT` | Identity, Primary Key | Mã đơn tự tăng |
| `TenDangNhap` | `VARCHAR(50)` | Foreign Key -> `TaiKhoan` | Khách hàng đặt xe |
| `MaXe` | `VARCHAR(20)` | Foreign Key -> `XeDuLich` | Xe được thuê |
| `NgayNhan` | `DATE` | Not Null | Ngày bắt đầu thuê |
| `NgayTra` | `DATE` | Not Null | Ngày trả xe |
| `TongTien` | `DECIMAL(18,0)` | Not Null | Server tự tính: `(Số ngày) * GiaThueNgay` |
| `DiaDiemDon` | `NVARCHAR(250)` | Not Null | Điểm đón khách |
| `GhiChu` | `NVARCHAR(300)` | Null | Yêu cầu thêm |
| `TrangThaiDon` | `NVARCHAR(50)` | Default `'ChoDuyet'` | `'ChoDuyet'` / `'DaDuyet'` / `'DangThue'` / `'HoanThanh'` / `'DaHuy'` |
| `NgayTao` | `DATETIME` | Default `GETDATE()` | Thời điểm đặt |

---

## 3. Quy chuẩn thông điệp (`Messages: Code / Detail`) & Danh sách API

### 3.1. Format JSON chuẩn cho mọi API
Khớp đúng nhãn `Messages: Code / detail` trong sơ đồ `kientruc-api-qlsv.docx`:
```json
{
  "code": 200,
  "message": "Đặt thuê xe thành công!",
  "detail": "",
  "data": { ... }
}
```
- `200`: Thành công (`GET`, `PUT`, `DELETE`, `Login`).
- `201`: Tạo mới thành công (`POST`).
- `400`: Dữ liệu gửi lên không hợp lệ (trùng biển số, ngày trả < ngày nhận, xe đang bận lịch).
- `401`: Chưa đăng nhập / Token không hợp lệ / Không đủ quyền.
- `404`: Không tìm thấy mã xe / mã đơn.
- `500`: Lỗi hệ thống / DB (ẩn stack trace, chỉ trả `detail` an toàn).

### 3.2. Danh sách Endpoint cần xây dựng trong `ThueXeAPI`

| Nhóm | Method | Route | Chức năng | Quyền |
| :--- | :--- | :--- | :--- | :--- |
| **Auth** | `POST` | `api/auth/register` | Đăng ký tài khoản Khách hàng | Công khai |
| | `POST` | `api/auth/login` | Đăng nhập, trả về Token + VaiTro | Công khai |
| **Loại xe** | `GET` | `api/loaixe` | Lấy danh sách loại xe (4, 7, 16, 29, 45 chỗ) | Công khai |
| | `POST/PUT/DELETE` | `api/loaixe/...` | Quản lý loại xe | Admin |
| **Xe du lịch** | `GET` | `api/xe` | Lấy toàn bộ danh sách xe (có join `TenLoai`) | Công khai |
| | `GET` | `api/xe/{maXe}` | Xem chi tiết 1 xe | Công khai |
| | `GET` | `api/xe/search?keyword=&maLoai=&ngayNhan=&ngayTra=` | Tìm kiếm + lọc xe còn trống theo ngày | Công khai |
| | `POST` | `api/xe` | Thêm xe mới | Admin |
| | `PUT` | `api/xe/{maXe}` | Cập nhật thông tin/giá/trạng thái xe | Admin |
| | `DELETE` | `api/xe/{maXe}` | Xóa xe (chặn nếu đang có đơn thuê) | Admin |
| | `POST` | `api/xe/upload` | Upload hình ảnh xe | Admin |
| **Đơn thuê** | `POST` | `api/donthue` | Khách đặt xe (API tự kiểm tra trùng ngày & tính `TongTien`) | Đã đăng nhập |
| | `GET` | `api/donthue/cuatoi` | Khách xem lịch sử đơn của chính mình | Đã đăng nhập |
| | `GET` | `api/donthue` | Admin xem tất cả đơn thuê | Admin |
| | `PUT` | `api/donthue/{maDon}/trangthai` | Admin duyệt / giao xe / hoàn thành / hủy; Khách tự hủy khi còn `'ChoDuyet'` | Đã đăng nhập |
| **Thống kê** | `GET` | `api/thongke/tongquan` | Số xe sẵn sàng, tổng đơn chờ duyệt, doanh thu theo tháng | Admin |

---

## 4. Flow các Task Step-by-Step (Làm từng bước từ đầu đến khi bảo vệ)

### GIAI ĐOẠN 1: Chuẩn bị môi trường & Chạy thông khung mẫu
- [ ] **Bước 1.1 – Khôi phục/Kiểm tra SQL Server:**
  - Kiểm tra SQL Server đang chạy trên máy, test đăng nhập SSMS.
  - (Tùy chọn) Restore thử `QLSV01` để test chạy bộ mẫu của thầy trước, xác nhận Visual Studio build & debug được 2 project song song (**Multiple startup projects**).
- [x] **Bước 1.2 – Tạo Database `QLThueXeDuLich`:**
  - Viết file script `Database/QLThueXeDuLich.sql` tạo 4 bảng: `LoaiXe`, `XeDuLich`, `TaiKhoan`, `DonThueXe` + chèn dữ liệu mẫu (5 loại xe, 8 xe du lịch, 1 tài khoản `admin`, 2 tài khoản khách hàng, 3 đơn thuê mẫu).
  - Đã chạy nạp thành công vào `localhost\SQLEXPRESS`.

### GIAI ĐOẠN 2: Xây dựng lõi Backend `ThueXeAPI` (từ form `ViVu.Api`)
- [x] **Bước 2.1 – Cấu hình kết nối & dọn dẹp lỗi mẫu:**
  - Cập nhật `Web.config` trỏ vào `QLThueXeDuLich` trên `localhost\SQLEXPRESS`.
  - Tạo `Models/ThueXeDataContext.cs` (LINQ to SQL AttributeMapping) ánh xạ 4 bảng mới từ `QLThueXeDuLich`.
- [x] **Bước 2.2 – Tạo bộ khung chuẩn của API:**
  - Tạo `Models/ApiResponse.cs` (`Code`, `Message`, `Detail`, `Data`) và `Controllers/ApiBaseController.cs`.
  - Tạo `Infrastructure/CorsMessageHandler.cs` bật CORS trong `App_Start/WebApiConfig.cs`.
  - Tạo `Infrastructure/TokenHelper.cs` & `RequireAuthAttribute.cs` xác thực Bearer Token + phân quyền `Admin` / `KhachHang`.
- [x] **Bước 2.3 – Code lần lượt các Controller:**
  - `AuthController` (`register`, `login`, `me`).
  - `LoaiXeController` (CRUD Loại xe).
  - `XeController` (CRUD Xe + tìm kiếm xe trống theo ngày + upload ảnh, đã fix lỗi sửa khóa chính).
  - `DonThueController` (Đặt xe kiểm tra trùng ngày & tự tính `TongTien` trên server; Xem đơn; Duyệt/Giao xe/Hoàn thành/Hủy đơn).
  - `ThongKeController` (Tổng số xe, đơn chờ duyệt, doanh thu, thống kê theo loại).
- [x] **Bước 2.4 – Chuẩn bị bộ test API bằng Postman:**
  - Đã xuất sẵn file `Postman_ThueXeDuLich.json` gồm đủ các request Auth, Loại xe, Xe, Đơn thuê, Thống kê và các case lỗi (`401`, `404`).

> **Done Giai đoạn 2 khi:** Mọi API của hệ thống Thuê xe chạy chuẩn trên Postman và lưu dữ liệu đúng vào SQL Server `QLThueXeDuLich`.

---

### GIAI ĐOẠN 3: Xây dựng Web Admin trên Laptop (`ViVu.Admin` -> `WebQuanTriThueXe`)
- [x] **Bước 3.1 – Tách phụ thuộc & Chuẩn hóa gọi API:**
  - Gỡ bỏ `ProjectReference` tới `ViVu.Api` khỏi `ViVu.Admin.csproj` (và sửa `listsinhvien.aspx.cs` hết phụ thuộc).
  - Đưa `ApiBaseUrl` (`http://localhost:59948`) vào `ViVu.Admin/Web.config`.
  - Tạo `Models/ApiDtos.cs` và `Services/ThueXeApiClient.cs` dùng `HttpClient` + `Newtonsoft.Json` gắn `Authorization: Bearer` từ `Session["Token"]`.
- [x] **Bước 3.2 – Xây dựng các trang Web Forms Admin (theo đúng kiểu code thầy dạy):**
  - `Login.aspx`: Đăng nhập tài khoản Admin (`admin` / `123456`), lưu Token vào `Session`.
  - `Default.aspx`: Dashboard tổng quan (Tổng xe, Xe sẵn sàng, Đơn chờ duyệt, Doanh thu, bảng loại xe) gọi `api/thongke/tongquan`.
  - `QuanLyXe.aspx`: Hiển thị danh sách xe, tìm kiếm, Thêm / Sửa / Xóa xe, upload hình ảnh.
  - `QuanLyDonThue.aspx`: Xem danh sách đơn khách đặt, lọc theo trạng thái, bấm nút **Duyệt / Giao xe / Hoàn thành / Hủy**.

> **Done Giai đoạn 3 khi:** Trên Laptop, Admin đăng nhập được, thêm/sửa xe có ảnh, và duyệt được đơn đặt xe qua Web API.

---

### GIAI ĐOẠN 4: Xây dựng Client Mobile & Tablet (`ClientMobile` — HTML5 + Bootstrap 5 + JS)
- [x] **Bước 4.1 – Tạo giao diện Web Mobile-first (dùng Bootstrap 5):**
  - Đã tạo thư mục `ClientMobile/` gồm:
    - `index.html`: Danh sách xe du lịch, lọc theo loại xe & ngày nhận/trả để tìm xe trống, Modal đặt xe tự tạm tính tiền (`POST api/donthue`).
    - `don-cua-toi.html`: Xem lịch sử đơn đã đặt & trạng thái, có nút **Hủy đơn** khi còn `ChoDuyet`.
    - `login.html`: Đăng nhập / Đăng ký tài khoản Khách hàng (`khach01` / `123456`).
    - `js/api.js`: Gom các hàm `fetch()` dùng chung + cấu hình `API_BASE_URL` đổi được ngay trên giao diện.
- [x] **Bước 4.2 – Tối ưu hiển thị cho cả `Mobile` và `tab` (Tablet):**
  - Mobile (`< 768px`): 1 cột dạng Card + thanh điều hướng đáy cố định giống app điện thoại.
  - Tablet (`>= 768px`): lưới 2–3 cột tự co giãn.
- [ ] **Bước 4.3 – Mở kết nối LAN để điện thoại thật gọi được vào API trên Laptop:**
  - Chạy `ipconfig` trên Laptop lấy IP Wi-Fi (ví dụ `192.168.1.15`).
  - Cấu hình IIS Express (hoặc chạy Kestrel/IIS binding `*:59948` + mở rule Windows Firewall cho port `59948`).
  - Sửa `API_BASE_URL` trong `js/api.js` thành IP LAN đó -> dùng điện thoại thật mở Chrome truy cập `http://192.168.1.15:<port>/index.html` để test mượt!

> **Done Giai đoạn 4 khi:** Cầm điện thoại thật (hoặc giả lập Mobile/iPad) đặt 1 đơn thuê xe -> mở Web Admin trên Laptop thấy ngay đơn mới nổi lên -> Admin bấm **Duyệt** -> điện thoại F5 thấy trạng thái chuyển thành **Đã duyệt**.

---

### GIAI ĐOẠN 5: Kiểm thử, Tài liệu & Chuẩn bị trả lời vấn đáp
- [ ] **Bước 5.1 – Bật API Docs (`/Help`)** trên `ViVu.Api` để show toàn bộ endpoint khi bảo vệ.
- [x] **Bước 5.2 – Hoàn thiện file tài liệu kiến trúc & Sequence Diagram:**
  - Đã tạo sẵn file `BAO_CAO_KIEN_TRUC_SOA.md` gồm sơ đồ kiến trúc, Sequence Diagram luồng Đặt xe Mobile -> Admin duyệt, và kịch bản Demo 5 phút.
- [ ] **Bước 5.3 – Chuẩn bị kịch bản Demo & Câu hỏi thầy hay hỏi:**
  1. *Tại sao không cho Web Admin và Mobile kết nối thẳng vào SQL Server?* -> Vì vi phạm tính đóng gói và bảo mật của Hướng dịch vụ; nếu sau này đổi logic tính giá hay thêm app iOS/Android thì chỉ sửa 1 chỗ ở API, đồng thời tránh lộ chuỗi kết nối DB ra client.
  2. *API giao tiếp với Client bằng gì, cấu trúc ra sao?* -> Giao tiếp qua HTTP/HTTPS với dữ liệu JSON. Mọi response đều theo format thống nhất `{ code, message, detail, data }` kèm HTTP Status Code chuẩn (`200`, `201`, `400`, `401`, `404`).
  3. *Làm sao điện thoại/web ngoài domain gọi được API trên máy em?* -> Bật **CORS** ở `WebApiConfig.cs` và binding API lắng nghe trên IP LAN cùng mạng Wi-Fi.
  4. *Nếu 2 người cùng đặt 1 chiếc xe trong cùng khoảng ngày thì xử lý ở đâu?* -> Xử lý tập trung ở tầng `API` (`DonThueController`) trước khi insert vào SQL Server: kiểm tra giao thoa khoảng ngày `(NgayNhanMoi <= NgayTraCu && NgayTraMoi >= NgayNhanCu)` cho các đơn chưa hủy/chưa hoàn thành; nếu trùng trả về `400 Bad Request`.
  5. *Sao nhánh Mobile em làm Web Mobile HTML/JS?* -> Để 1 mình tập trung vào kiến trúc SOA đa client: chứng minh 2 client dùng **2 công nghệ khác nhau** (C# Web Forms trên Laptop và HTML/JS trên Điện thoại/Tablet) cùng gọi vào **1 REST API duy nhất** và đồng bộ chung 1 DB.
