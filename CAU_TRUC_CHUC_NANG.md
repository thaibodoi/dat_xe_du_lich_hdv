# SO DO FILE THEO TUNG CHUC NANG (DE NHIN - DE HOI - DE SUA)

> Du an gom **3 phan tach biet** trong `d:\do an huong dich vu\`:
> 1. `API\QLSV01API\` -> **Backend API** (noi duy nhat ket noi SQL Server)
> 2. `API\APPQLSV\` -> **Web Admin tren Laptop** (goi API bang C# `HttpClient`)
> 3. `ClientMobile\` -> **App Web tren Dien thoai & Tablet** (goi API bang JS `fetch`)

---

## 1. Chuc nang Dang nhap & Phan quyen (`Auth`)
- **Database:** Bang `TaiKhoan` trong [QLThueXeDuLich.sql](file:///d:/do%20an%20huong%20dich%20vu/Database/QLThueXeDuLich.sql)
- **API Xu ly (Backend):**
  - [AuthController.cs](file:///d:/do%20an%20huong%20dich%20vu/API/QLSV01API/Controllers/AuthController.cs) (`login`, `register`, `me`)
  - [TokenHelper.cs](file:///d:/do%20an%20huong%20dich%20vu/API/QLSV01API/Infrastructure/TokenHelper.cs) (Bam mat khau SHA-256 + tao Token)
  - [RequireAuthAttribute.cs](file:///d:/do%20an%20huong%20dich%20vu/API/QLSV01API/Infrastructure/RequireAuthAttribute.cs) (Chan API neu chua dang nhap / sai quyen `Admin`)
- **Giao dien Web Admin (Laptop):** [Login.aspx](file:///d:/do%20an%20huong%20dich%20vu/API/APPQLSV/Login.aspx) + [Login.aspx.cs](file:///d:/do%20an%20huong%20dich%20vu/API/APPQLSV/Login.aspx.cs)
- **Giao dien Dien thoai (Mobile):** [login.html](file:///d:/do%20an%20huong%20dich%20vu/ClientMobile/login.html)

---

## 2. Chuc nang Quan ly Xe & Loai xe (`XeDuLich`, `LoaiXe`)
- **Database:** Bang `LoaiXe` va `XeDuLich`
- **API Xu ly (Backend):**
  - [LoaiXeController.cs](file:///d:/do%20an%20huong%20dich%20vu/API/QLSV01API/Controllers/LoaiXeController.cs) (Xem, Them, Sua, Xoa loai xe 4/7/16/29/45 cho)
  - [XeController.cs](file:///d:/do%20an%20huong%20dich%20vu/API/QLSV01API/Controllers/XeController.cs) (Xem, Tim kiem xe trong theo ngay, Them, Sua, Xoa, Upload anh)
- **Giao dien Web Admin (Laptop):** [QuanLyXe.aspx](file:///d:/do%20an%20huong%20dich%20vu/API/APPQLSV/QuanLyXe.aspx) + [QuanLyXe.aspx.cs](file:///d:/do%20an%20huong%20dich%20vu/API/APPQLSV/QuanLyXe.aspx.cs)
- **Giao dien Dien thoai (Mobile):** [index.html](file:///d:/do%20an%20huong%20dich%20vu/ClientMobile/index.html) (Xem & tim xe trong)

---

## 3. Chuc nang Dat thue xe & Duyet don (`DonThueXe`)
- **Database:** Bang `DonThueXe`
- **API Xu ly (Backend):**
  - [DonThueController.cs](file:///d:/do%20an%20huong%20dich%20vu/API/QLSV01API/Controllers/DonThueController.cs) (Dat xe, tu tinh `TongTien`, kiem tra trung ngay, xem don cua toi, Admin duyet/giao xe/hoan thanh/huy)
- **Giao dien Web Admin (Laptop):** [QuanLyDonThue.aspx](file:///d:/do%20an%20huong%20dich%20vu/API/APPQLSV/QuanLyDonThue.aspx) + [QuanLyDonThue.aspx.cs](file:///d:/do%20an%20huong%20dich%20vu/API/APPQLSV/QuanLyDonThue.aspx.cs)
- **Giao dien Dien thoai (Mobile):**
  - [index.html](file:///d:/do%20an%20huong%20dich%20vu/ClientMobile/index.html) (Modal dat xe ngay)
  - [don-cua-toi.html](file:///d:/do%20an%20huong%20dich%20vu/ClientMobile/don-cua-toi.html) (Xem trang thai don & huy don)

---

## 4. Chuc nang Thong ke & Dashboard (`ThongKe`)
- **API Xu ly (Backend):** [ThongKeController.cs](file:///d:/do%20an%20huong%20dich%20vu/API/QLSV01API/Controllers/ThongKeController.cs) (Dem tong xe, xe san sang, don cho duyet, doanh thu)
- **Giao dien Web Admin (Laptop):** [Default.aspx](file:///d:/do%20an%20huong%20dich%20vu/API/APPQLSV/Default.aspx) + [Default.aspx.cs](file:///d:/do%20an%20huong%20dich%20vu/API/APPQLSV/Default.aspx.cs)

---

## 5. Cac file Cau hinh & Ket noi dung chung
- **Ket noi SQL Server:** [ThueXeDataContext.cs](file:///d:/do%20an%20huong%20dich%20vu/API/QLSV01API/Models/ThueXeDataContext.cs) & [Web.config (API)](file:///d:/do%20an%20huong%20dich%20vu/API/QLSV01API/Web.config)
- **Chuan JSON tra ve (`Code / Message / Detail / Data`):** [ApiResponse.cs](file:///d:/do%20an%20huong%20dich%20vu/API/QLSV01API/Models/ApiResponse.cs) & [ApiBaseController.cs](file:///d:/do%20an%20huong%20dich%20vu/API/QLSV01API/Controllers/ApiBaseController.cs)
- **Mo CORS cho Mobile goi API:** [CorsMessageHandler.cs](file:///d:/do%20an%20huong%20dich%20vu/API/QLSV01API/Infrastructure/CorsMessageHandler.cs) & [WebApiConfig.cs](file:///d:/do%20an%20huong%20dich%20vu/API/QLSV01API/App_Start/WebApiConfig.cs)
- **Cau noi goi API cua Web Admin:** [ThueXeApiClient.cs](file:///d:/do%20an%20huong%20dich%20vu/API/APPQLSV/Services/ThueXeApiClient.cs) & [ApiDtos.cs](file:///d:/do%20an%20huong%20dich%20vu/API/APPQLSV/Models/ApiDtos.cs)
- **Cau noi goi API cua Mobile:** [api.js](file:///d:/do%20an%20huong%20dich%20vu/ClientMobile/js/api.js)
