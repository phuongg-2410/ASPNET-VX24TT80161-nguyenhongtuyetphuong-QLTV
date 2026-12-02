using System.ComponentModel.DataAnnotations;

namespace QuanLyThuVien.Models
{
    public class DocGia
    {
        [Key]
        public int MaDocGia { get; set; }

        [Required]
        [StringLength(450)]
        public string UserId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        [StringLength(100)]
        [Display(Name = "Họ tên")]
        public string HoTen { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        [Display(Name = "Ngày sinh")]
        public DateTime? NgaySinh { get; set; }

        [StringLength(10)]
        [Display(Name = "Giới tính")]
        public string? GioiTinh { get; set; }

        [StringLength(255)]
        [Display(Name = "Địa chỉ")]
        public string? DiaChi { get; set; }

        [StringLength(15)]
        [Display(Name = "Số điện thoại")]
        public string? SoDienThoai { get; set; }

        [Required]
        [StringLength(20)]
        [Display(Name = "Mã thẻ")]
        public string MaThe { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        [Display(Name = "Ngày cấp thẻ")]
        public DateTime NgayCapThe { get; set; } = DateTime.Today;

        [DataType(DataType.Date)]
        [Display(Name = "Ngày hết hạn")]
        public DateTime NgayHetHan { get; set; } = DateTime.Today.AddMonths(12);

        [Required]
        [StringLength(20)]
        [Display(Name = "Trạng thái")]
        public string TrangThai { get; set; } = TrangThaiDocGia.HoatDong;

        public ApplicationUser? User { get; set; }
        public ICollection<PhieuMuon> PhieuMuons { get; set; } = new List<PhieuMuon>();
        public ICollection<YeuCauMuon> YeuCauMuons { get; set; } = new List<YeuCauMuon>();

        public bool TheConHan => TrangThai == TrangThaiDocGia.HoatDong && NgayHetHan.Date >= DateTime.Today;
    }
}
