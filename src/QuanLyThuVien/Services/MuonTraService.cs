using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using QuanLyThuVien.Data;
using QuanLyThuVien.Models;

namespace QuanLyThuVien.Services
{
    /// <summary>Cài đặt tập trung các quy tắc nghiệp vụ mượn – trả sách.</summary>
    public class MuonTraService : IMuonTraService
    {
        private readonly ApplicationDbContext _context;
        private readonly LibrarySettings _cfg;

        public MuonTraService(ApplicationDbContext context, IOptions<LibrarySettings> options)
        {
            _context = context;
            _cfg = options.Value;
        }

        public decimal TinhTienPhat(DateTime hanTra, DateTime ngayTra, int soLuong)
        {
            int soNgayTre = (ngayTra.Date - hanTra.Date).Days;
            return soNgayTre > 0 ? soNgayTre * _cfg.MucPhatMoiNgay * soLuong : 0;
        }

        /// <summary>Chuyển phiếu quá hạn sang "QuaHan" và tự hủy yêu cầu quá ngày hẹn lấy.</summary>
        public async Task CapNhatTrangThaiAsync()
        {
            var homNay = DateTime.Today;
            await _context.PhieuMuons
                .Where(p => p.TrangThai == TrangThaiPhieu.DangMuon && p.HanTra < homNay)
                .ExecuteUpdateAsync(s => s.SetProperty(p => p.TrangThai, TrangThaiPhieu.QuaHan));

            var hanGiu = homNay.AddDays(-_cfg.SoNgayGiuYeuCau);
            await _context.YeuCauMuons
                .Where(y => (y.TrangThai == TrangThaiYeuCau.ChoDuyet || y.TrangThai == TrangThaiYeuCau.DaDuyet)
                            && y.NgayHenLay < hanGiu)
                .ExecuteUpdateAsync(s => s.SetProperty(y => y.TrangThai, TrangThaiYeuCau.DaHuy));
        }

        /// <summary>Trả về thông báo lỗi nếu độc giả không đủ điều kiện mượn; null nếu hợp lệ.</summary>
        public async Task<string?> KiemTraDieuKienMuonAsync(int maDocGia, int soLuongThem, bool tinhCaYeuCau)
        {
            var docGia = await _context.DocGias.AsNoTracking().FirstOrDefaultAsync(d => d.MaDocGia == maDocGia);
            if (docGia == null)
                return "Không tìm thấy độc giả.";
            if (docGia.TrangThai != TrangThaiDocGia.HoatDong)
                return "Thẻ độc giả đang bị khóa.";
            if (docGia.NgayHetHan.Date < DateTime.Today)
                return "Thẻ độc giả đã hết hạn, vui lòng gia hạn thẻ.";

            var homNay = DateTime.Today;
            bool coQuaHan = await _context.ChiTietPhieuMuons
                .AnyAsync(c => c.PhieuMuon!.MaDocGia == maDocGia && c.NgayTra == null && c.PhieuMuon.HanTra < homNay);
            if (coQuaHan)
                return "Độc giả đang có sách quá hạn chưa trả.";

            int dangMuon = await _context.ChiTietPhieuMuons
                .Where(c => c.PhieuMuon!.MaDocGia == maDocGia && c.NgayTra == null)
                .SumAsync(c => (int?)c.SoLuong) ?? 0;

            int dangYeuCau = 0;
            if (tinhCaYeuCau)
            {
                dangYeuCau = await _context.YeuCauMuons.CountAsync(y => y.MaDocGia == maDocGia
                    && (y.TrangThai == TrangThaiYeuCau.ChoDuyet || y.TrangThai == TrangThaiYeuCau.DaDuyet));
            }

            if (dangMuon + dangYeuCau + soLuongThem > _cfg.SoSachToiDa)
                return $"Vượt quá số lượng tối đa {_cfg.SoSachToiDa} cuốn (đang mượn {dangMuon}, đang yêu cầu {dangYeuCau}).";

            return null;
        }

