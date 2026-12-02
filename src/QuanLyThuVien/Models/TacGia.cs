using System.ComponentModel.DataAnnotations;

namespace QuanLyThuVien.Models
{
    public class TacGia
    {
        [Key]
        public int MaTacGia { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên tác giả")]
        [StringLength(150)]
        [Display(Name = "Tên tác giả")]
        public string TenTacGia { get; set; } = string.Empty;

        [Range(1000, 2100, ErrorMessage = "Năm sinh không hợp lệ")]
        [Display(Name = "Năm sinh")]
        public int? NamSinh { get; set; }

        [StringLength(50)]
        [Display(Name = "Quốc tịch")]
        public string? QuocTich { get; set; }

        [Display(Name = "Tiểu sử")]
        public string? TieuSu { get; set; }

        public ICollection<SachTacGia> SachTacGias { get; set; } = new List<SachTacGia>();
    }
}
