using System.ComponentModel.DataAnnotations;

namespace Thuexemay.Models
{
    /// <summary>
    /// Model danh mục xe (hãng xe, loại xe)
    /// </summary>
    public class DanhMucXe
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên danh mục")]
        [MaxLength(100)]
        public string TenDanhMuc { get; set; } = "";

        /// <summary>
        /// Icon/class CSS cho danh mục
        /// </summary>
        [MaxLength(100)]
        public string? Icon { get; set; }

        /// <summary>
        /// Mô tả danh mục
        /// </summary>
        [MaxLength(500)]
        public string? MoTa { get; set; }

        /// <summary>
        /// Danh mục còn hoạt động
        /// </summary>
        public bool IsActive { get; set; } = true;

        // Navigation property
        public virtual ICollection<XeMay> XeMays { get; set; } = new List<XeMay>();
    }
}
