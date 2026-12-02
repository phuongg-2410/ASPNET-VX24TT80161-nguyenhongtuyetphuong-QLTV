namespace QuanLyThuVien.Models
{
    /// <summary>Các hằng số trạng thái dùng chung trong hệ thống.</summary>
    public static class VaiTro
    {
        public const string Admin = "Admin";
        public const string DocGia = "DocGia";
    }

    public static class TrangThaiDocGia
    {
        public const string HoatDong = "HoatDong";
        public const string BiKhoa = "BiKhoa";
    }

    public static class TrangThaiPhieu
    {
        public const string DangMuon = "DangMuon";
        public const string DaTra = "DaTra";
        public const string QuaHan = "QuaHan";

        public static string HienThi(string trangThai) => trangThai switch
        {
            DangMuon => "Đang mượn",
            DaTra => "Đã trả",
            QuaHan => "Quá hạn",
            _ => trangThai
        };

        public static string MauBadge(string trangThai) => trangThai switch
        {
            DangMuon => "bg-primary",
            DaTra => "bg-success",
            QuaHan => "bg-danger",
            _ => "bg-secondary"
        };
    }

    public static class TrangThaiYeuCau
    {
        public const string ChoDuyet = "ChoDuyet";
        public const string DaDuyet = "DaDuyet";
        public const string TuChoi = "TuChoi";
        public const string DaHuy = "DaHuy";
        public const string DaLapPhieu = "DaLapPhieu";

        public static readonly string[] TatCa = { ChoDuyet, DaDuyet, TuChoi, DaHuy, DaLapPhieu };

        public static string HienThi(string trangThai) => trangThai switch
        {
            ChoDuyet => "Chờ duyệt",
            DaDuyet => "Đã duyệt",
            TuChoi => "Từ chối",
            DaHuy => "Đã hủy",
            DaLapPhieu => "Đã lập phiếu",
            _ => trangThai
        };

        public static string MauBadge(string trangThai) => trangThai switch
        {
            ChoDuyet => "bg-warning text-dark",
            DaDuyet => "bg-info text-dark",
            TuChoi => "bg-danger",
            DaHuy => "bg-secondary",
            DaLapPhieu => "bg-success",
            _ => "bg-secondary"
        };
    }

    public static class TinhTrangSach
    {
        public const string BinhThuong = "Bình thường";
        public const string HuHong = "Hư hỏng";
        public const string Mat = "Mất";
        public static readonly string[] TatCa = { BinhThuong, HuHong, Mat };
    }
}
