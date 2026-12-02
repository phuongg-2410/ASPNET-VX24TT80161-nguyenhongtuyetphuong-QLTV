using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyThuVien.Data;
using QuanLyThuVien.Models;
using QuanLyThuVien.Services;

namespace QuanLyThuVien.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = VaiTro.Admin)]
    public class YeuCauMuonController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IMuonTraService _service;
        private readonly UserManager<ApplicationUser> _userManager;

        public YeuCauMuonController(ApplicationDbContext context, IMuonTraService service,
                                    UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _service = service;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(string trangThai = TrangThaiYeuCau.ChoDuyet)
        {
            await _service.CapNhatTrangThaiAsync();
            ViewBag.TrangThai = trangThai;
            ViewBag.SoLuong = await _context.YeuCauMuons
                .GroupBy(y => y.TrangThai)
                .Select(g => new { g.Key, SoLuong = g.Count() })
                .ToDictionaryAsync(x => x.Key, x => x.SoLuong);

            var ds = await _context.YeuCauMuons.AsNoTracking()
                .Include(y => y.DocGia)
                .Include(y => y.Sach)
                .Where(y => y.TrangThai == trangThai)
                .OrderBy(y => y.NgayHenLay).ThenBy(y => y.NgayYeuCau)
                .ToListAsync();
            return View(ds);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Duyet(int id)
        {
            var yc = await _context.YeuCauMuons.Include(y => y.Sach).FirstOrDefaultAsync(y => y.MaYeuCau == id);
            if (yc == null) return NotFound();
            if (yc.TrangThai != TrangThaiYeuCau.ChoDuyet)
            {
                TempData["Loi"] = "Yêu cầu không còn ở trạng thái chờ duyệt.";
                return RedirectToAction(nameof(Index));
            }
            if (yc.Sach == null || yc.Sach.SoLuongCon <= 0)
            {
                TempData["Loi"] = "Sách đã hết, không thể duyệt yêu cầu.";
                return RedirectToAction(nameof(Index));
            }
            var loi = await _service.KiemTraDieuKienMuonAsync(yc.MaDocGia, 0, false);
            if (loi != null)
            {
                TempData["Loi"] = "Không thể duyệt: " + loi;
                return RedirectToAction(nameof(Index));
            }
            yc.TrangThai = TrangThaiYeuCau.DaDuyet;
            await _context.SaveChangesAsync();
            TempData["ThanhCong"] = $"Đã duyệt yêu cầu #{id}. Lập phiếu mượn khi độc giả đến nhận sách.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TuChoi(int id, string? lyDo)
        {
            var yc = await _context.YeuCauMuons.FindAsync(id);
            if (yc == null) return NotFound();
            if (yc.TrangThai != TrangThaiYeuCau.ChoDuyet && yc.TrangThai != TrangThaiYeuCau.DaDuyet)
            {
                TempData["Loi"] = "Không thể từ chối yêu cầu này.";
                return RedirectToAction(nameof(Index));
            }
            yc.TrangThai = TrangThaiYeuCau.TuChoi;
            yc.LyDoTuChoi = string.IsNullOrWhiteSpace(lyDo) ? "Không đáp ứng điều kiện mượn" : lyDo.Trim();
            await _context.SaveChangesAsync();
            TempData["ThanhCong"] = $"Đã từ chối yêu cầu #{id}.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LapPhieu(int id)
        {
            var yc = await _context.YeuCauMuons.AsNoTracking().FirstOrDefaultAsync(y => y.MaYeuCau == id);
            if (yc == null) return NotFound();
            if (yc.TrangThai != TrangThaiYeuCau.DaDuyet && yc.TrangThai != TrangThaiYeuCau.ChoDuyet)
            {
                TempData["Loi"] = "Yêu cầu không hợp lệ để lập phiếu.";
                return RedirectToAction(nameof(Index));
            }

            var kq = await _service.LapPhieuMuonAsync(yc.MaDocGia,
                new List<SachMuonDto> { new() { MaSach = yc.MaSach, SoLuong = 1 } },
                _userManager.GetUserId(User)!, $"Lập từ yêu cầu trực tuyến #{id}", id);
            TempData[kq.Ok ? "ThanhCong" : "Loi"] = kq.ThongBao;
            return kq.Ok
                ? RedirectToAction("ChiTiet", "PhieuMuon", new { id = kq.Ma })
                : RedirectToAction(nameof(Index), new { trangThai = yc.TrangThai });
        }
    }
}
