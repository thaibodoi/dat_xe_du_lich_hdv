# ViVu · Đặt xe du lịch

Khách tìm xe, đặt xe và theo dõi đơn trên [ClientMobile](ClientMobile/). Quản trị viên dùng [ViVu.Admin](API/ViVu.Admin/) để quản lý xe và xử lý đơn. Hai giao diện dùng chung [ViVu.Api](API/ViVu.Api/) và database SQL Server `QLThueXeDuLich`.

## Chuẩn bị lần đầu trên laptop

1. Mở SSMS với `.\SQLEXPRESS` và **Windows Authentication**. Mở [QLThueXeDuLich.sql](Database/QLThueXeDuLich.sql) rồi bấm **Execute**. Script tạo dữ liệu mẫu khi cần và bổ sung các cột hành trình vào database cũ.
2. Dùng Visual Studio 2022 với **ASP.NET and web development** và **.NET Framework 4.8**. Mở [ViVu.sln](API/ViVu.sln) và khôi phục NuGet nếu Visual Studio yêu cầu. Cấu hình API mặc định dùng `localhost\SQLEXPRESS` và tài khoản Windows đang chạy IIS Express.
3. Cài Python 3 cho Windows nếu lệnh `py -3 --version` chưa chạy được.

## Chạy cả hai giao diện

1. Trong Visual Studio, chọn hồ sơ **ViVu · API và quản trị** ở cạnh nút chạy và nhấn **F5**. Nếu phiên bản Visual Studio chưa hiện hồ sơ, nhấp phải solution → **Properties → Startup Project → Multiple startup projects**, chọn **Start** cho `ViVu.Api` và `ViVu.Admin`. Giữ Visual Studio chạy trong lúc demo.
2. Mở web admin tại `http://localhost:63856/Login.aspx`. Tài khoản demo mặc định là `admin` / `123456`. Có thể kiểm tra API riêng tại `http://localhost:59948/api/loaixe` và xem danh sách loại xe.
3. Nhấp đúp **Chay-Web-Khach.cmd** ở thư mục gốc của project. Giữ cửa sổ này mở. Trên laptop, vào `http://localhost:3000`. Trên Galaxy A20 cùng Wi-Fi, dùng IPv4 của Wi-Fi laptop, ví dụ `http://192.168.1.25:3000`. Xem IPv4 bằng `ipconfig` trên Windows.
4. Nếu Windows Firewall hỏi, cho phép Python truy cập **Private networks**. Nếu điện thoại không mở được trang, kiểm tra hai máy cùng mạng, đúng IPv4, và mạng cho phép các thiết bị kết nối với nhau. Có thể dùng điểm phát sóng cá nhân khi Wi-Fi trường chặn kết nối giữa các thiết bị.

Web khách tự gửi yêu cầu qua địa chỉ đang mở. Máy chủ web khách chuyển chúng tới API IIS Express trên laptop. Chỉ cổng **3000** cần truy cập từ điện thoại. Web admin, API IIS Express và SQL Server tiếp tục chạy cục bộ.

## Demo từ điện thoại đến SQL Server

1. Trên điện thoại, tìm xe theo ngày và số khách, chọn xe rồi đăng nhập hoặc đăng ký. Điền điểm đón, điểm đến, giờ đón và số liên hệ. Gửi yêu cầu và ghi lại **mã đơn**. Giá dựa trên đơn giá nhân với số ngày, tính cả ngày nhận và ngày trả. API tính lại giá trước khi lưu.
2. Trên laptop, mở **Quản lý đơn thuê**. Tìm đúng mã đơn đang **Chờ duyệt**, đối chiếu hành trình, rồi bấm **Duyệt**.
3. Quay lại **Đơn của tôi** trên điện thoại và bấm **Tải lại**. Cùng mã đơn phải hiện **Đã duyệt**.
4. Trong SSMS, mở bảng `dbo.DonThueXe` và xem mã đơn đó. Giá trị `TrangThaiDon` tương ứng là `DaDuyet`.

Dùng ngày thuê còn trống khi diễn tập. ViVu giữ chỗ cho đơn chờ duyệt. Khách có thể hủy đơn đang chờ duyệt để trả lại lịch.
