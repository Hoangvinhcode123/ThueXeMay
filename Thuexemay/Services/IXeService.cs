using Thuexemay.Models;

namespace Thuexemay.Services
{
    /// <summary>
    /// Interface cho service quản lý xe
    /// </summary>
    public interface IXeService
    {
        Task<List<XeMay>> GetAllAsync();
        Task<List<XeMay>> GetAllAsync(string? search, int? danhMucId, decimal? giaTu, decimal? giaDen);
        Task<List<XeMay>> GetAvailableAsync();
        Task<XeMay?> GetByIdAsync(int id);
        Task<XeMay> CreateAsync(XeMay xe);
        Task UpdateAsync(XeMay xe);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);

        /// <summary>
        /// Kiểm tra xe có sẵn trong khoảng thời gian
        /// </summary>
        Task<bool> IsAvailableAsync(int xeId, DateOnly ngayThue, DateOnly ngayTra, int? excludeDonId = null);
    }
}
