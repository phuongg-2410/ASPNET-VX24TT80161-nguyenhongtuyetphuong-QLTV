# Quản lý thư viện – Đồ án Chuyên đề ASP.NET

Ứng dụng web quản lý thư viện xây dựng bằng **ASP.NET Core MVC (.NET 8)**, **SQL Server**, **Entity Framework Core** và **ASP.NET Core Identity**.

| | |
|---|---|
| Sinh viên thực hiện | Nguyễn Hồng Tuyết Phương – MSSV 470124164 – Lớp VX24TT80161 |
| Giảng viên hướng dẫn | Đoàn Phước Miền |
| Đơn vị | Khoa Công nghệ Thông tin – Trường Kỹ thuật và Công nghệ – Đại học Trà Vinh |

## Chức năng

**Khách / Độc giả**
- Đăng ký, đăng nhập, đổi mật khẩu, cập nhật thông tin cá nhân, xem thẻ thư viện điện tử
- Tra cứu sách theo tên, tác giả, ISBN, thể loại, nhà xuất bản; xem chi tiết sách
- Gửi / hủy yêu cầu mượn trực tuyến, theo dõi trạng thái yêu cầu
- Xem sách đang mượn (cảnh báo sắp đến hạn / quá hạn), gia hạn phiếu mượn, xem lịch sử mượn trả

**Quản trị viên (Thủ thư)** – khu vực `/Admin`
- Dashboard thống kê + biểu đồ (Chart.js)
- Quản lý sách (tải ảnh bìa, nhiều tác giả), thể loại, tác giả, nhà xuất bản
- Quản lý độc giả: tạo tài khoản tại quầy, gia hạn thẻ, khóa/mở khóa, đặt lại mật khẩu
- Duyệt / từ chối yêu cầu mượn, lập phiếu mượn (tìm độc giả bằng AJAX), ghi nhận trả sách, tự động tính tiền phạt, in phiếu
- Thống kê theo khoảng thời gian, danh sách quá hạn, xuất CSV (mở bằng Excel)

**Quy tắc nghiệp vụ** (cấu hình trong `appsettings.json` → `LibrarySettings`): tối đa 5 cuốn/độc giả, mượn 14 ngày, gia hạn 1 lần thêm 7 ngày, phạt 5.000 đ/cuốn/ngày, thẻ có hạn 12 tháng, yêu cầu mượn tự hủy sau 3 ngày quá hẹn.

## Cấu trúc thư mục

```
setup/     Hướng dẫn cài đặt chi tiết, script dữ liệu thử
src/       Mã nguồn (QuanLyThuVien.sln)
thesis/    Báo cáo đồ án (doc: .docx, pdf: .pdf)
```

## Chạy chương trình

Yêu cầu: Visual Studio 2022 (workload *ASP.NET and web development*), .NET 8 SDK, SQL Server LocalDB (cài kèm Visual Studio) hoặc SQL Server.

1. Mở `src/QuanLyThuVien.sln` bằng Visual Studio 2022.
2. (Nếu dùng SQL Server thay cho LocalDB) sửa `ConnectionStrings:DefaultConnection` trong `src/QuanLyThuVien/appsettings.json`.
3. Mở **Tools → NuGet Package Manager → Package Manager Console**, chạy:
   ```
   Add-Migration KhoiTao
   Update-Database
   ```
4. Nhấn **F5**. Lần chạy đầu tiên, chương trình tự tạo vai trò, tài khoản mặc định và dữ liệu mẫu.

> Có thể bỏ qua bước 3: nếu dự án chưa có Migration, chương trình tự tạo CSDL từ Model (`EnsureCreated`). Khi đó, nếu sau này muốn dùng Migration, hãy xóa CSDL `QuanLyThuVienDB` trước rồi mới chạy bước 3.

Xem thêm: [setup/HUONG_DAN_CAI_DAT.md](setup/HUONG_DAN_CAI_DAT.md)

## Tài khoản mặc định

| Vai trò | Email | Mật khẩu |
|---|---|---|
| Quản trị viên | admin@thuvien.edu.vn | Admin@123 |
| Độc giả | docgia01@thuvien.edu.vn | DocGia@123 |

## Công nghệ

ASP.NET Core MVC 8 · C# 12 · Entity Framework Core 8 (Code First) · SQL Server · ASP.NET Core Identity (Role-based: `Admin`, `DocGia`) · Razor · Bootstrap 5.3 · Bootstrap Icons · jQuery · Chart.js
