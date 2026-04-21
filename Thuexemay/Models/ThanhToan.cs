using System.ComponentModel.DataAnnotations;

namespace Thuexemay.Models
{
    /// <summary>
    /// Model thanh toán
    /// </summary>
    public class ThanhToan
    {
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// FK đến đơn đặt xe
        /// </summary>
        [Required]
        public int DonDatXeId { get; set; }

        /// <summary>
        /// Số tiền thanh toán
        /// </summary>
        [Required]
        [Range(0, 1000000000)]
        public decimal SoTien { get; set; }

        /// <summary>
        /// Phương thức thanh toán
        /// </summary>
        [MaxLength(30)]
        public string PhuongThuc { get; set; } = "TienMat";

        /// <summary>
        /// Trạng thái thanh toán
        /// </summary>
        [MaxLength(20)]
        public string TrangThai { get; set; } = "ChuaThanhToan";

        /// <summary>
        /// Mã giao dịch từ cổng thanh toán
        /// </summary>
        [MaxLength(100)]
        public string? MaGiaoDich { get; set; }

        /// <summary>
        /// Ngày thanh toán thực tế
        /// </summary>
        public DateTime? NgayThanhToan { get; set; }

        /// <summary>
        /// Ngày tạo bản ghi
        /// </summary>
        public DateTime NgayTao { get; set; } = DateTime.UtcNow;

        // Navigation property
        public virtual DonDatXe DonDatXe { get; set; } = null!;
    }
}
