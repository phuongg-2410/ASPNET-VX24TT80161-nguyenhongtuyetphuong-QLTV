using System.ComponentModel.DataAnnotations;

namespace QuanLyThuVien.Models
{
    public class TheLoai
    {
        [Key]
        public int MaTheLoai { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên thể loại")]
        [StringLength(100)]
        [Display(Name = "Tên thể loại")]
        public string TenTheLoai { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Mô tả")]
        public string? MoTa { get; set; }

        public ICollection<Sach> Sachs { get; set; } = new List<Sach>();
    }
}
