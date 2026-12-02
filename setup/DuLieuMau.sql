/* =====================================================================
   DỮ LIỆU THỬ BỔ SUNG – Hệ thống Quản lý thư viện
   Chạy SAU KHI chương trình đã khởi động ít nhất một lần
   (để các bảng và dữ liệu danh mục mặc định đã được tạo).
   ===================================================================== */
USE QuanLyThuVienDB;
GO
SET NOCOUNT ON;

DECLARE @CNTT INT = (SELECT MaTheLoai FROM TheLoai WHERE TenTheLoai = N'Công nghệ thông tin');
DECLARE @VHVN INT = (SELECT MaTheLoai FROM TheLoai WHERE TenTheLoai = N'Văn học Việt Nam');
DECLARE @KN   INT = (SELECT MaTheLoai FROM TheLoai WHERE TenTheLoai = N'Kỹ năng sống');
DECLARE @Tre  INT = (SELECT TOP 1 MaNXB FROM NhaXuatBan WHERE TenNXB = N'NXB Trẻ');
DECLARE @KD   INT = (SELECT TOP 1 MaNXB FROM NhaXuatBan WHERE TenNXB = N'NXB Kim Đồng');

IF @CNTT IS NULL OR @Tre IS NULL
BEGIN
    PRINT N'Chưa có dữ liệu danh mục. Hãy chạy chương trình một lần trước.';
    RETURN;
END

-- Tác giả thử nghiệm
IF NOT EXISTS (SELECT 1 FROM TacGia WHERE TenTacGia = N'Nhóm tác giả Khoa CNTT')
    INSERT INTO TacGia (TenTacGia, QuocTich) VALUES (N'Nhóm tác giả Khoa CNTT', N'Việt Nam');
DECLARE @TG INT = (SELECT TOP 1 MaTacGia FROM TacGia WHERE TenTacGia = N'Nhóm tác giả Khoa CNTT');
DECLARE @NNA INT = (SELECT TOP 1 MaTacGia FROM TacGia WHERE TenTacGia = N'Nguyễn Nhật Ánh');

-- Sách thử nghiệm (dùng để kiểm thử tìm kiếm, phân trang, mượn hết sách)
DECLARE @Sach TABLE (Ten NVARCHAR(200), TheLoai INT, NXB INT, Nam INT, SL INT, TacGia INT);
INSERT INTO @Sach VALUES
 (N'Giáo trình Lập trình C# căn bản',          @CNTT, @Tre, 2023, 4, @TG),
 (N'Giáo trình Cơ sở dữ liệu',                 @CNTT, @Tre, 2022, 5, @TG),
 (N'Giáo trình Lập trình Web với ASP.NET Core', @CNTT, @Tre, 2024, 3, @TG),
 (N'Giáo trình Phân tích thiết kế hệ thống',   @CNTT, @Tre, 2021, 2, @TG),
 (N'Giáo trình Mạng máy tính',                 @CNTT, @Tre, 2020, 1, @TG),
 (N'Kính vạn hoa (tập 1)',                     @VHVN, @KD,  1995, 3, @NNA),
 (N'Cho tôi xin một vé đi tuổi thơ',           @VHVN, @Tre, 2008, 4, @NNA),
 (N'Kỹ năng làm việc nhóm',                    @KN,   @Tre, 2019, 2, @TG);

INSERT INTO Sach (TenSach, MaTheLoai, MaNXB, NamXuatBan, SoLuong, SoLuongCon, MoTa, NgayTao)
SELECT s.Ten, s.TheLoai, s.NXB, s.Nam, s.SL, s.SL, N'Dữ liệu thử nghiệm', GETDATE()
FROM @Sach s
WHERE NOT EXISTS (SELECT 1 FROM Sach x WHERE x.TenSach = s.Ten);

INSERT INTO Sach_TacGia (MaSach, MaTacGia, VaiTro)
SELECT x.MaSach, s.TacGia, N'Tác giả'
FROM @Sach s JOIN Sach x ON x.TenSach = s.Ten
WHERE s.TacGia IS NOT NULL
  AND NOT EXISTS (SELECT 1 FROM Sach_TacGia y WHERE y.MaSach = x.MaSach AND y.MaTacGia = s.TacGia);

PRINT N'Đã thêm dữ liệu thử.';
GO
