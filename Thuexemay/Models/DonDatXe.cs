using System.ComponentModel.DataAnnotations;

namespace Thuexemay.Models
{
    /// <summary>
    /// Model đơn đặt xe
    /// </summary>
    public class DonDatXe
    {
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// FK đến xe máy được thuê
        /// </summary>
        [Required(ErrorMessage = "Vui lòng chọn xe")]
        public int XeMayId { get; set; }

        /// <summary>
        /// FK đến người dùng (null nếu đặt không cần đăng nhập)
        /// </summary>
        public int? UserId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên khách")]
        [MaxLength(100)]
        public string TenKhach { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        [MaxLength(15)]
        [RegularExpression(@"^(0|\+84)[0-9]{9,10}$", ErrorMessage = "SĐT Việt Nam không hợp lệ")]
        public string SDT { get; set; } = "";

        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [MaxLength(256)]
        public string? Email { get; set; }

        /// <summary>
        /// Ngày bắt đầu thuê
        /// </summary>
        [Required(ErrorMessage = "Vui lòng chọn ngày thuê")]
        [DataType(DataType.Date)]
        public DateOnly NgayThue { get; set; }

        /// <summary>
        /// Ngày trả xe
        /// </summary>
        [Required(ErrorMessage = "Vui lòng chọn ngày trả")]
        [DataType(DataType.Date)]
        public DateOnly NgayTra { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ nhận xe")]
        [MaxLength(500)]
        public string DiaChiNhan { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ trả xe")]
        [MaxLength(500)]
        public string DiaChiTra { get; set; } = "";

        /// <summary>
        /// Tổng tiền thuê (tính tự động)
        /// </summary>
        [Range(0, 1000000000)]
        public decimal TongTien { get; set; }

        /// <summary>
        /// Trạng thái đơn đặt
        /// </summary>
        public TrangThaiDon TrangThai { get; set; } = TrangThaiDon.ChoDuyet;

        /// <summary>
        /// Ghi chú thêm
        /// </summary>
        public string? GhiChu { get; set; }

        /// <summary>
        /// Ngày đặt xe (tự động)
        /// </summary>
        public DateTime NgayDat { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Ngày cập nhật trạng thái gần nhất
        /// </summary>
        public DateTime? NgayCapNhat { get; set; }

        // Navigation properties
        public virtual XeMay XeMay { get; set; } = null!;
        public virtual User? User { get; set; }
        public virtual ThanhToan? ThanhToan { get; set; }
    }
}
