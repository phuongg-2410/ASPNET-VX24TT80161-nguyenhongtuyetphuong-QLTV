using Microsoft.EntityFrameworkCore;

namespace QuanLyThuVien.Services
{
    public interface IPhanTrang
    {
        int PageIndex { get; }
        int TotalPages { get; }
        int TotalCount { get; }
    }

    /// <summary>Danh sách có phân trang phía server.</summary>
    public class PaginatedList<T> : List<T>, IPhanTrang
    {
        public int PageIndex { get; }
        public int TotalPages { get; }
        public int TotalCount { get; }

        public PaginatedList(List<T> items, int count, int pageIndex, int pageSize)
        {
            PageIndex = pageIndex;
            TotalCount = count;
            TotalPages = (int)Math.Ceiling(count / (double)pageSize);
            AddRange(items);
        }

        public static async Task<PaginatedList<T>> CreateAsync(IQueryable<T> source, int pageIndex, int pageSize)
        {
            if (pageIndex < 1) pageIndex = 1;
            var count = await source.CountAsync();
            var items = await source.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToListAsync();
            return new PaginatedList<T>(items, count, pageIndex, pageSize);
        }
    }
}
