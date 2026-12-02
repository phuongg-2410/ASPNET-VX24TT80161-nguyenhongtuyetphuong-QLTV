using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyThuVien.Data;
using QuanLyThuVien.Models;
using QuanLyThuVien.Services;

namespace QuanLyThuVien.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = VaiTro.Admin)]
    public class TacGiaController : Controller
    {
        private readonly ApplicationDbContext _context;
        public TacGiaController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index(string? tuKhoa, int page = 1)
        {
            var query = _context.TacGias.AsNoTracking().Include(t => t.SachTacGias).AsQueryable();
            if (!string.IsNullOrWhiteSpace(tuKhoa))
                query = query.Where(t => t.TenTacGia.Contains(tuKhoa) || (t.QuocTich != null && t.QuocTich.Contains(tuKhoa)));
            ViewBag.TuKhoa = tuKhoa;
            return View(await PaginatedList<TacGia>.CreateAsync(query.OrderBy(t => t.TenTacGia), page, 15));
        }

        public IActionResult Create() => View("Form", new TacGia());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TacGia model)
        {
            if (!ModelState.IsValid) return View("Form", model);
            _context.TacGias.Add(model);
            await _context.SaveChangesAsync();
            TempData["ThanhCong"] = "Thêm tác giả thành công.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var item = await _context.TacGias.FindAsync(id);
            return item == null ? NotFound() : View("Form", item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TacGia model)
        {
            if (id != model.MaTacGia) return BadRequest();
            if (!ModelState.IsValid) return View("Form", model);
            _context.TacGias.Update(model);
            await _context.SaveChangesAsync();
            TempData["ThanhCong"] = "Cập nhật tác giả thành công.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.TacGias.FindAsync(id);
            if (item == null) return NotFound();
            if (await _context.SachTacGias.AnyAsync(x => x.MaTacGia == id))
            {
                TempData["Loi"] = $"Không thể xóa tác giả \"{item.TenTacGia}\" vì đang có sách gắn với tác giả này.";
                return RedirectToAction(nameof(Index));
            }
            _context.TacGias.Remove(item);
            await _context.SaveChangesAsync();
            TempData["ThanhCong"] = "Đã xóa tác giả.";
            return RedirectToAction(nameof(Index));
        }
    }
}