        public async Task<KetQua> GuiYeuCauAsync(int maDocGia, int maSach, DateTime ngayHenLay)
        {
            var homNay = DateTime.Today;
            if (ngayHenLay.Date < homNay || ngayHenLay.Date > homNay.AddDays(_cfg.SoNgayGiuYeuCau))
                return KetQua.Loi($"Ngày hẹn lấy phải trong khoảng từ hôm nay đến {_cfg.SoNgayGiuYeuCau} ngày tới.");

            var sach = await _context.Sachs.FindAsync(maSach);
            if (sach == null)
                return KetQua.Loi("Không tìm thấy sách.");
            if (sach.SoLuongCon <= 0)
                return KetQua.Loi("Sách hiện đã được mượn hết.");

            bool daYeuCau = await _context.YeuCauMuons.AnyAsync(y => y.MaDocGia == maDocGia && y.MaSach == maSach
                && (y.TrangThai == TrangThaiYeuCau.ChoDuyet || y.TrangThai == TrangThaiYeuCau.DaDuyet));
            if (daYeuCau)
                return KetQua.Loi("Bạn đã gửi yêu cầu mượn sách này và đang chờ xử lý.");

            var loi = await KiemTraDieuKienMuonAsync(maDocGia, 1, true);
            if (loi != null)
                return KetQua.Loi(loi);

            var yc = new YeuCauMuon
            {
                MaDocGia = maDocGia,
                MaSach = maSach,
                NgayYeuCau = DateTime.Now,
                NgayHenLay = ngayHenLay.Date,
                TrangThai = TrangThaiYeuCau.ChoDuyet
            };
            _context.YeuCauMuons.Add(yc);
            await _context.SaveChangesAsync();
            return KetQua.ThanhCong(yc.MaYeuCau, "Gửi yêu cầu mượn thành công. Vui lòng chờ thủ thư duyệt.");
        }

        public async Task<KetQua> HuyYeuCauAsync(int maYeuCau, int maDocGia)
        {
            var yc = await _context.YeuCauMuons.FirstOrDefaultAsync(y => y.MaYeuCau == maYeuCau && y.MaDocGia == maDocGia);
            if (yc == null)
                return KetQua.Loi("Không tìm thấy yêu cầu.");
            if (yc.TrangThai != TrangThaiYeuCau.ChoDuyet)
                return KetQua.Loi("Chỉ có thể hủy yêu cầu đang chờ duyệt.");
            yc.TrangThai = TrangThaiYeuCau.DaHuy;
            await _context.SaveChangesAsync();
            return KetQua.ThanhCong(yc.MaYeuCau, "Đã hủy yêu cầu.");
        }

        public async Task<KetQua> LapPhieuMuonAsync(int maDocGia, List<SachMuonDto> danhSach, string nguoiLapId,
                                                    string? ghiChu = null, int? maYeuCau = null)
        {
            // Gộp các dòng trùng sách, bỏ dòng không hợp lệ
            var ds = danhSach.Where(x => x.MaSach > 0 && x.SoLuong > 0)
                .GroupBy(x => x.MaSach)
                .Select(g => new SachMuonDto { MaSach = g.Key, SoLuong = g.Sum(x => x.SoLuong) })
                .ToList();
            if (ds.Count == 0)
                return KetQua.Loi("Vui lòng chọn ít nhất một cuốn sách.");

            var loi = await KiemTraDieuKienMuonAsync(maDocGia, ds.Sum(x => x.SoLuong), false);
            if (loi != null)
                return KetQua.Loi(loi);

            var maSachs = ds.Select(x => x.MaSach).ToList();
            var sachs = await _context.Sachs.Where(s => maSachs.Contains(s.MaSach)).ToListAsync();
            foreach (var item in ds)
            {
                var sach = sachs.FirstOrDefault(s => s.MaSach == item.MaSach);
                if (sach == null)
                    return KetQua.Loi($"Không tìm thấy sách có mã {item.MaSach}.");
                if (sach.SoLuongCon < item.SoLuong)
                    return KetQua.Loi($"Sách \"{sach.TenSach}\" chỉ còn {sach.SoLuongCon} cuốn.");
            }

            await using var tran = await _context.Database.BeginTransactionAsync();
            try
            {
                var phieu = new PhieuMuon
                {
                    MaDocGia = maDocGia,
                    NguoiLapId = nguoiLapId,
                    NgayMuon = DateTime.Now,
                    HanTra = DateTime.Today.AddDays(_cfg.SoNgayMuon),
                    TrangThai = TrangThaiPhieu.DangMuon,
                    GhiChu = ghiChu
                };
                foreach (var item in ds)
                {
                    var sach = sachs.First(s => s.MaSach == item.MaSach);
                    sach.SoLuongCon -= item.SoLuong;
                    phieu.ChiTiets.Add(new ChiTietPhieuMuon { MaSach = item.MaSach, SoLuong = item.SoLuong });
                }
                _context.PhieuMuons.Add(phieu);

                if (maYeuCau.HasValue)
                {
                    var yc = await _context.YeuCauMuons.FindAsync(maYeuCau.Value);
                    if (yc != null) yc.TrangThai = TrangThaiYeuCau.DaLapPhieu;
                }

                await _context.SaveChangesAsync();
                await tran.CommitAsync();
                return KetQua.ThanhCong(phieu.MaPhieuMuon, $"Lập phiếu mượn số {phieu.MaPhieuMuon} thành công.");
            }
            catch (Exception ex)
            {
                await tran.RollbackAsync();
                return KetQua.Loi("Lỗi khi lập phiếu mượn: " + ex.Message);
            }
        }

