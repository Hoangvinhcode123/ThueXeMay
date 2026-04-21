using System.ComponentModel.DataAnnotations;

namespace Thuexemay.Models
{
    /// <summary>
    /// Model người dùng hệ thống
    /// </summary>
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên")]
        [MaxLength(100)]
        public string Ten { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập email")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [MaxLength(256)]
        public string Email { get; set; } = "";

        /// <summary>
        /// Mật khẩu đã hash (BCrypt)
        /// </summary>
        [Required]
        public string MatKhauHash { get; set; } = "";

        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        [MaxLength(15)]
        [RegularExpression(@"^(0|\+84)[0-9]{9,10}$", ErrorMessage = "SĐT Việt Nam không hợp lệ")]
        public string? SDT { get; set; }

        /// <summary>
        /// URL ảnh đại diện
        /// </summary>
        [MaxLength(500)]
        public string? Avatar { get; set; }

        [MaxLength(20)]
        public string Role { get; set; } = "User";

        /// <summary>
        /// Tài khoản còn hoạt động không
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Ngày tạo tài khoản
        /// </summary>
        public DateTime NgayTao { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Ngày cập nhật gần nhất
        /// </summary>
        public DateTime? NgayCapNhat { get; set; }

        // Navigation properties
        public virtual ICollection<DonDatXe> DonDatXes { get; set; } = new List<DonDatXe>();
    }
}
