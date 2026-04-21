using Thuexemay.Models;

namespace Thuexemay.Services
{
    /// <summary>
    /// Interface cho service quản lý đơn đặt xe
    /// </summary>
    public interface IDonDatXeService
    {
        Task<List<DonDatXe>> GetAllAsync();
        Task<List<DonDatXe>> GetByTrangThaiAsync(TrangThaiDon trangThai);
        Task<List<DonDatXe>> GetByUserIdAsync(int userId);
        Task<List<DonDatXe>> GetBySDTAsync(string sdt);
        Task<List<DonDatXe>> GetBySearchAsync(string query);
        Task<DonDatXe?> GetByIdAsync(int id);

        /// <summary>
        /// Tạo đơn đặt xe mới
        /// </summary>
        Task<DonDatXe> CreateAsync(DonDatXe don, PhuongThucTT phuongThuc);

        /// <summary>
        /// Cập nhật trạng thái đơn
        /// </summary>
        Task CapNhatTrangThaiAsync(int id, TrangThaiDon trangThai);

        /// <summary>
        /// Hủy đơn đặt xe
        /// </summary>
        Task HuyDonAsync(int id);

        /// <summary>
        /// Tính tổng tiền dựa trên số ngày thuê
        /// </summary>
        Task<decimal> TinhTongTienAsync(int xeId, DateOnly ngayThue, DateOnly ngayTra);

        /// <summary>
        /// Lấy thống kê doanh thu
        /// </summary>
        Task<ThongKeViewModel> GetThongKeAsync();

        /// <summary>
        /// Xác nhận đã nhận tiền thanh toán
        /// </summary>
        Task XacNhanThanhToanAsync(int id);

        /// <summary>
        /// Xóa vĩnh viễn một đơn hàng
        /// </summary>
        Task XoaAsync(int id);

        /// <summary>
        /// Cập nhật thông tin đơn hàng
        /// </summary>
        Task UpdateAsync(DonDatXe don);
    }

    /// <summary>
    /// ViewModel thống kê
    /// </summary>
    public class ThongKeViewModel
    {
        public int TongDon { get; set; }
        public int DonChoDuyet { get; set; }
        public int DonDangThue { get; set; }
        public int DonDaTra { get; set; }
        public decimal TongDoanhThu { get; set; }
        public decimal DoanhThuThangNay { get; set; }
        public int SoXeSanSang { get; set; }
        public int SoXeDangThue { get; set; }
        public int TongUsers { get; set; }
    }
}
