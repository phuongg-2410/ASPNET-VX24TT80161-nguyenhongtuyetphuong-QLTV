using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace QuanLyThuVien.Models
{
    /// <summary>Tài khoản đăng nhập (mở rộng IdentityUser).</summary>
    public class ApplicationUser : IdentityUser
    {
        [StringLength(100)]
        [Display(Name = "Họ tên")]
        public string HoTen { get; set; } = string.Empty;

        public DocGia? DocGia { get; set; }
    }
}
