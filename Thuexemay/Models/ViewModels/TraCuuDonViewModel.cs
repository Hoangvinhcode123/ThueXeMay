using System.ComponentModel.DataAnnotations;

namespace Thuexemay.Models.ViewModels
{
    public class TraCuuDonViewModel
    {
        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [Phone]
        public string SDT { get; set; } = "";

        public List<DonDatXe> DanhSachDon { get; set; } = new();
    }
}
