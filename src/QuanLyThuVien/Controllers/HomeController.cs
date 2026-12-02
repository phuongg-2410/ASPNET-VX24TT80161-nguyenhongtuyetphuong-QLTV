using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyThuVien.Data;
using QuanLyThuVien.Models;
using QuanLyThuVien.ViewModels;

namespace QuanLyThuVien.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var model = new HomeViewModel
            {
                SachMoi = await _context.Sachs.AsNoTracking()
                    .Include(s => s.SachTacGias).ThenInclude(x => x.TacGia)
                    .OrderByDescending(s => s.NgayTao).ThenByDescending(s => s.MaSach)
                    .Take(8).ToListAsync(),
                TheLoais = await _context.TheLoais.AsNoTracking().OrderBy(t => t.TenTheLoai).ToListAsync()
            };

            var topIds = await _context.ChiTietPhieuMuons
                .GroupBy(c => c.MaSach)
                .Select(g => new { MaSach = g.Key, SoLuot = g.Sum(x => x.SoLuong) })
                .OrderByDescending(x => x.SoLuot)
                .Take(4)
                .Select(x => x.MaSach)
                .ToListAsync();
            var top = await _context.Sachs.AsNoTracking()
                .Include(s => s.SachTacGias).ThenInclude(x => x.TacGia)
                .Where(s => topIds.Contains(s.MaSach))
                .ToListAsync();
            model.SachMuonNhieu = top.OrderBy(s => topIds.IndexOf(s.MaSach)).ToList();

            return View(model);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
