using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyThuVien.Data;
using QuanLyThuVien.Models;
using QuanLyThuVien.Services;
using QuanLyThuVien.ViewModels;

namespace QuanLyThuVien.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = VaiTro.Admin)]
    public class ThongKeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IMuonTraService _service;

        public ThongKeController(ApplicationDbContext context, IMuonTraService service)
        {
            _context = context;
            _service = service;
        }

        private async Task<ThongKeViewModel> TaoThongKeAsync(DateTime? tuNgay, DateTime? denNgay)
        {
            await _service.CapNhatTrangThaiAsync();
            var tu = (tuNgay ?? new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1)).Date;
            var den = (denNgay ?? DateTime.Today).Date;
            if (den < tu) (tu, den) = (den, tu);
            var denCuoiNgay = den.AddDays(1);

            var chiTiet = await _context.ChiTietPhieuMuons.AsNoTracking()
                .Where(c => c.PhieuMuon!.NgayMuon >= tu && c.PhieuMuon.NgayMuon < denCuoiNgay)
                .Select(c => new
                {
                    c.MaPhieuMuon,
                    c.MaSach,
                    c.Sach!.TenSach,
                    TheLoai = c.Sach.TheLoai!.TenTheLoai,
                    c.SoLuong
                })
                .ToListAsync();

            var model = new ThongKeViewModel
            {
                TuNgay = tu,
                DenNgay = den,
                SoPhieu = chiTiet.Select(x => x.MaPhieuMuon).Distinct().Count(),
                SoLuotMuon = chiTiet.Sum(x => x.SoLuong),
                TongTienPhat = await _context.ChiTietPhieuMuons
                    .Where(c => c.NgayTra != null && c.NgayTra >= tu && c.NgayTra < denCuoiNgay)
                    .SumAsync(c => (decimal?)c.TienPhat) ?? 0,
                TopSach = chiTiet.GroupBy(x => new { x.MaSach, x.TenSach, x.TheLoai })
                    .Select(g => new DongThongKeSach
                    {
                        MaSach = g.Key.MaSach,
                        TenSach = g.Key.TenSach,
                        TheLoai = g.Key.TheLoai,
                        LuotMuon = g.Sum(x => x.SoLuong)
                    })
                    .OrderByDescending(x => x.LuotMuon).Take(10).ToList(),
                TheoTheLoai = chiTiet.GroupBy(x => x.TheLoai)
                    .Select(g => new KeyValuePair<string, int>(g.Key, g.Sum(x => x.SoLuong)))
                    .OrderByDescending(x => x.Value).ToList()
            };

            var homNay = DateTime.Today;
            var quaHan = await _context.ChiTietPhieuMuons.AsNoTracking()
                .Where(c => c.NgayTra == null && c.PhieuMuon!.HanTra < homNay)
                .Select(c => new
                {
                    c.MaPhieuMuon,
                    c.PhieuMuon!.DocGia!.HoTen,
                    c.PhieuMuon.DocGia.MaThe,
                    c.PhieuMuon.DocGia.SoDienThoai,
                    c.Sach!.TenSach,
                    c.SoLuong,
                    c.PhieuMuon.HanTra
                })
                .OrderBy(c => c.HanTra)
                .ToListAsync();
            model.QuaHan = quaHan.Select(x => new DongQuaHan
            {
                MaPhieuMuon = x.MaPhieuMuon,
                HoTen = x.HoTen,
                MaThe = x.MaThe,
                SoDienThoai = x.SoDienThoai,
                TenSach = x.TenSach,
                SoLuong = x.SoLuong,
                HanTra = x.HanTra,
                SoNgayTre = (homNay - x.HanTra.Date).Days,
                TienPhatDuKien = _service.TinhTienPhat(x.HanTra, homNay, x.SoLuong)
            }).ToList();

            return model;
        }

        public async Task<IActionResult> Index(DateTime? tuNgay, DateTime? denNgay)
            => View(await TaoThongKeAsync(tuNgay, denNgay));

        /// <summary>Xuất báo cáo ra tệp CSV (mở được bằng Excel).</summary>
        public async Task<IActionResult> XuatCsv(DateTime? tuNgay, DateTime? denNgay)
        {
            var m = await TaoThongKeAsync(tuNgay, denNgay);
            var sb = new StringBuilder();
            string Q(string? s) => "\"" + (s ?? string.Empty).Replace("\"", "\"\"") + "\"";

            sb.AppendLine($"BÁO CÁO THỐNG KÊ THƯ VIỆN TỪ {m.TuNgay:dd/MM/yyyy} ĐẾN {m.DenNgay:dd/MM/yyyy}");
            sb.AppendLine($"Số phiếu mượn,{m.SoPhieu}");
            sb.AppendLine($"Số lượt mượn,{m.SoLuotMuon}");
            sb.AppendLine($"Tổng tiền phạt đã thu,{m.TongTienPhat:0}");
            sb.AppendLine();
            sb.AppendLine("TOP SÁCH ĐƯỢC MƯỢN NHIỀU");
            sb.AppendLine("STT,Mã sách,Tên sách,Thể loại,Lượt mượn");
            int i = 1;
            foreach (var s in m.TopSach)
                sb.AppendLine($"{i++},{s.MaSach},{Q(s.TenSach)},{Q(s.TheLoai)},{s.LuotMuon}");
            sb.AppendLine();
            sb.AppendLine("DANH SÁCH QUÁ HẠN");
            sb.AppendLine("Mã phiếu,Họ tên,Mã thẻ,Điện thoại,Tên sách,Số lượng,Hạn trả,Số ngày trễ,Tiền phạt dự kiến");
            foreach (var q in m.QuaHan)
                sb.AppendLine($"{q.MaPhieuMuon},{Q(q.HoTen)},{q.MaThe},{Q(q.SoDienThoai)},{Q(q.TenSach)},{q.SoLuong},{q.HanTra:dd/MM/yyyy},{q.SoNgayTre},{q.TienPhatDuKien:0}");

            // Thêm BOM UTF-8 để Excel hiển thị đúng tiếng Việt
            var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
            return File(bytes, "text/csv", $"ThongKe_{m.TuNgay:yyyyMMdd}_{m.DenNgay:yyyyMMdd}.csv");
        }
    }
}
