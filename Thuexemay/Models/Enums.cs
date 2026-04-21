namespace Thuexemay.Models
{
    /// <summary>
    /// Trạng thái của xe máy
    /// </summary>
    public enum TrangThaiXe
    {
        SanSang,        // Xe sẵn sàng cho thuê
        DangChoThue,    // Xe đang được thuê
        BaoDuong,       // Xe đang bảo dưỡng
        Khoa            // Xe bị khóa/không cho thuê
    }

    /// <summary>
    /// Trạng thái đơn đặt xe
    /// </summary>
    public enum TrangThaiDon
    {
        ChoDuyet,       // Đơn chờ admin duyệt
        DaDuyet,        // Đơn đã được duyệt
        DangThue,       // Khách đang thuê xe
        DaTra,          // Khách đã trả xe
        DaHuy           // Đơn đã bị hủy
    }

    /// <summary>
    /// Phương thức thanh toán
    /// </summary>
    public enum PhuongThucTT
    {
        TienMat,        // Thanh toán tiền mặt
        Momo,           // Ví Momo
        NganHang,       // Chuyển khoản ngân hàng
        VNPay           // Cổng VNPay
    }

    /// <summary>
    /// Trạng thái thanh toán
    /// </summary>
    public enum TrangThaiTT
    {
        ChuaThanhToan,  // Chưa thanh toán
        DaThanhToan,    // Đã thanh toán
        HoanTien        // Đã hoàn tiền
    }

    /// <summary>
    /// Vai trò người dùng
    /// </summary>
    public enum UserRole
    {
        User,           // Người dùng thường
        Admin           // Quản trị viên
    }
}
