using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyThuVien.Data;
using QuanLyThuVien.Models;

namespace QuanLyThuVien.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = VaiTro.Admin)]
    public class NhaXuatBanController : Controller
    {
        private readonly ApplicationDbContext _context;
        public NhaXuatBanController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index(string? tuKhoa)
        {
            var query = _context.NhaXuatBans.AsNoTracking().Include(n => n.Sachs).AsQueryable();
            if (!string.IsNullOrWhiteSpace(tuKhoa))
                query = query.Where(n => n.TenNXB.Contains(tuKhoa));
            ViewBag.TuKhoa = tuKhoa;
            return View(await query.OrderBy(n => n.TenNXB).ToListAsync());
        }

        public IActionResult Create() => View("Form", new NhaXuatBan());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(NhaXuatBan model)
        {
            if (!ModelState.IsValid) return View("Form", model);
            _context.NhaXuatBans.Add(model);
            await _context.SaveChangesAsync();
            TempData["ThanhCong"] = "Thêm nhà xuất bản thành công.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var item = await _context.NhaXuatBans.FindAsync(id);
            return item == null ? NotFound() : View("Form", item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, NhaXuatBan model)
        {
            if (id != model.MaNXB) return BadRequest();
            if (!ModelState.IsValid) return View("Form", model);
            _context.NhaXuatBans.Update(model);
            await _context.SaveChangesAsync();
            TempData["ThanhCong"] = "Cập nhật nhà xuất bản thành công.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.NhaXuatBans.FindAsync(id);
            if (item == null) return NotFound();
            if (await _context.Sachs.AnyAsync(s => s.MaNXB == id))
            {
                TempData["Loi"] = $"Không thể xóa \"{item.TenNXB}\" vì vẫn còn sách của nhà xuất bản này.";
                return RedirectToAction(nameof(Index));
            }
            _context.NhaXuatBans.Remove(item);
            await _context.SaveChangesAsync();
            TempData["ThanhCong"] = "Đã xóa nhà xuất bản.";
            return RedirectToAction(nameof(Index));
        }
    }
}
