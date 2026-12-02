using System.ComponentModel.DataAnnotations;

namespace QuanLyThuVien.Models
{
    public class Sach
    {
        [Key]
        public int MaSach { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên sách")]
        [StringLength(200)]
        [Display(Name = "Tên sách")]
        public string TenSach { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn thể loại")]
        [Display(Name = "Thể loại")]
        public int MaTheLoai { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn nhà xuất bản")]
        [Display(Name = "Nhà xuất bản")]
        public int MaNXB { get; set; }

        [Range(1900, 2100, ErrorMessage = "Năm xuất bản từ 1900 đến 2100")]
        [Display(Name = "Năm xuất bản")]
        public int? NamXuatBan { get; set; }

        [StringLength(20)]
        public string? ISBN { get; set; }

        [Range(1, 100000, ErrorMessage = "Số trang không hợp lệ")]
        [Display(Name = "Số trang")]
        public int? SoTrang { get; set; }

        [Range(0, 100000, ErrorMessage = "Số lượng không hợp lệ")]
        [Display(Name = "Số lượng")]
        public int SoLuong { get; set; }

        [Display(Name = "Số lượng còn")]
        public int SoLuongCon { get; set; }

        [StringLength(255)]
        [Display(Name = "Ảnh bìa")]
        public string? AnhBia { get; set; }

        [Display(Name = "Mô tả")]
        public string? MoTa { get; set; }

        [Display(Name = "Ngày tạo")]
        public DateTime NgayTao { get; set; } = DateTime.Now;

        public TheLoai? TheLoai { get; set; }
        public NhaXuatBan? NhaXuatBan { get; set; }
        public ICollection<SachTacGia> SachTacGias { get; set; } = new List<SachTacGia>();
        public ICollection<ChiTietPhieuMuon> ChiTietPhieuMuons { get; set; } = new List<ChiTietPhieuMuon>();
        public ICollection<YeuCauMuon> YeuCauMuons { get; set; } = new List<YeuCauMuon>();

        /// <summary>Chuỗi tên các tác giả, phân cách bằng dấu phẩy.</summary>
        public string TenTacGias => string.Join(", ",
            SachTacGias.Where(x => x.TacGia != null).Select(x => x.TacGia!.TenTacGia));
    }
}
