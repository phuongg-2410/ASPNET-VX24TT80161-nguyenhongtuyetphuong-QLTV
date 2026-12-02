using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLyThuVien.Data;
using QuanLyThuVien.Models;
using QuanLyThuVien.Services;

namespace QuanLyThuVien.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = VaiTro.Admin)]
    public class SachController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileService _fileService;

        public SachController(ApplicationDbContext context, IFileService fileService)
        {
            _context = context;
            _fileService = fileService;
        }

        public async Task<IActionResult> Index(string? tuKhoa, int? maTheLoai, int page = 1)
        {
            var query = _context.Sachs.AsNoTracking()
                .Include(s => s.TheLoai)
                .Include(s => s.NhaXuatBan)
                .Include(s => s.SachTacGias).ThenInclude(x => x.TacGia)
                .AsQueryable();
            if (!string.IsNullOrWhiteSpace(tuKhoa))
                query = query.Where(s => s.TenSach.Contains(tuKhoa)
                    || (s.ISBN != null && s.ISBN.Contains(tuKhoa))
                    || s.SachTacGias.Any(x => x.TacGia!.TenTacGia.Contains(tuKhoa)));
            if (maTheLoai.HasValue)
                query = query.Where(s => s.MaTheLoai == maTheLoai.Value);

            ViewBag.TuKhoa = tuKhoa;
            ViewBag.TheLoais = new SelectList(await _context.TheLoais.OrderBy(t => t.TenTheLoai).ToListAsync(),
                                              "MaTheLoai", "TenTheLoai", maTheLoai);
            var model = await PaginatedList<Sach>.CreateAsync(
                query.OrderByDescending(s => s.NgayTao).ThenByDescending(s => s.MaSach), page, 10);
            return View(model);
        }

        private async Task NapDanhMucAsync(Sach? sach = null, IEnumerable<int>? tacGiaIds = null)
        {
            ViewBag.TheLoais = new SelectList(await _context.TheLoais.OrderBy(t => t.TenTheLoai).ToListAsync(),
                                              "MaTheLoai", "TenTheLoai", sach?.MaTheLoai);
            ViewBag.NhaXuatBans = new SelectList(await _context.NhaXuatBans.OrderBy(n => n.TenNXB).ToListAsync(),
                                                 "MaNXB", "TenNXB", sach?.MaNXB);
            ViewBag.TacGias = new MultiSelectList(await _context.TacGias.OrderBy(t => t.TenTacGia).ToListAsync(),
                                                  "MaTacGia", "TenTacGia", tacGiaIds ?? Enumerable.Empty<int>());
        }

        public async Task<IActionResult> Create()
        {
            await NapDanhMucAsync();
            return View("Form", new Sach { SoLuong = 1 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Sach model, int[] tacGiaIds, IFormFile? anhBiaFile)
        {
            await KiemTraChungAsync(model, tacGiaIds);
            if (ModelState.IsValid && anhBiaFile != null && anhBiaFile.Length > 0)
            {
                try { model.AnhBia = await _fileService.LuuAnhBiaAsync(anhBiaFile); }
                catch (InvalidOperationException ex) { ModelState.AddModelError("AnhBia", ex.Message); }
            }
            if (!ModelState.IsValid)
            {
                await NapDanhMucAsync(model, tacGiaIds);
                return View("Form", model);
            }

            model.SoLuongCon = model.SoLuong;
            model.NgayTao = DateTime.Now;
            model.ISBN = string.IsNullOrWhiteSpace(model.ISBN) ? null : model.ISBN.Trim();
            foreach (var id in tacGiaIds.Distinct())
                model.SachTacGias.Add(new SachTacGia { MaTacGia = id, VaiTro = "Tác giả" });

            _context.Sachs.Add(model);
            await _context.SaveChangesAsync();
            TempData["ThanhCong"] = $"Đã thêm sách \"{model.TenSach}\".";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var sach = await _context.Sachs.Include(s => s.SachTacGias).FirstOrDefaultAsync(s => s.MaSach == id);
            if (sach == null) return NotFound();
            await NapDanhMucAsync(sach, sach.SachTacGias.Select(x => x.MaTacGia));
            return View("Form", sach);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Sach model, int[] tacGiaIds, IFormFile? anhBiaFile)
        {
            if (id != model.MaSach) return BadRequest();
            var sach = await _context.Sachs.Include(s => s.SachTacGias).FirstOrDefaultAsync(s => s.MaSach == id);
            if (sach == null) return NotFound();

            await KiemTraChungAsync(model, tacGiaIds);
            int dangChoMuon = sach.SoLuong - sach.SoLuongCon;
            if (model.SoLuong < dangChoMuon)
                ModelState.AddModelError(nameof(model.SoLuong), $"Số lượng không được nhỏ hơn số cuốn đang cho mượn ({dangChoMuon}).");

            string? anhMoi = null;
            if (ModelState.IsValid && anhBiaFile != null && anhBiaFile.Length > 0)
            {
                try { anhMoi = await _fileService.LuuAnhBiaAsync(anhBiaFile); }
                catch (InvalidOperationException ex) { ModelState.AddModelError("AnhBia", ex.Message); }
            }
            if (!ModelState.IsValid)
            {
                model.AnhBia = sach.AnhBia;
                await NapDanhMucAsync(model, tacGiaIds);
                return View("Form", model);
            }

            sach.TenSach = model.TenSach;
            sach.MaTheLoai = model.MaTheLoai;
            sach.MaNXB = model.MaNXB;
            sach.NamXuatBan = model.NamXuatBan;
            sach.ISBN = string.IsNullOrWhiteSpace(model.ISBN) ? null : model.ISBN.Trim();
            sach.SoTrang = model.SoTrang;
            sach.MoTa = model.MoTa;
            sach.SoLuong = model.SoLuong;
            sach.SoLuongCon = model.SoLuong - dangChoMuon;
            if (anhMoi != null)
            {
                _fileService.XoaAnh(sach.AnhBia);
                sach.AnhBia = anhMoi;
            }

            // Cập nhật danh sách tác giả
            var canXoa = sach.SachTacGias.Where(x => !tacGiaIds.Contains(x.MaTacGia)).ToList();
            var daCo = sach.SachTacGias.Select(x => x.MaTacGia).ToList();
            var canThem = tacGiaIds.Distinct().Where(t => !daCo.Contains(t)).ToList();
            _context.SachTacGias.RemoveRange(canXoa);
            foreach (var tgId in canThem)
                _context.SachTacGias.Add(new SachTacGia { MaSach = sach.MaSach, MaTacGia = tgId, VaiTro = "Tác giả" });

            await _context.SaveChangesAsync();
            TempData["ThanhCong"] = $"Đã cập nhật sách \"{sach.TenSach}\".";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var sach = await _context.Sachs.FindAsync(id);
            if (sach == null) return NotFound();
            if (await _context.ChiTietPhieuMuons.AnyAsync(c => c.MaSach == id))
            {
                TempData["Loi"] = $"Không thể xóa sách \"{sach.TenSach}\" vì đã có lịch sử mượn trả.";
                return RedirectToAction(nameof(Index));
            }
            _context.YeuCauMuons.RemoveRange(_context.YeuCauMuons.Where(y => y.MaSach == id));
            _context.Sachs.Remove(sach);
            await _context.SaveChangesAsync();
            _fileService.XoaAnh(sach.AnhBia);
            TempData["ThanhCong"] = "Đã xóa sách.";
            return RedirectToAction(nameof(Index));
        }

        private async Task KiemTraChungAsync(Sach model, int[] tacGiaIds)
        {
            if (tacGiaIds == null || tacGiaIds.Length == 0)
                ModelState.AddModelError("TacGia", "Vui lòng chọn ít nhất một tác giả.");
            if (!string.IsNullOrWhiteSpace(model.ISBN))
            {
                var isbn = model.ISBN.Trim();
                if (await _context.Sachs.AnyAsync(s => s.ISBN == isbn && s.MaSach != model.MaSach))
                    ModelState.AddModelError(nameof(model.ISBN), "ISBN đã tồn tại.");
            }
        }
    }
}
