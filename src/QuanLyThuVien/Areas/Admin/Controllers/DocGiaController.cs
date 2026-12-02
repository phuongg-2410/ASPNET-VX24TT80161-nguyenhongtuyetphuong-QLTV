using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using QuanLyThuVien.Data;
using QuanLyThuVien.Models;
using QuanLyThuVien.Services;
using QuanLyThuVien.ViewModels;

namespace QuanLyThuVien.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = VaiTro.Admin)]
    public class DocGiaController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMuonTraService _service;
        private readonly LibrarySettings _cfg;

        public DocGiaController(ApplicationDbContext context, UserManager<ApplicationUser> userManager,
                                IMuonTraService service, IOptions<LibrarySettings> options)
        {
            _context = context;
            _userManager = userManager;
            _service = service;
            _cfg = options.Value;
        }

        public async Task<IActionResult> Index(string? tuKhoa, string? trangThai, int page = 1)
        {
            var query = _context.DocGias.AsNoTracking().Include(d => d.User).AsQueryable();
            if (!string.IsNullOrWhiteSpace(tuKhoa))
                query = query.Where(d => d.HoTen.Contains(tuKhoa) || d.MaThe.Contains(tuKhoa)
                    || (d.SoDienThoai != null && d.SoDienThoai.Contains(tuKhoa))
                    || (d.User != null && d.User.Email!.Contains(tuKhoa)));
            var homNay = DateTime.Today;
            query = trangThai switch
            {
                "HoatDong" => query.Where(d => d.TrangThai == TrangThaiDocGia.HoatDong && d.NgayHetHan >= homNay),
                "HetHan" => query.Where(d => d.NgayHetHan < homNay),
                "BiKhoa" => query.Where(d => d.TrangThai == TrangThaiDocGia.BiKhoa),
                _ => query
            };
            ViewBag.TuKhoa = tuKhoa;
            ViewBag.TrangThai = trangThai;
            return View(await PaginatedList<DocGia>.CreateAsync(query.OrderByDescending(d => d.MaDocGia), page, 15));
        }

        public async Task<IActionResult> ChiTiet(int id)
        {
            await _service.CapNhatTrangThaiAsync();
            var dg = await _context.DocGias.AsNoTracking()
                .Include(d => d.User)
                .Include(d => d.PhieuMuons).ThenInclude(p => p.ChiTiets).ThenInclude(c => c.Sach)
                .FirstOrDefaultAsync(d => d.MaDocGia == id);
            return dg == null ? NotFound() : View(dg);
        }

        // Thủ thư tạo tài khoản độc giả tại quầy
        public IActionResult Create() => View(new DangKyViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DangKyViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                HoTen = model.HoTen,
                PhoneNumber = model.SoDienThoai,
                EmailConfirmed = true
            };
            var rs = await _userManager.CreateAsync(user, model.MatKhau);
            if (!rs.Succeeded)
            {
                foreach (var e in rs.Errors) ModelState.AddModelError(string.Empty, e.Description);
                return View(model);
            }
            await _userManager.AddToRoleAsync(user, VaiTro.DocGia);
            var dg = new DocGia
            {
                UserId = user.Id,
                HoTen = model.HoTen,
                SoDienThoai = model.SoDienThoai,
                MaThe = await _service.SinhMaTheAsync(),
                NgayCapThe = DateTime.Today,
                NgayHetHan = DateTime.Today.AddMonths(_cfg.SoThangHanThe)
            };
            _context.DocGias.Add(dg);
            await _context.SaveChangesAsync();
            TempData["ThanhCong"] = $"Đã tạo độc giả {dg.HoTen} – mã thẻ {dg.MaThe}.";
            return RedirectToAction(nameof(ChiTiet), new { id = dg.MaDocGia });
        }

        public async Task<IActionResult> Edit(int id)
        {
            var dg = await _context.DocGias.Include(d => d.User).FirstOrDefaultAsync(d => d.MaDocGia == id);
            return dg == null ? NotFound() : View(dg);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DocGia model)
        {
            ModelState.Remove(nameof(DocGia.UserId));
            ModelState.Remove(nameof(DocGia.MaThe));
            ModelState.Remove(nameof(DocGia.TrangThai));
            var dg = await _context.DocGias.Include(d => d.User).FirstOrDefaultAsync(d => d.MaDocGia == id);
            if (dg == null) return NotFound();
            if (model.NgayHetHan.Date < model.NgayCapThe.Date)
                ModelState.AddModelError(nameof(model.NgayHetHan), "Ngày hết hạn phải sau ngày cấp thẻ.");
            if (!ModelState.IsValid)
            {
                model.User = dg.User;
                model.MaThe = dg.MaThe;
                model.TrangThai = dg.TrangThai;
                return View(model);
            }

            dg.HoTen = model.HoTen;
            dg.NgaySinh = model.NgaySinh;
            dg.GioiTinh = model.GioiTinh;
            dg.DiaChi = model.DiaChi;
            dg.SoDienThoai = model.SoDienThoai;
            dg.NgayCapThe = model.NgayCapThe;
            dg.NgayHetHan = model.NgayHetHan;
            if (dg.User != null)
            {
                dg.User.HoTen = model.HoTen;
                dg.User.PhoneNumber = model.SoDienThoai;
            }
            await _context.SaveChangesAsync();
            TempData["ThanhCong"] = "Cập nhật thông tin độc giả thành công.";
            return RedirectToAction(nameof(ChiTiet), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GiaHanThe(int id)
        {
            var dg = await _context.DocGias.FindAsync(id);
            if (dg == null) return NotFound();
            var mocTinh = dg.NgayHetHan.Date < DateTime.Today ? DateTime.Today : dg.NgayHetHan.Date;
            dg.NgayHetHan = mocTinh.AddMonths(_cfg.SoThangHanThe);
            await _context.SaveChangesAsync();
            TempData["ThanhCong"] = $"Đã gia hạn thẻ đến ngày {dg.NgayHetHan:dd/MM/yyyy}.";
            return RedirectToAction(nameof(ChiTiet), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> KhoaMo(int id)
        {
            var dg = await _context.DocGias.Include(d => d.User).FirstOrDefaultAsync(d => d.MaDocGia == id);
            if (dg == null || dg.User == null) return NotFound();

            if (dg.TrangThai == TrangThaiDocGia.HoatDong)
            {
                dg.TrangThai = TrangThaiDocGia.BiKhoa;
                await _userManager.SetLockoutEnabledAsync(dg.User, true);
                await _userManager.SetLockoutEndDateAsync(dg.User, DateTimeOffset.MaxValue);
                TempData["ThanhCong"] = $"Đã khóa tài khoản độc giả {dg.HoTen}.";
            }
            else
            {
                dg.TrangThai = TrangThaiDocGia.HoatDong;
                await _userManager.SetLockoutEndDateAsync(dg.User, null);
                await _userManager.ResetAccessFailedCountAsync(dg.User);
                TempData["ThanhCong"] = $"Đã mở khóa tài khoản độc giả {dg.HoTen}.";
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(ChiTiet), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DatLaiMatKhau(int id)
        {
            var dg = await _context.DocGias.Include(d => d.User).FirstOrDefaultAsync(d => d.MaDocGia == id);
            if (dg == null || dg.User == null) return NotFound();

            var matKhauMoi = "tv" + Random.Shared.Next(100000, 999999);
            var token = await _userManager.GeneratePasswordResetTokenAsync(dg.User);
            var rs = await _userManager.ResetPasswordAsync(dg.User, token, matKhauMoi);
            TempData[rs.Succeeded ? "ThanhCong" : "Loi"] = rs.Succeeded
                ? $"Mật khẩu mới của độc giả {dg.HoTen} là: {matKhauMoi} (hãy yêu cầu độc giả đổi mật khẩu sau khi đăng nhập)."
                : string.Join(" ", rs.Errors.Select(e => e.Description));
            return RedirectToAction(nameof(ChiTiet), new { id });
        }
    }
}
