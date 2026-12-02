using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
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
    public class PhieuMuonController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IMuonTraService _service;
        private readonly UserManager<ApplicationUser> _userManager;

        public PhieuMuonController(ApplicationDbContext context, IMuonTraService service,
                                   UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _service = service;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(string? trangThai, string? tuKhoa, int page = 1)
        {
            await _service.CapNhatTrangThaiAsync();
            var query = _context.PhieuMuons.AsNoTracking()
                .Include(p => p.DocGia)
                .Include(p => p.ChiTiets)
                .AsQueryable();
            if (!string.IsNullOrEmpty(trangThai))
                query = query.Where(p => p.TrangThai == trangThai);
            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                if (int.TryParse(tuKhoa.Trim(), out int maPhieu))
                    query = query.Where(p => p.MaPhieuMuon == maPhieu);
                else
                    query = query.Where(p => p.DocGia!.HoTen.Contains(tuKhoa) || p.DocGia.MaThe.Contains(tuKhoa));
            }
            ViewBag.TrangThai = trangThai;
            ViewBag.TuKhoa = tuKhoa;
            return View(await PaginatedList<PhieuMuon>.CreateAsync(
                query.OrderByDescending(p => p.NgayMuon), page, 15));
        }

        public async Task<IActionResult> Create(int? maDocGia)
        {
            ViewBag.Sachs = await _context.Sachs.AsNoTracking()
                .Where(s => s.SoLuongCon > 0)
                .OrderBy(s => s.TenSach)
                .ToListAsync();
            var model = new LapPhieuMuonViewModel();
            if (maDocGia.HasValue)
            {
                var dg = await _context.DocGias.AsNoTracking().FirstOrDefaultAsync(d => d.MaDocGia == maDocGia);
                if (dg != null)
                {
                    model.MaDocGia = dg.MaDocGia;
                    ViewBag.DocGiaChon = $"{dg.HoTen} – {dg.MaThe}";
                }
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(LapPhieuMuonViewModel model)
        {
            var ds = new List<SachMuonDto>();
            for (int i = 0; i < model.MaSach.Count; i++)
            {
                int sl = i < model.SoLuong.Count ? model.SoLuong[i] : 1;
                ds.Add(new SachMuonDto { MaSach = model.MaSach[i], SoLuong = sl });
            }

            if (ModelState.IsValid)
            {
                var kq = await _service.LapPhieuMuonAsync(model.MaDocGia, ds, _userManager.GetUserId(User)!, model.GhiChu);
                if (kq.Ok)
                {
                    TempData["ThanhCong"] = kq.ThongBao;
                    return RedirectToAction(nameof(ChiTiet), new { id = kq.Ma });
                }
                ModelState.AddModelError(string.Empty, kq.ThongBao);
            }

            ViewBag.Sachs = await _context.Sachs.AsNoTracking()
                .Where(s => s.SoLuongCon > 0).OrderBy(s => s.TenSach).ToListAsync();
            var dg = await _context.DocGias.AsNoTracking().FirstOrDefaultAsync(d => d.MaDocGia == model.MaDocGia);
            if (dg != null) ViewBag.DocGiaChon = $"{dg.HoTen} – {dg.MaThe}";
            return View(model);
        }

        /// <summary>API tìm độc giả (AJAX) khi lập phiếu mượn.</summary>
        [HttpGet]
        public async Task<IActionResult> TimDocGia(string? q)
        {
            if (string.IsNullOrWhiteSpace(q) || q.Trim().Length < 2) return Json(Array.Empty<object>());
            q = q.Trim();
            var homNay = DateTime.Today;
            var ds = await _context.DocGias.AsNoTracking()
                .Where(d => d.HoTen.Contains(q) || d.MaThe.Contains(q) || (d.SoDienThoai != null && d.SoDienThoai.Contains(q)))
                .OrderBy(d => d.HoTen)
                .Take(10)
                .Select(d => new
                {
                    maDocGia = d.MaDocGia,
                    hoTen = d.HoTen,
                    maThe = d.MaThe,
                    soDienThoai = d.SoDienThoai,
                    theConHan = d.TrangThai == TrangThaiDocGia.HoatDong && d.NgayHetHan >= homNay,
                    dangMuon = d.PhieuMuons.SelectMany(p => p.ChiTiets).Where(c => c.NgayTra == null).Sum(c => (int?)c.SoLuong) ?? 0
                })
                .ToListAsync();
            return Json(ds);
        }

        public async Task<IActionResult> ChiTiet(int id)
        {
            await _service.CapNhatTrangThaiAsync();
            var phieu = await _context.PhieuMuons.AsNoTracking()
                .Include(p => p.DocGia)
                .Include(p => p.NguoiLap)
                .Include(p => p.ChiTiets).ThenInclude(c => c.Sach)
                .FirstOrDefaultAsync(p => p.MaPhieuMuon == id);
            if (phieu == null) return NotFound();

            ViewBag.PhatDuKien = phieu.ChiTiets.ToDictionary(
                c => c.MaSach,
                c => c.NgayTra == null ? _service.TinhTienPhat(phieu.HanTra, DateTime.Now, c.SoLuong) : 0m);
            return View(phieu);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TraSach(int maPhieu, int maSach, string tinhTrang, decimal boiThuong = 0)
        {
            var kq = await _service.TraSachAsync(maPhieu, maSach, tinhTrang, boiThuong);
            TempData[kq.Ok ? "ThanhCong" : "Loi"] = kq.ThongBao;
            return RedirectToAction(nameof(ChiTiet), new { id = maPhieu });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GiaHan(int id)
        {
            var kq = await _service.GiaHanAsync(id);
            TempData[kq.Ok ? "ThanhCong" : "Loi"] = kq.ThongBao;
            return RedirectToAction(nameof(ChiTiet), new { id });
        }

        public async Task<IActionResult> In(int id)
        {
            var phieu = await _context.PhieuMuons.AsNoTracking()
                .Include(p => p.DocGia)
                .Include(p => p.NguoiLap)
                .Include(p => p.ChiTiets).ThenInclude(c => c.Sach)
                .FirstOrDefaultAsync(p => p.MaPhieuMuon == id);
            return phieu == null ? NotFound() : View(phieu);
        }
    }
}
