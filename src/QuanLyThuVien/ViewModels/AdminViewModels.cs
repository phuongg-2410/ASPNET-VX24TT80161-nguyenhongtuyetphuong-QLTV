using System.ComponentModel.DataAnnotations;
using QuanLyThuVien.Models;

namespace QuanLyThuVien.ViewModels
{
    public class HomeViewModel
    {
        public List<Sach> SachMoi { get; set; } = new();
        public List<Sach> SachMuonNhieu { get; set; } = new();
        public List<TheLoai> TheLoais { get; set; } = new();
    }

    public class DashboardViewModel
    {
        public int SoDauSach { get; set; }
        public int TongSoBan { get; set; }
        public int SoDocGia { get; set; }
        public int SoPhieuDangMuon { get; set; }
        public int SoPhieuQuaHan { get; set; }
        public int SoYeuCauChoDuyet { get; set; }
        public List<string> NhanThang { get; set; } = new();
        public List<int> LuotMuonThang { get; set; } = new();
        public List<string> NhanTheLoai { get; set; } = new();
        public List<int> LuotMuonTheLoai { get; set; } = new();
        public List<PhieuMuon> PhieuGanDay { get; set; } = new();
    }

    public class LapPhieuMuonViewModel
    {
        [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn độc giả")]
        [Display(Name = "Độc giả")]
        public int MaDocGia { get; set; }

        [StringLength(500)]
        [Display(Name = "Ghi chú")]
        public string? GhiChu { get; set; }

        public List<int> MaSach { get; set; } = new();
        public List<int> SoLuong { get; set; } = new();
    }

    public class DongThongKeSach
    {
        public int MaSach { get; set; }
        public string TenSach { get; set; } = string.Empty;
        public string TheLoai { get; set; } = string.Empty;
        public int LuotMuon { get; set; }
    }

    public class DongQuaHan
    {
        public int MaPhieuMuon { get; set; }
        public string HoTen { get; set; } = string.Empty;
        public string MaThe { get; set; } = string.Empty;
        public string? SoDienThoai { get; set; }
        public string TenSach { get; set; } = string.Empty;
        public int SoLuong { get; set; }
        public DateTime HanTra { get; set; }
        public int SoNgayTre { get; set; }
        public decimal TienPhatDuKien { get; set; }
    }

    public class ThongKeViewModel
    {
        [DataType(DataType.Date)]
        public DateTime TuNgay { get; set; }
        [DataType(DataType.Date)]
        public DateTime DenNgay { get; set; }
        public int SoPhieu { get; set; }
        public int SoLuotMuon { get; set; }
        public decimal TongTienPhat { get; set; }
        public List<DongThongKeSach> TopSach { get; set; } = new();
        public List<KeyValuePair<string, int>> TheoTheLoai { get; set; } = new();
        public List<DongQuaHan> QuaHan { get; set; } = new();
    }
}
