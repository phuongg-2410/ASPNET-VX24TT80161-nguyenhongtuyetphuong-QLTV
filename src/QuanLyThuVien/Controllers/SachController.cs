using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyThuVien.Data;
using QuanLyThuVien.Models;
using QuanLyThuVien.Services;

namespace QuanLyThuVien.Controllers
{
    /// <summary>Tra cứu sách dành cho khách và độc giả.</summary>
    public class SachController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SachController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index(string? tuKhoa, int? maTheLoai, int? maNXB, string? sapXep, int page = 1)
        {
            const int pageSize = 12;
            var query = _context.Sachs.AsNoTracking()
                .Include(s => s.TheLoai)
                .Include(s => s.NhaXuatBan)
                .Include(s => s.SachTacGias).ThenInclude(x => x.TacGia)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                tuKhoa = tuKhoa.Trim();
                query = query.Where(s => s.TenSach.Contains(tuKhoa)
                    || (s.ISBN != null && s.ISBN.Contains(tuKhoa))
                    || s.SachTacGias.Any(x => x.TacGia!.TenTacGia.Contains(tuKhoa)));
            }
            if (maTheLoai.HasValue)
                query = query.Where(s => s.MaTheLoai == maTheLoai.Value);
            if (maNXB.HasValue)
                query = query.Where(s => s.MaNXB == maNXB.Value);

            query = sapXep switch
            {
                "ten" => query.OrderBy(s => s.TenSach),
                "nam" => query.OrderByDescending(s => s.NamXuatBan),
                "con" => query.OrderByDescending(s => s.SoLuongCon),
                _ => query.OrderByDescending(s => s.NgayTao).ThenByDescending(s => s.MaSach)
            };

            ViewBag.TuKhoa = tuKhoa;
            ViewBag.MaTheLoai = maTheLoai;
            ViewBag.MaNXB = maNXB;
            ViewBag.SapXep = sapXep;
            ViewBag.TheLoais = await _context.TheLoais.AsNoTracking().OrderBy(t => t.TenTheLoai).ToListAsync();
            ViewBag.NhaXuatBans = await _context.NhaXuatBans.AsNoTracking().OrderBy(n => n.TenNXB).ToListAsync();

            var model = await PaginatedList<Sach>.CreateAsync(query, page, pageSize);
            return View(model);
        }

        public async Task<IActionResult> ChiTiet(int id)
        {
            var sach = await _context.Sachs.AsNoTracking()
                .Include(s => s.TheLoai)
                .Include(s => s.NhaXuatBan)
                .Include(s => s.SachTacGias).ThenInclude(x => x.TacGia)
                .FirstOrDefaultAsync(s => s.MaSach == id);
            if (sach == null) return NotFound();

            ViewBag.SachCungTheLoai = await _context.Sachs.AsNoTracking()
                .Where(s => s.MaTheLoai == sach.MaTheLoai && s.MaSach != id)
                .OrderByDescending(s => s.NgayTao)
                .Take(4)
                .ToListAsync();
            return View(sach);
        }
    }
}
