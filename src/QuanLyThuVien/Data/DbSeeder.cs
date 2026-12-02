using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QuanLyThuVien.Models;

namespace QuanLyThuVien.Data
{
    /// <summary>Khởi tạo cơ sở dữ liệu, vai trò, tài khoản mặc định và dữ liệu mẫu.</summary>
    public static class DbSeeder
    {
        public const string AdminEmail = "admin@thuvien.edu.vn";
        public const string AdminPassword = "Admin@123";
        public const string DocGiaEmail = "docgia01@thuvien.edu.vn";
        public const string DocGiaPassword = "DocGia@123";

        public static async Task SeedAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var sp = scope.ServiceProvider;
            var db = sp.GetRequiredService<ApplicationDbContext>();
            var roleMgr = sp.GetRequiredService<RoleManager<IdentityRole>>();
            var userMgr = sp.GetRequiredService<UserManager<ApplicationUser>>();

            // Có Migration thì áp dụng Migration, chưa có thì tạo CSDL trực tiếp từ Model
            if (db.Database.GetMigrations().Any())
                await db.Database.MigrateAsync();
            else
                await db.Database.EnsureCreatedAsync();

            // ----- Vai trò -----
            foreach (var role in new[] { VaiTro.Admin, VaiTro.DocGia })
            {
                if (!await roleMgr.RoleExistsAsync(role))
                    await roleMgr.CreateAsync(new IdentityRole(role));
            }

            // ----- Tài khoản quản trị -----
            if (await userMgr.FindByEmailAsync(AdminEmail) == null)
            {
                var admin = new ApplicationUser
                {
                    UserName = AdminEmail,
                    Email = AdminEmail,
                    HoTen = "Quản trị viên",
                    EmailConfirmed = true
                };
                var rs = await userMgr.CreateAsync(admin, AdminPassword);
                if (rs.Succeeded)
                    await userMgr.AddToRoleAsync(admin, VaiTro.Admin);
            }

            // ----- Tài khoản độc giả mẫu -----
            var docGiaUser = await userMgr.FindByEmailAsync(DocGiaEmail);
            if (docGiaUser == null)
            {
                docGiaUser = new ApplicationUser
                {
                    UserName = DocGiaEmail,
                    Email = DocGiaEmail,
                    HoTen = "Trần Thị Minh Anh",
                    PhoneNumber = "0901234567",
                    EmailConfirmed = true
                };
                var rs = await userMgr.CreateAsync(docGiaUser, DocGiaPassword);
                if (rs.Succeeded)
                {
                    await userMgr.AddToRoleAsync(docGiaUser, VaiTro.DocGia);
                    db.DocGias.Add(new DocGia
                    {
                        UserId = docGiaUser.Id,
                        HoTen = docGiaUser.HoTen,
                        GioiTinh = "Nữ",
                        NgaySinh = new DateTime(2004, 5, 12),
                        DiaChi = "Phường 1, Vĩnh Long",
                        SoDienThoai = docGiaUser.PhoneNumber,
                        MaThe = "DG" + DateTime.Today.Year + "000001",
                        NgayCapThe = DateTime.Today,
                        NgayHetHan = DateTime.Today.AddMonths(12),
                        TrangThai = TrangThaiDocGia.HoatDong
                    });
                    await db.SaveChangesAsync();
                }
            }

            // ----- Danh mục & sách mẫu -----
            if (await db.TheLoais.AnyAsync()) return;

            var theLoais = new[]
            {
                new TheLoai { TenTheLoai = "Văn học Việt Nam", MoTa = "Tiểu thuyết, truyện ngắn của tác giả Việt Nam" },
                new TheLoai { TenTheLoai = "Văn học nước ngoài", MoTa = "Tác phẩm văn học dịch" },
                new TheLoai { TenTheLoai = "Công nghệ thông tin", MoTa = "Lập trình, cơ sở dữ liệu, mạng máy tính" },
                new TheLoai { TenTheLoai = "Kỹ năng sống", MoTa = "Sách phát triển bản thân" },
                new TheLoai { TenTheLoai = "Khoa học", MoTa = "Khoa học tự nhiên, khoa học phổ thông" },
                new TheLoai { TenTheLoai = "Lịch sử", MoTa = "Lịch sử Việt Nam và thế giới" },
            };
            db.TheLoais.AddRange(theLoais);

