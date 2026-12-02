namespace QuanLyThuVien.Services
{
    /// <summary>Tham số nghiệp vụ, đọc từ mục "LibrarySettings" trong appsettings.json.</summary>
    public class LibrarySettings
    {
        public int SoSachToiDa { get; set; } = 5;
        public int SoNgayMuon { get; set; } = 14;
        public int SoNgayGiaHan { get; set; } = 7;
        public int SoLanGiaHanToiDa { get; set; } = 1;
        public decimal MucPhatMoiNgay { get; set; } = 5000;
        public int SoThangHanThe { get; set; } = 12;
        public int SoNgayGiuYeuCau { get; set; } = 3;
    }
}
