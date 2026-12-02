using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyThuVien.Data;
using QuanLyThuVien.Models;
using QuanLyThuVien.Services;

namespace QuanLyThuVien.Controllers
{
    /// <summary>Chức năng mượn sách dành cho độc giả.</summary>
    [Authorize(Roles = VaiTro.DocGia)]
    public class MuonSachController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IMuonTraService _service;
        private readonly UserManager<ApplicationUser> _userManager;

        public MuonSachController(ApplicationDbContext context, IMuonTraService service,
                                  UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _service = service;
            _userManager = userManager;
        }

        private async Task<DocGia?> LayDocGiaAsync()
        {
            var userId = _userManager.GetUserId(User);
            return await _context.DocGias.AsNoTracking().FirstOrDefaultAsync(d => d.UserId == userId);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GuiYeuCau(int maSach, DateTime ngayHenLay)
        {
            var dg = await LayDocGiaAsync();
            if (dg == null) return Forbid();

            await _service.CapNhatTrangThaiAsync();
            var kq = await _service.GuiYeuCauAsync(dg.MaDocGia, maSach, ngayHenLay);
            TempData[kq.Ok ? "ThanhCong" : "Loi"] = kq.ThongBao;
            return kq.Ok ? RedirectToAction(nameof(YeuCauCuaToi))
                         : RedirectToAction("ChiTiet", "Sach", new { id = maSach });
        }

        public async Task<IActionResult> YeuCauCuaToi()
        {
            var dg = await LayDocGiaAsync();
            if (dg == null) return Forbid();
            await _service.CapNhatTrangThaiAsync();

            var ds = await _context.YeuCauMuons.AsNoTracking()
                .Include(y => y.Sach)
                .Where(y => y.MaDocGia == dg.MaDocGia)
                .OrderByDescending(y => y.NgayYeuCau)
                .ToListAsync();
            return View(ds);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HuyYeuCau(int id)
        {
            var dg = await LayDocGiaAsync();
            if (dg == null) return Forbid();
            var kq = await _service.HuyYeuCauAsync(id, dg.MaDocGia);
            TempData[kq.Ok ? "ThanhCong" : "Loi"] = kq.ThongBao;
            return RedirectToAction(nameof(YeuCauCuaToi));
        }

        public async Task<IActionResult> DangMuon()
        {
            var dg = await LayDocGiaAsync();
            if (dg == null) return Forbid();
            await _service.CapNhatTrangThaiAsync();

            var ds = await _context.PhieuMuons.AsNoTracking()
                .Include(p => p.ChiTiets).ThenInclude(c => c.Sach)
                .Where(p => p.MaDocGia == dg.MaDocGia
                            && (p.TrangThai == TrangThaiPhieu.DangMuon || p.TrangThai == TrangThaiPhieu.QuaHan))
                .OrderBy(p => p.HanTra)
                .ToListAsync();
            ViewBag.DocGia = dg;
            return View(ds);
        }

        public async Task<IActionResult> LichSu()
        {
            var dg = await LayDocGiaAsync();
            if (dg == null) return Forbid();

            var ds = await _context.PhieuMuons.AsNoTracking()
                .Include(p => p.ChiTiets).ThenInclude(c => c.Sach)
                .Where(p => p.MaDocGia == dg.MaDocGia)
                .OrderByDescending(p => p.NgayMuon)
                .ToListAsync();
            return View(ds);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GiaHan(int id)
        {
            var dg = await LayDocGiaAsync();
            if (dg == null) return Forbid();
            var kq = await _service.GiaHanAsync(id, dg.MaDocGia);
            TempData[kq.Ok ? "ThanhCong" : "Loi"] = kq.ThongBao;
            return RedirectToAction(nameof(DangMuon));
        }
    }
}
