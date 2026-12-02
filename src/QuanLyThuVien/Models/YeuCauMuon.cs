using System.ComponentModel.DataAnnotations;

namespace QuanLyThuVien.Models
{
    public class YeuCauMuon
    {
        [Key]
        public int MaYeuCau { get; set; }

        public int MaDocGia { get; set; }
        public int MaSach { get; set; }

        [Display(Name = "Ngày yêu cầu")]
        public DateTime NgayYeuCau { get; set; } = DateTime.Now;

        [DataType(DataType.Date)]
        [Display(Name = "Ngày hẹn lấy")]
        public DateTime NgayHenLay { get; set; }

        [Required]
        [StringLength(20)]
        [Display(Name = "Trạng thái")]
        public string TrangThai { get; set; } = TrangThaiYeuCau.ChoDuyet;

        [StringLength(255)]
        [Display(Name = "Lý do từ chối")]
        public string? LyDoTuChoi { get; set; }

        public DocGia? DocGia { get; set; }
        public Sach? Sach { get; set; }
    }
}
