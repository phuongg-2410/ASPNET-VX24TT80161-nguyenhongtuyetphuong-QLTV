# Hướng dẫn cài đặt và triển khai

## 1. Môi trường
- Windows 10/11
- Visual Studio 2022 (17.8 trở lên), workload **ASP.NET and web development**
- .NET 8 SDK
- SQL Server 2019/2022 (Express/Developer) hoặc **LocalDB** đi kèm Visual Studio
- (Tùy chọn) SQL Server Management Studio để xem CSDL và Database Diagram
- Kết nối Internet khi chạy (giao diện tải Bootstrap, jQuery, Chart.js từ CDN jsDelivr)

## 2. Lấy mã nguồn
```
git clone https://github.com/phuongg-2410/ASPNET-vx24tt80161-nguyenhongtuyetphuong-QLTV.git
```

## 3. Cấu hình chuỗi kết nối
Mặc định (LocalDB):
```
Server=(localdb)\MSSQLLocalDB;Database=QuanLyThuVienDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True
```
Dùng SQL Server cài đặt riêng, ví dụ:
```
Server=.\SQLEXPRESS;Database=QuanLyThuVienDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True
```

## 4. Tạo cơ sở dữ liệu (EF Core Code First)
Trong Visual Studio: **Tools → NuGet Package Manager → Package Manager Console** (Default project: QuanLyThuVien)
```
Add-Migration KhoiTao
Update-Database
```
Hoặc dùng .NET CLI (trong thư mục `src/QuanLyThuVien`):
```
dotnet tool install --global dotnet-ef
dotnet ef migrations add KhoiTao
dotnet ef database update
```

## 5. Chạy chương trình
Nhấn **F5** (hoặc `dotnet run`). Lần đầu chạy, lớp `Data/DbSeeder.cs` tự động:
- tạo 2 vai trò `Admin`, `DocGia`;
- tạo tài khoản quản trị `admin@thuvien.edu.vn / Admin@123` và độc giả mẫu `docgia01@thuvien.edu.vn / DocGia@123`;
- thêm 6 thể loại, 6 nhà xuất bản, 10 tác giả, 11 đầu sách và 2 phiếu mượn mẫu.

## 6. Dữ liệu thử bổ sung (tùy chọn)
Sau khi chạy chương trình ít nhất một lần, mở `setup/DuLieuMau.sql` trong SSMS và thực thi để thêm sách thử nghiệm.

## 7. Một số lỗi thường gặp
| Lỗi | Cách xử lý |
|---|---|
| `A network-related or instance-specific error...` | Kiểm tra SQL Server/LocalDB đã chạy; sửa lại chuỗi kết nối |
| `There is already an object named ... in the database` khi `Update-Database` | CSDL đã được tạo bằng `EnsureCreated`; xóa CSDL `QuanLyThuVienDB` rồi chạy lại |
| Giao diện mất định dạng | Máy không có Internet nên không tải được Bootstrap từ CDN |
