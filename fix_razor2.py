import os

base_dir = "/Users/tranduonghoangvinh/Desktop/Thuexemay/Thuexemay/Views"

def fix_file(path, reps):
    if not os.path.exists(path): return
    with open(path, 'r') as f:
        content = f.read()
    for old, new in reps.items():
        content = content.replace(old, new)
    with open(path, 'w') as f:
        f.write(content)

fix_file(os.path.join(base_dir, "xe/Admin.cshtml"), {
    'TrangThaiDon.HoanThanh': 'TrangThaiDon.DaTra',
})

fix_file(os.path.join(base_dir, "DonDatXe/Index.cshtml"), {
    '== "ChoDuyet"': '== Thuexemay.Models.TrangThaiDon.ChoDuyet',
    '== "DaDuyet"': '== Thuexemay.Models.TrangThaiDon.DaDuyet',
    '== "DangThue"': '== Thuexemay.Models.TrangThaiDon.DangThue',
    '== "Đã trả"': '== Thuexemay.Models.TrangThaiDon.DaTra',
    '== "Đã hủy"': '== Thuexemay.Models.TrangThaiDon.DaHuy',
    
    'item.TenXe': 'item.XeMay?.TenXe',
    'item.Payment': 'item.ThanhToan?.PhuongThuc.ToString()',
})

fix_file(os.path.join(base_dir, "xe/TrangChu.cshtml"), {
    'xe.Gia': 'xe.GiaTheoNgay',
    'x.Gia': 'x.GiaTheoNgay',
})