            var nxbs = new[]
            {
                new NhaXuatBan { TenNXB = "NXB Trẻ", DiaChi = "TP. Hồ Chí Minh" },
                new NhaXuatBan { TenNXB = "NXB Kim Đồng", DiaChi = "Hà Nội" },
                new NhaXuatBan { TenNXB = "NXB Văn học", DiaChi = "Hà Nội" },
                new NhaXuatBan { TenNXB = "NXB Tổng hợp TP.HCM", DiaChi = "TP. Hồ Chí Minh" },
                new NhaXuatBan { TenNXB = "Apress", DiaChi = "New York, USA" },
                new NhaXuatBan { TenNXB = "Manning Publications", DiaChi = "Shelter Island, USA" },
            };
            db.NhaXuatBans.AddRange(nxbs);

            var tg = new Dictionary<string, TacGia>
            {
                ["Nguyễn Nhật Ánh"] = new TacGia { TenTacGia = "Nguyễn Nhật Ánh", NamSinh = 1955, QuocTich = "Việt Nam" },
                ["Tô Hoài"] = new TacGia { TenTacGia = "Tô Hoài", NamSinh = 1920, QuocTich = "Việt Nam" },
                ["Ngô Tất Tố"] = new TacGia { TenTacGia = "Ngô Tất Tố", NamSinh = 1894, QuocTich = "Việt Nam" },
                ["Vũ Trọng Phụng"] = new TacGia { TenTacGia = "Vũ Trọng Phụng", NamSinh = 1912, QuocTich = "Việt Nam" },
                ["Paulo Coelho"] = new TacGia { TenTacGia = "Paulo Coelho", NamSinh = 1947, QuocTich = "Brazil" },
                ["Dale Carnegie"] = new TacGia { TenTacGia = "Dale Carnegie", NamSinh = 1888, QuocTich = "Hoa Kỳ" },
                ["Stephen Hawking"] = new TacGia { TenTacGia = "Stephen Hawking", NamSinh = 1942, QuocTich = "Anh" },
                ["Yuval Noah Harari"] = new TacGia { TenTacGia = "Yuval Noah Harari", NamSinh = 1976, QuocTich = "Israel" },
                ["Adam Freeman"] = new TacGia { TenTacGia = "Adam Freeman", QuocTich = "Anh" },
                ["Jon P. Smith"] = new TacGia { TenTacGia = "Jon P. Smith", QuocTich = "Anh" },
            };
            db.TacGias.AddRange(tg.Values);
            await db.SaveChangesAsync();

            Sach S(string ten, TheLoai tl, NhaXuatBan nxb, int? nam, int soLuong, string tacGia, string moTa) => new()
            {
                TenSach = ten,
                MaTheLoai = tl.MaTheLoai,
                MaNXB = nxb.MaNXB,
                NamXuatBan = nam,
                SoLuong = soLuong,
                SoLuongCon = soLuong,
                MoTa = moTa,
                SachTacGias = new List<SachTacGia> { new() { MaTacGia = tg[tacGia].MaTacGia, VaiTro = "Tác giả" } }
            };

