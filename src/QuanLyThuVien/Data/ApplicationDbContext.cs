using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using QuanLyThuVien.Models;

namespace QuanLyThuVien.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Sach> Sachs => Set<Sach>();
        public DbSet<TheLoai> TheLoais => Set<TheLoai>();
        public DbSet<TacGia> TacGias => Set<TacGia>();
        public DbSet<NhaXuatBan> NhaXuatBans => Set<NhaXuatBan>();
        public DbSet<SachTacGia> SachTacGias => Set<SachTacGia>();
        public DbSet<DocGia> DocGias => Set<DocGia>();
        public DbSet<PhieuMuon> PhieuMuons => Set<PhieuMuon>();
        public DbSet<ChiTietPhieuMuon> ChiTietPhieuMuons => Set<ChiTietPhieuMuon>();
        public DbSet<YeuCauMuon> YeuCauMuons => Set<YeuCauMuon>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // ----- TheLoai -----
            builder.Entity<TheLoai>(e =>
            {
                e.ToTable("TheLoai");
                e.HasIndex(x => x.TenTheLoai).IsUnique();
            });

            builder.Entity<TacGia>().ToTable("TacGia");
            builder.Entity<NhaXuatBan>().ToTable("NhaXuatBan");

            // ----- Sach -----
            builder.Entity<Sach>(e =>
            {
                e.ToTable("Sach", t =>
                {
                    t.HasCheckConstraint("CK_Sach_SoLuong", "[SoLuong] >= 0 AND [SoLuongCon] >= 0 AND [SoLuongCon] <= [SoLuong]");
                });
                e.Property(x => x.NgayTao).HasDefaultValueSql("GETDATE()");
                e.HasIndex(x => x.ISBN).IsUnique().HasFilter("[ISBN] IS NOT NULL");
                e.HasIndex(x => x.TenSach);
                e.HasOne(x => x.TheLoai).WithMany(t => t.Sachs)
                    .HasForeignKey(x => x.MaTheLoai)
                    .OnDelete(DeleteBehavior.Restrict);   // không xóa thể loại còn sách
                e.HasOne(x => x.NhaXuatBan).WithMany(n => n.Sachs)
                    .HasForeignKey(x => x.MaNXB)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ----- Sach_TacGia (n-n) -----
            builder.Entity<SachTacGia>(e =>
            {
                e.ToTable("Sach_TacGia");
                e.HasKey(x => new { x.MaSach, x.MaTacGia });
                e.HasOne(x => x.Sach).WithMany(s => s.SachTacGias)
                    .HasForeignKey(x => x.MaSach).OnDelete(DeleteBehavior.Cascade);
                e.HasOne(x => x.TacGia).WithMany(t => t.SachTacGias)
                    .HasForeignKey(x => x.MaTacGia).OnDelete(DeleteBehavior.Restrict);
            });

            // ----- DocGia (1-1 với AspNetUsers) -----
            builder.Entity<DocGia>(e =>
            {
                e.ToTable("DocGia");
                e.HasIndex(x => x.MaThe).IsUnique();
                e.HasIndex(x => x.UserId).IsUnique();
                e.HasOne(x => x.User).WithOne(u => u.DocGia)
                    .HasForeignKey<DocGia>(x => x.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ----- PhieuMuon -----
            builder.Entity<PhieuMuon>(e =>
            {
                e.ToTable("PhieuMuon");
                e.Property(x => x.HanTra).HasColumnType("date");
                e.HasOne(x => x.DocGia).WithMany(d => d.PhieuMuons)
                    .HasForeignKey(x => x.MaDocGia).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.NguoiLap).WithMany()
                    .HasForeignKey(x => x.NguoiLapId).OnDelete(DeleteBehavior.Restrict);
                e.HasIndex(x => x.TrangThai);
            });

            // ----- ChiTietPhieuMuon -----
            builder.Entity<ChiTietPhieuMuon>(e =>
            {
                e.ToTable("ChiTietPhieuMuon");
                e.HasKey(x => new { x.MaPhieuMuon, x.MaSach });
                e.HasOne(x => x.PhieuMuon).WithMany(p => p.ChiTiets)
                    .HasForeignKey(x => x.MaPhieuMuon).OnDelete(DeleteBehavior.Cascade);
                e.HasOne(x => x.Sach).WithMany(s => s.ChiTietPhieuMuons)
                    .HasForeignKey(x => x.MaSach).OnDelete(DeleteBehavior.Restrict);
            });

            // ----- YeuCauMuon -----
            builder.Entity<YeuCauMuon>(e =>
            {
                e.ToTable("YeuCauMuon");
                e.Property(x => x.NgayHenLay).HasColumnType("date");
                e.HasOne(x => x.DocGia).WithMany(d => d.YeuCauMuons)
                    .HasForeignKey(x => x.MaDocGia).OnDelete(DeleteBehavior.Cascade);
                e.HasOne(x => x.Sach).WithMany(s => s.YeuCauMuons)
                    .HasForeignKey(x => x.MaSach).OnDelete(DeleteBehavior.Restrict);
                e.HasIndex(x => x.TrangThai);
            });

            builder.Entity<DocGia>().Property(x => x.NgaySinh).HasColumnType("date");
            builder.Entity<DocGia>().Property(x => x.NgayCapThe).HasColumnType("date");
            builder.Entity<DocGia>().Property(x => x.NgayHetHan).HasColumnType("date");
        }
    }
}
