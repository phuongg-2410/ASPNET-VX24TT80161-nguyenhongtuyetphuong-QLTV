using System.ComponentModel.DataAnnotations;

namespace QuanLyThuVien.Models
{
    public class SachTacGia
    {
        public int MaSach { get; set; }
        public int MaTacGia { get; set; }

        [StringLength(50)]
        [Display(Name = "Vai trò")]
        public string? VaiTro { get; set; } = "Tác giả";

        public Sach? Sach { get; set; }
        public TacGia? TacGia { get; set; }
    }
}
