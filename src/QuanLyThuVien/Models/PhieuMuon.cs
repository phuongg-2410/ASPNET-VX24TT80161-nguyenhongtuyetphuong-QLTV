using System.ComponentModel.DataAnnotations;

namespace QuanLyThuVien.Models
{
    public class PhieuMuon
    {
        [Key]
        [Display(Name = "Mã phiếu")]
        public int MaPhieuMuon { get; set; }

        [Display(Name = "Độc giả")]
        public int MaDocGia { get; set; }

        [StringLength(450)]
        public string? NguoiLapId { get; set; }

        [Display(Name = "Ngày mượn")]
        public DateTime NgayMuon { get; set; } = DateTime.Now;

        [DataType(DataType.Date)]
        [Display(Name = "Hạn trả")]
        public DateTime HanTra { get; set; }

        [Display(Name = "Số lần gia hạn")]
        public int SoLanGiaHan { get; set; }

        [Required]
        [StringLength(20)]
        [Display(Name = "Trạng thái")]
        public string TrangThai { get; set; } = TrangThaiPhieu.DangMuon;

        [StringLength(500)]
        [Display(Name = "Ghi chú")]
        public string? GhiChu { get; set; }

        public DocGia? DocGia { get; set; }
        public ApplicationUser? NguoiLap { get; set; }
        public ICollection<ChiTietPhieuMuon> ChiTiets { get; set; } = new List<ChiTietPhieuMuon>();

        public decimal TongTienPhat => ChiTiets.Sum(c => c.TienPhat);
        public int TongSoLuong => ChiTiets.Sum(c => c.SoLuong);
    }
}
