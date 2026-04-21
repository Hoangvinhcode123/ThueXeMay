using System.Collections.Generic;

namespace Thuexemay.Models
{
    public class AdminViewModel
    {
        public List<User> Users { get; set; } = new List<User>();
        public List<XeMay> XeMays { get; set; } = new List<XeMay>();
        public List<DonDatXe> DonDatXes { get; set; } = new List<DonDatXe>();
        public Thuexemay.Services.ThongKeViewModel ThongKe { get; set; } = new Thuexemay.Services.ThongKeViewModel();
    }
}