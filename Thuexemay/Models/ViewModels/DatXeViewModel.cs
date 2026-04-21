using System.ComponentModel.DataAnnotations;

namespace Thuexemay.Models.ViewModels
{
    /// <summary>
    /// ViewModel cho form đặt xe
    /// </summary>
    public class DatXeViewModel
    {
        public int XeMayId { get; set; }

        public string TenXe { get; set; } = "";

        public decimal GiaTheoNgay { get; set; }

        public string HinhAnh { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập tên")]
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

        [Required(ErrorMessage = "Vui lòng chọn ngày thuê")]
        [DataType(DataType.Date)]
        public DateOnly NgayThue { get; set; } = DateOnly.FromDateTime(DateTime.Today);

        [Required(ErrorMessage = "Vui lòng chọn ngày trả")]
        [DataType(DataType.Date)]
        public DateOnly NgayTra { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddDays(1));

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ nhận xe")]
        [MaxLength(500)]
        public string DiaChiNhan { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ trả xe")]
        [MaxLength(500)]
        public string DiaChiTra { get; set; } = "";

        public PhuongThucTT PhuongThucThanhToan { get; set; } = PhuongThucTT.TienMat;

        public string? GhiChu { get; set; }

        /// <summary>
        /// Tính tổng số ngày thuê
        /// </summary>
        public int SoNgayThue => NgayTra.DayNumber - NgayThue.DayNumber;

        /// <summary>
        /// Tính tổng tiền dự kiến
        /// </summary>
        public decimal TongTienDuKien => SoNgayThue * GiaTheoNgay;
    }
}