            var sachs = new List<Sach>
            {
                S("Tôi thấy hoa vàng trên cỏ xanh", theLoais[0], nxbs[0], 2010, 5, "Nguyễn Nhật Ánh", "Câu chuyện về tuổi thơ ở một làng quê nghèo miền Trung."),
                S("Mắt biếc", theLoais[0], nxbs[0], 1990, 4, "Nguyễn Nhật Ánh", "Mối tình đơn phương của Ngạn dành cho Hà Lan."),
                S("Dế Mèn phiêu lưu ký", theLoais[0], nxbs[1], 1941, 6, "Tô Hoài", "Cuộc phiêu lưu của chú Dế Mèn qua thế giới loài vật."),
                S("Tắt đèn", theLoais[0], nxbs[2], 1939, 3, "Ngô Tất Tố", "Cuộc sống cơ cực của người nông dân trước Cách mạng tháng Tám."),
                S("Số đỏ", theLoais[0], nxbs[2], 1936, 3, "Vũ Trọng Phụng", "Tiểu thuyết trào phúng về xã hội thành thị thời Pháp thuộc."),
                S("Nhà giả kim", theLoais[1], nxbs[2], 1988, 5, "Paulo Coelho", "Hành trình theo đuổi ước mơ của chàng chăn cừu Santiago."),
                S("Đắc nhân tâm", theLoais[3], nxbs[3], 1936, 6, "Dale Carnegie", "Nghệ thuật giao tiếp và ứng xử."),
                S("Lược sử thời gian", theLoais[4], nxbs[0], 1988, 3, "Stephen Hawking", "Giới thiệu vũ trụ học cho độc giả phổ thông."),
                S("Sapiens: Lược sử loài người", theLoais[5], nxbs[3], 2011, 4, "Yuval Noah Harari", "Lịch sử phát triển của loài người từ thời tiền sử."),
                S("Pro ASP.NET Core 6", theLoais[2], nxbs[4], 2022, 3, "Adam Freeman", "Phát triển ứng dụng web với ASP.NET Core MVC, Razor Pages và Blazor."),
                S("Entity Framework Core in Action", theLoais[2], nxbs[5], 2021, 2, "Jon P. Smith", "Làm chủ Entity Framework Core qua các ví dụ thực tế."),
            };
            db.Sachs.AddRange(sachs);
            await db.SaveChangesAsync();

            // ----- Một vài phiếu mượn mẫu để trang tổng quan có dữ liệu -----
            var dgMau = await db.DocGias.FirstOrDefaultAsync(d => d.UserId == docGiaUser.Id);
            var adminUser = await userMgr.FindByEmailAsync(AdminEmail);
            if (dgMau != null && adminUser != null)
            {
                var ngayMuonCu = DateTime.Today.AddDays(-40);
                var phieuDaTra = new PhieuMuon
                {
                    MaDocGia = dgMau.MaDocGia,
                    NguoiLapId = adminUser.Id,
                    NgayMuon = ngayMuonCu,
                    HanTra = ngayMuonCu.AddDays(14),
                    TrangThai = TrangThaiPhieu.DaTra,
                    GhiChu = "Dữ liệu mẫu",
                    ChiTiets = new List<ChiTietPhieuMuon>
                    {
                        new() { MaSach = sachs[5].MaSach, SoLuong = 1, NgayTra = ngayMuonCu.AddDays(10), TinhTrangTra = TinhTrangSach.BinhThuong },
                        new() { MaSach = sachs[6].MaSach, SoLuong = 1, NgayTra = ngayMuonCu.AddDays(16), TinhTrangTra = TinhTrangSach.BinhThuong, TienPhat = 10000 },
                    }
                };
                var ngayMuonMoi = DateTime.Today.AddDays(-5);
                var phieuDangMuon = new PhieuMuon
                {
                    MaDocGia = dgMau.MaDocGia,
                    NguoiLapId = adminUser.Id,
                    NgayMuon = ngayMuonMoi,
                    HanTra = ngayMuonMoi.AddDays(14),
                    TrangThai = TrangThaiPhieu.DangMuon,
                    GhiChu = "Dữ liệu mẫu",
                    ChiTiets = new List<ChiTietPhieuMuon>
                    {
                        new() { MaSach = sachs[0].MaSach, SoLuong = 1 }
                    }
                };
                sachs[0].SoLuongCon -= 1;
                db.PhieuMuons.AddRange(phieuDaTra, phieuDangMuon);
                await db.SaveChangesAsync();
            }
        }
    }
}
