using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyThuVien.Models
{
    public class ChiTietPhieuMuon
    {
        public int MaPhieuMuon { get; set; }
        public int MaSach { get; set; }

        [Range(1, 100)]
        [Display(Name = "Số lượng")]
        public int SoLuong { get; set; } = 1;

        [Display(Name = "Ngày trả")]
        public DateTime? NgayTra { get; set; }

        [StringLength(50)]
        [Display(Name = "Tình trạng trả")]
        public string? TinhTrangTra { get; set; }

        [Column(TypeName = "decimal(18,0)")]
        [Display(Name = "Tiền phạt")]
        public decimal TienPhat { get; set; }

        public PhieuMuon? PhieuMuon { get; set; }
        public Sach? Sach { get; set; }
    }
}
