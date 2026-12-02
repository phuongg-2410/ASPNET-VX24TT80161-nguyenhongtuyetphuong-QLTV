using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyThuVien.Data;
using QuanLyThuVien.Models;

namespace QuanLyThuVien.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = VaiTro.Admin)]
    public class TheLoaiController : Controller
    {
        private readonly ApplicationDbContext _context;
        public TheLoaiController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index(string? tuKhoa)
        {
            var query = _context.TheLoais.AsNoTracking().Include(t => t.Sachs).AsQueryable();
            if (!string.IsNullOrWhiteSpace(tuKhoa))
                query = query.Where(t => t.TenTheLoai.Contains(tuKhoa));
            ViewBag.TuKhoa = tuKhoa;
            return View(await query.OrderBy(t => t.TenTheLoai).ToListAsync());
        }

        public IActionResult Create() => View("Form", new TheLoai());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TheLoai model)
        {
            if (await _context.TheLoais.AnyAsync(t => t.TenTheLoai == model.TenTheLoai))
                ModelState.AddModelError(nameof(model.TenTheLoai), "Tên thể loại đã tồn tại.");
            if (!ModelState.IsValid) return View("Form", model);

            _context.TheLoais.Add(model);
            await _context.SaveChangesAsync();
            TempData["ThanhCong"] = "Thêm thể loại thành công.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var item = await _context.TheLoais.FindAsync(id);
            return item == null ? NotFound() : View("Form", item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TheLoai model)
        {
            if (id != model.MaTheLoai) return BadRequest();
            if (await _context.TheLoais.AnyAsync(t => t.TenTheLoai == model.TenTheLoai && t.MaTheLoai != id))
                ModelState.AddModelError(nameof(model.TenTheLoai), "Tên thể loại đã tồn tại.");
            if (!ModelState.IsValid) return View("Form", model);

            _context.TheLoais.Update(model);
            await _context.SaveChangesAsync();
            TempData["ThanhCong"] = "Cập nhật thể loại thành công.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.TheLoais.FindAsync(id);
            if (item == null) return NotFound();
            if (await _context.Sachs.AnyAsync(s => s.MaTheLoai == id))
            {
                TempData["Loi"] = $"Không thể xóa thể loại \"{item.TenTheLoai}\" vì vẫn còn sách thuộc thể loại này.";
                return RedirectToAction(nameof(Index));
            }
            _context.TheLoais.Remove(item);
            await _context.SaveChangesAsync();
            TempData["ThanhCong"] = "Đã xóa thể loại.";
            return RedirectToAction(nameof(Index));
        }
    }
}
