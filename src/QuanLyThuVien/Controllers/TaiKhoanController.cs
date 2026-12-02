using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using QuanLyThuVien.Data;
using QuanLyThuVien.Models;
using QuanLyThuVien.Services;
using QuanLyThuVien.ViewModels;

namespace QuanLyThuVien.Controllers
{
    public class TaiKhoanController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ApplicationDbContext _context;
        private readonly IMuonTraService _service;
        private readonly LibrarySettings _cfg;

        public TaiKhoanController(UserManager<ApplicationUser> userManager,
                                  SignInManager<ApplicationUser> signInManager,
                                  ApplicationDbContext context,
                                  IMuonTraService service,
                                  IOptions<LibrarySettings> options)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
            _service = service;
            _cfg = options.Value;
        }

        // ---------- Đăng ký ----------
        [HttpGet]
        public IActionResult DangKy()
        {
            if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
            return View(new DangKyViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DangKy(DangKyViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                HoTen = model.HoTen,
                PhoneNumber = model.SoDienThoai
            };
            var result = await _userManager.CreateAsync(user, model.MatKhau);
            if (!result.Succeeded)
            {
                foreach (var e in result.Errors) ModelState.AddModelError(string.Empty, e.Description);
                return View(model);
            }

            await _userManager.AddToRoleAsync(user, VaiTro.DocGia);
            _context.DocGias.Add(new DocGia
            {
                UserId = user.Id,
                HoTen = model.HoTen,
                SoDienThoai = model.SoDienThoai,
                MaThe = await _service.SinhMaTheAsync(),
                NgayCapThe = DateTime.Today,
                NgayHetHan = DateTime.Today.AddMonths(_cfg.SoThangHanThe),
                TrangThai = TrangThaiDocGia.HoatDong
            });
            await _context.SaveChangesAsync();

            await _signInManager.SignInAsync(user, isPersistent: false);
            TempData["ThanhCong"] = "Đăng ký tài khoản thành công. Chào mừng bạn đến với thư viện!";
            return RedirectToAction("Index", "Home");
        }

        // ---------- Đăng nhập ----------
        [HttpGet]
        public IActionResult DangNhap(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
            return View(new DangNhapViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DangNhap(DangNhapViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _signInManager.PasswordSignInAsync(model.Email, model.MatKhau, model.GhiNho, lockoutOnFailure: true);
            if (result.IsLockedOut)
            {
                ModelState.AddModelError(string.Empty, "Tài khoản đang bị khóa. Vui lòng thử lại sau hoặc liên hệ thủ thư.");
                return View(model);
            }
            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "Email hoặc mật khẩu không đúng.");
                return View(model);
            }

            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                return LocalRedirect(model.ReturnUrl);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user != null && await _userManager.IsInRoleAsync(user, VaiTro.Admin))
                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
            return RedirectToAction("Index", "Home");
        }

        // ---------- Đăng xuất ----------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DangXuat()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        public IActionResult TuChoi() => View();

        // ---------- Thông tin cá nhân ----------
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> ThongTin()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();
            var dg = await _context.DocGias.AsNoTracking().FirstOrDefaultAsync(d => d.UserId == user.Id);

            var model = new ThongTinCaNhanViewModel
            {
                HoTen = dg?.HoTen ?? user.HoTen,
                Email = user.Email ?? string.Empty,
                SoDienThoai = dg?.SoDienThoai ?? user.PhoneNumber,
                NgaySinh = dg?.NgaySinh,
                GioiTinh = dg?.GioiTinh,
                DiaChi = dg?.DiaChi,
                MaThe = dg?.MaThe ?? string.Empty,
                NgayCapThe = dg?.NgayCapThe ?? DateTime.Today,
                NgayHetHan = dg?.NgayHetHan ?? DateTime.Today,
                TrangThai = dg?.TrangThai ?? string.Empty
            };
            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ThongTin(ThongTinCaNhanViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();
            var dg = await _context.DocGias.FirstOrDefaultAsync(d => d.UserId == user.Id);

            if (!ModelState.IsValid)
            {
                model.Email = user.Email ?? string.Empty;
                model.MaThe = dg?.MaThe ?? string.Empty;
                model.NgayCapThe = dg?.NgayCapThe ?? DateTime.Today;
                model.NgayHetHan = dg?.NgayHetHan ?? DateTime.Today;
                model.TrangThai = dg?.TrangThai ?? string.Empty;
                return View(model);
            }

            user.HoTen = model.HoTen;
            user.PhoneNumber = model.SoDienThoai;
            await _userManager.UpdateAsync(user);

            if (dg != null)
            {
                dg.HoTen = model.HoTen;
                dg.NgaySinh = model.NgaySinh;
                dg.GioiTinh = model.GioiTinh;
                dg.DiaChi = model.DiaChi;
                dg.SoDienThoai = model.SoDienThoai;
                await _context.SaveChangesAsync();
            }

            TempData["ThanhCong"] = "Cập nhật thông tin thành công.";
            return RedirectToAction(nameof(ThongTin));
        }

        // ---------- Đổi mật khẩu ----------
        [Authorize]
        [HttpGet]
        public IActionResult DoiMatKhau() => View(new DoiMatKhauViewModel());

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DoiMatKhau(DoiMatKhauViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var result = await _userManager.ChangePasswordAsync(user, model.MatKhauCu, model.MatKhauMoi);
            if (!result.Succeeded)
            {
                foreach (var e in result.Errors) ModelState.AddModelError(string.Empty, e.Description);
                return View(model);
            }
            await _signInManager.RefreshSignInAsync(user);
            TempData["ThanhCong"] = "Đổi mật khẩu thành công.";
            return RedirectToAction(nameof(ThongTin));
        }
    }
}
