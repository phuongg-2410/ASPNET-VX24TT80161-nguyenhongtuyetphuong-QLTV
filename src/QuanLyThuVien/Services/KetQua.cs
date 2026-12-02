namespace QuanLyThuVien.Services
{
    /// <summary>Kết quả trả về của một thao tác nghiệp vụ.</summary>
    public class KetQua
    {
        public bool Ok { get; private set; }
        public string ThongBao { get; private set; } = string.Empty;
        public int? Ma { get; private set; }

        public static KetQua ThanhCong(int? ma = null, string thongBao = "Thao tác thành công.")
            => new() { Ok = true, Ma = ma, ThongBao = thongBao };

        public static KetQua Loi(string thongBao)
            => new() { Ok = false, ThongBao = thongBao };
    }

    public class SachMuonDto
    {
        public int MaSach { get; set; }
        public int SoLuong { get; set; } = 1;
    }
}
