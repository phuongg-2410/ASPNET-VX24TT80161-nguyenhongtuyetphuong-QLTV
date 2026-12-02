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
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IMuonTraService _service;

        public DashboardController(ApplicationDbContext context, IMuonTraService service)
        {
            _context = context;
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            await _service.CapNhatTrangThaiAsync();

            var model = new DashboardViewModel
            {
                SoDauSach = await _context.Sachs.CountAsync(),
                TongSoBan = await _context.Sachs.SumAsync(s => (int?)s.SoLuong) ?? 0,
                SoDocGia = await _context.DocGias.CountAsync(),
                SoPhieuDangMuon = await _context.PhieuMuons.CountAsync(p => p.TrangThai == TrangThaiPhieu.DangMuon),
                SoPhieuQuaHan = await _context.PhieuMuons.CountAsync(p => p.TrangThai == TrangThaiPhieu.QuaHan),
                SoYeuCauChoDuyet = await _context.YeuCauMuons.CountAsync(y => y.TrangThai == TrangThaiYeuCau.ChoDuyet),
                PhieuGanDay = await _context.PhieuMuons.AsNoTracking()
                    .Include(p => p.DocGia).Include(p => p.ChiTiets)
                    .OrderByDescending(p => p.NgayMuon).Take(6).ToListAsync()
            };

            // Lượt mượn 12 tháng gần nhất
            var thangDau = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-11);
            var muon = await _context.ChiTietPhieuMuons.AsNoTracking()
                .Where(c => c.PhieuMuon!.NgayMuon >= thangDau)
                .Select(c => new { c.PhieuMuon!.NgayMuon, c.SoLuong })
                .ToListAsync();
            for (int i = 0; i < 12; i++)
            {
                var t = thangDau.AddMonths(i);
                model.NhanThang.Add(t.ToString("MM/yyyy"));
                model.LuotMuonThang.Add(muon.Where(x => x.NgayMuon.Year == t.Year && x.NgayMuon.Month == t.Month)
                                            .Sum(x => x.SoLuong));
            }

            // Lượt mượn theo thể loại
            var theoTheLoai = (await _context.ChiTietPhieuMuons.AsNoTracking()
                    .Select(c => new { Ten = c.Sach!.TheLoai!.TenTheLoai, c.SoLuong })
                    .ToListAsync())
                .GroupBy(x => x.Ten)
                .Select(g => new { g.Key, Tong = g.Sum(x => x.SoLuong) })
                .OrderByDescending(x => x.Tong)
                .ToList();
            model.NhanTheLoai = theoTheLoai.Select(x => x.Key).ToList();
            model.LuotMuonTheLoai = theoTheLoai.Select(x => x.Tong).ToList();

            return View(model);
        }
    }
}
