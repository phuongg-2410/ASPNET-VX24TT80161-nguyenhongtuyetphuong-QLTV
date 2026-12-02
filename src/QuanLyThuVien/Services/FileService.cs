namespace QuanLyThuVien.Services
{
    public interface IFileService
    {
        Task<string> LuuAnhBiaAsync(IFormFile file);
        void XoaAnh(string? duongDan);
    }

    /// <summary>Lưu / xóa ảnh bìa sách trong wwwroot/images/sach.</summary>
    public class FileService : IFileService
    {
        private static readonly string[] DinhDangHopLe = { ".jpg", ".jpeg", ".png", ".webp" };
        private const long DungLuongToiDa = 2 * 1024 * 1024; // 2 MB
        private readonly IWebHostEnvironment _env;

        public FileService(IWebHostEnvironment env) => _env = env;

        public async Task<string> LuuAnhBiaAsync(IFormFile file)
        {
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!DinhDangHopLe.Contains(ext))
                throw new InvalidOperationException("Ảnh bìa chỉ chấp nhận định dạng .jpg, .jpeg, .png, .webp.");
            if (file.Length > DungLuongToiDa)
                throw new InvalidOperationException("Ảnh bìa không được vượt quá 2 MB.");

            var thuMuc = Path.Combine(_env.WebRootPath, "images", "sach");
            Directory.CreateDirectory(thuMuc);
            var tenFile = Guid.NewGuid().ToString("N") + ext;
            await using var stream = new FileStream(Path.Combine(thuMuc, tenFile), FileMode.Create);
            await file.CopyToAsync(stream);
            return "/images/sach/" + tenFile;
        }

        public void XoaAnh(string? duongDan)
        {
            if (string.IsNullOrEmpty(duongDan) || !duongDan.StartsWith("/images/sach/")) return;
            var path = Path.Combine(_env.WebRootPath, duongDan.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (File.Exists(path)) File.Delete(path);
        }
    }
}
