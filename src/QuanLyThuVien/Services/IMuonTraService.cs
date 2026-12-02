namespace QuanLyThuVien.Services
{
    public interface IMuonTraService
    {
        decimal TinhTienPhat(DateTime hanTra, DateTime ngayTra, int soLuong);
        Task CapNhatTrangThaiAsync();
        Task<string?> KiemTraDieuKienMuonAsync(int maDocGia, int soLuongThem, bool tinhCaYeuCau);
        Task<KetQua> GuiYeuCauAsync(int maDocGia, int maSach, DateTime ngayHenLay);
        Task<KetQua> HuyYeuCauAsync(int maYeuCau, int maDocGia);
        Task<KetQua> LapPhieuMuonAsync(int maDocGia, List<SachMuonDto> danhSach, string nguoiLapId,
                                       string? ghiChu = null, int? maYeuCau = null);
        Task<KetQua> TraSachAsync(int maPhieu, int maSach, string tinhTrang, decimal boiThuong);
        Task<KetQua> GiaHanAsync(int maPhieu, int? maDocGia = null);
        Task<string> SinhMaTheAsync();
    }
}
