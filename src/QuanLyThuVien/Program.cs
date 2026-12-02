using System.Globalization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using QuanLyThuVien.Data;
using QuanLyThuVien.Models;
using QuanLyThuVien.Services;

var builder = WebApplication.CreateBuilder(args);

// ----- Cơ sở dữ liệu -----
var conn = builder.Configuration.GetConnectionString("DefaultConnection")
           ?? throw new InvalidOperationException("Chưa cấu hình chuỗi kết nối 'DefaultConnection'.");
builder.Services.AddDbContext<ApplicationDbContext>(o => o.UseSqlServer(conn));

// ----- Xác thực & phân quyền (ASP.NET Core Identity) -----
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(o =>
    {
        o.Password.RequiredLength = 6;
        o.Password.RequireNonAlphanumeric = false;
        o.Password.RequireUppercase = false;
        o.Password.RequireDigit = true;
        o.Password.RequireLowercase = true;
        o.User.RequireUniqueEmail = true;
        o.SignIn.RequireConfirmedAccount = false;
        o.Lockout.MaxFailedAccessAttempts = 5;
        o.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
        o.Lockout.AllowedForNewUsers = true;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders()
    .AddErrorDescriber<VietnameseIdentityErrorDescriber>();

builder.Services.ConfigureApplicationCookie(o =>
{
    o.LoginPath = "/TaiKhoan/DangNhap";
    o.LogoutPath = "/TaiKhoan/DangXuat";
    o.AccessDeniedPath = "/TaiKhoan/TuChoi";
    o.ExpireTimeSpan = TimeSpan.FromHours(8);
    o.SlidingExpiration = true;
});

// ----- Dịch vụ nghiệp vụ -----
builder.Services.Configure<LibrarySettings>(builder.Configuration.GetSection("LibrarySettings"));
builder.Services.AddScoped<IMuonTraService, MuonTraService>();
builder.Services.AddScoped<IFileService, FileService>();

builder.Services.AddControllersWithViews(o =>
{
    o.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
});

var app = builder.Build();

// ----- Khởi tạo CSDL, vai trò, tài khoản mặc định, dữ liệu mẫu -----
await DbSeeder.SeedAsync(app.Services);

// ----- Văn hóa vi-VN (định dạng ngày, số tiền) -----
var vi = new CultureInfo("vi-VN");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(vi),
    SupportedCultures = new List<CultureInfo> { vi },
    SupportedUICultures = new List<CultureInfo> { vi }
});

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
