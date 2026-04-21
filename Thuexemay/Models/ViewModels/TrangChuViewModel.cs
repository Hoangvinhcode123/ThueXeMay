namespace Thuexemay.Models.ViewModels
{
    public class TrangChuViewModel
    {
        public List<XeMay> DanhSachXe { get; set; } = new();
        public List<DanhMucXe> DanhMucXes { get; set; } = new();
        public string? SearchTerm { get; set; }
        public int? DanhMucId { get; set; }
        public decimal? GiaTu { get; set; }
        public decimal? GiaDen { get; set; }
        public TrangThaiXe? TrangThai { get; set; }
        public int TotalCount { get; set; }
        public int CurrentPage { get; set; } = 1;
        public int PageSize { get; set; } = 12;
        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    }
}
