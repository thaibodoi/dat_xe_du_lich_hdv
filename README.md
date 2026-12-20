# ViVu · Đặt xe du lịch

Khách tìm xe, đặt xe và theo dõi đơn trên [ClientMobile](ClientMobile/). Quản trị viên dùng [ViVu.Admin](API/ViVu.Admin/) để quản lý xe và xử lý đơn. Hai giao diện gọi chung [ViVu.Api](API/ViVu.Api/) và API truy cập SQL Server.

## Chạy trên laptop Windows

1. Chạy [QLThueXeDuLich.sql](Database/QLThueXeDuLich.sql) trên SQL Server. Nếu đã có database, chạy lại script để thêm các cột hành trình trước khi chạy bản API mới. Script giữ nguyên các đơn cũ. Cấu hình chuỗi kết nối `QLThueXeDuLichConnectionString` trong `API/ViVu.Api/Web.config` cho SQL Server trên laptop.
2. Mở [ViVu.sln](API/ViVu.sln) trong Visual Studio với hỗ trợ ASP.NET và .NET Framework 4.8. Chạy cả hai dự án. Cổng mặc định của API là **59948**, còn web quản trị là **63856**.
3. Từ thư mục gốc của repo, chạy lệnh dưới đây bằng Python 3. Mở `http://localhost:3000` để xem trang khách.

   ```powershell
   py -3 -m http.server 3000 --bind 0.0.0.0 --directory ClientMobile
   ```

## Thử trên điện thoại cùng Wi-Fi

Dùng `ipconfig` trên laptop để xem địa chỉ IPv4 của Wi-Fi. Ví dụ nếu IPv4 là `192.168.1.25`, mở Chrome trên điện thoại và vào `http://192.168.1.25:3000`. Trang tự dùng `http://192.168.1.25:59948` làm API. Nếu API chạy ở địa chỉ khác, chọn **Cài đặt kết nối** ở cuối trang tìm xe để nhập địa chỉ API.

- Để thử API riêng, mở `http://192.168.1.25:59948/api/loaixe` ngay trên điện thoại. Kết quả mong đợi là JSON.
- Nếu trang khách mở được nhưng API không kết nối, kiểm tra IIS hoặc IIS Express có binding cổng **59948** cho IP mạng nội bộ. Cho phép TCP **3000** và **59948** trong Windows Firewall cho mạng Private. Laptop và điện thoại cần cùng mạng và mạng đó cần cho phép các thiết bị liên lạc với nhau.
- Để demo, tìm xe theo ngày và số khách, chọn xe rồi đăng nhập trên điện thoại. Nhập điểm đón, điểm đến, giờ đón, số khách và số điện thoại để gửi yêu cầu. Trên laptop, mở trang **Quản lý đơn thuê** và duyệt đơn. Quay lại **Đơn của tôi** trên điện thoại và bấm **Tải lại** để xem trạng thái mới.

Các địa chỉ HTTP trên dành cho thử nghiệm trong mạng nội bộ. Dữ liệu thống kê và đơn thuê thật cần API và SQL Server đang chạy. Có thể dùng [bộ request Postman](Postman_ThueXeDuLich.json) để kiểm tra API.


Giá hiển thị dựa trên đơn giá của xe nhân số ngày thuê (tính cả ngày nhận và ngày trả). API tự tính lại khi lưu đơn. Đặt xe là gửi yêu cầu cho nhà xe duyệt.
