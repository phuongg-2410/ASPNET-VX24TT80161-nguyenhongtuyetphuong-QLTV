using System.ComponentModel.DataAnnotations;

namespace QuanLyThuVien.Models
{
    public class NhaXuatBan
    {
        [Key]
        public int MaNXB { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên nhà xuất bản")]
        [StringLength(150)]
        [Display(Name = "Tên nhà xuất bản")]
        public string TenNXB { get; set; } = string.Empty;

        [StringLength(255)]
        [Display(Name = "Địa chỉ")]
        public string? DiaChi { get; set; }

        [StringLength(15)]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        [Display(Name = "Số điện thoại")]
        public string? SoDienThoai { get; set; }

        [StringLength(100)]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string? Email { get; set; }

        public ICollection<Sach> Sachs { get; set; } = new List<Sach>();
    }
}
