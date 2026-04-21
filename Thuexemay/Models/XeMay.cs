using System.ComponentModel.DataAnnotations;

namespace Thuexemay.Models
{
    /// <summary>
    /// Model xe máy
    /// </summary>
    public class XeMay
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên xe")]
        [MaxLength(100)]
        public string TenXe { get; set; } = "";

        /// <summary>
        /// Giá thuê theo ngày (VNĐ)
        /// </summary>
        [Required]
        [Range(0, 10000000, ErrorMessage = "Giá phải từ 0 đến 10,000,000 VNĐ")]
        [DisplayFormat(DataFormatString = "{0:N0}", ApplyFormatInEditMode = false)]
        public decimal GiaTheoNgay { get; set; }

        /// <summary>
        /// Giá thuê theo giờ (optional)
        /// </summary>
        [Range(0, 1000000)]
        public decimal? GiaTheoGio { get; set; }

        /// <summary>
        /// Đường dẫn ảnh xe
        /// </summary>
        [MaxLength(500)]
        public string HinhAnh { get; set; } = "/img/default-xe.jpg";

        /// <summary>
        /// Mô tả chi tiết xe
        /// </summary>
        public string? MoTa { get; set; }

        /// <summary>
        /// Biển số xe
        /// </summary>
        [MaxLength(20)]
        public string? BienSo { get; set; }

        /// <summary>
        /// Năm sản xuất
        /// </summary>
        [Range(1900, 2100)]
        public int? NamSanXuat { get; set; }

        /// <summary>
        /// Trạng thái xe
        /// </summary>
        public TrangThaiXe TrangThai { get; set; } = TrangThaiXe.SanSang;

        /// <summary>
        /// FK đến danh mục xe
        /// </summary>
        public int? DanhMucXeId { get; set; }

        /// <summary>
        /// Ngày thêm xe vào hệ thống
        /// </summary>
        public DateTime NgayTao { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual DanhMucXe? DanhMucXe { get; set; }
        public virtual ICollection<DonDatXe> DonDatXes { get; set; } = new List<DonDatXe>();
    }
}