        public async Task<KetQua> TraSachAsync(int maPhieu, int maSach, string tinhTrang, decimal boiThuong)
        {
            var ct = await _context.ChiTietPhieuMuons
                .Include(c => c.PhieuMuon)
                .Include(c => c.Sach)
                .FirstOrDefaultAsync(c => c.MaPhieuMuon == maPhieu && c.MaSach == maSach);
            if (ct == null)
                return KetQua.Loi("Không tìm thấy chi tiết phiếu mượn.");
            if (ct.NgayTra != null)
                return KetQua.Loi("Sách này đã được trả trước đó.");
            if (boiThuong < 0)
                return KetQua.Loi("Tiền bồi thường không hợp lệ.");
            if (!TinhTrangSach.TatCa.Contains(tinhTrang))
                tinhTrang = TinhTrangSach.BinhThuong;

            await using var tran = await _context.Database.BeginTransactionAsync();
            try
            {
                ct.NgayTra = DateTime.Now;
                ct.TinhTrangTra = tinhTrang;
                ct.TienPhat = TinhTienPhat(ct.PhieuMuon!.HanTra, ct.NgayTra.Value, ct.SoLuong) + boiThuong;

                if (tinhTrang == TinhTrangSach.Mat)
                    ct.Sach!.SoLuong = Math.Max(ct.Sach.SoLuong - ct.SoLuong, ct.Sach.SoLuongCon);
                else
                    ct.Sach!.SoLuongCon = Math.Min(ct.Sach.SoLuongCon + ct.SoLuong, ct.Sach.SoLuong);

                bool traHet = await _context.ChiTietPhieuMuons
                    .Where(c => c.MaPhieuMuon == maPhieu && c.MaSach != maSach)
                    .AllAsync(c => c.NgayTra != null);
                if (traHet)
                    ct.PhieuMuon.TrangThai = TrangThaiPhieu.DaTra;

                await _context.SaveChangesAsync();
                await tran.CommitAsync();
                var tb = ct.TienPhat > 0
                    ? $"Đã ghi nhận trả sách. Tiền phạt: {ct.TienPhat:N0} đồng."
                    : "Đã ghi nhận trả sách.";
                return KetQua.ThanhCong(maPhieu, tb);
            }
            catch (Exception ex)
            {
                await tran.RollbackAsync();
                return KetQua.Loi("Lỗi khi ghi nhận trả sách: " + ex.Message);
            }
        }

        public async Task<KetQua> GiaHanAsync(int maPhieu, int? maDocGia = null)
        {
            var phieu = await _context.PhieuMuons.FirstOrDefaultAsync(p => p.MaPhieuMuon == maPhieu);
            if (phieu == null || (maDocGia.HasValue && phieu.MaDocGia != maDocGia.Value))
                return KetQua.Loi("Không tìm thấy phiếu mượn.");
            if (phieu.TrangThai != TrangThaiPhieu.DangMuon || phieu.HanTra.Date < DateTime.Today)
                return KetQua.Loi("Chỉ gia hạn được phiếu đang mượn và chưa quá hạn.");
            if (phieu.SoLanGiaHan >= _cfg.SoLanGiaHanToiDa)
                return KetQua.Loi($"Phiếu đã gia hạn tối đa {_cfg.SoLanGiaHanToiDa} lần.");

            phieu.HanTra = phieu.HanTra.AddDays(_cfg.SoNgayGiaHan);
            phieu.SoLanGiaHan++;
            await _context.SaveChangesAsync();
            return KetQua.ThanhCong(maPhieu, $"Gia hạn thành công. Hạn trả mới: {phieu.HanTra:dd/MM/yyyy}.");
        }

        /// <summary>Sinh mã thẻ dạng DG + năm + 6 chữ số, ví dụ DG2026000001.</summary>
        public async Task<string> SinhMaTheAsync()
        {
            string tienTo = "DG" + DateTime.Today.Year;
            var maCuoi = await _context.DocGias
                .Where(d => d.MaThe.StartsWith(tienTo))
                .OrderByDescending(d => d.MaThe)
                .Select(d => d.MaThe)
                .FirstOrDefaultAsync();
            int so = 1;
            if (maCuoi != null && int.TryParse(maCuoi.Substring(tienTo.Length), out int n))
                so = n + 1;
            return tienTo + so.ToString("D6");
        }
    }
}
