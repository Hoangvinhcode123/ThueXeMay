import os

base_dir = "/Users/tranduonghoangvinh/Desktop/Thuexemay/Thuexemay/Views"

replacements = {
    # 1. string to enum
    '== "ChoDuyet"': '== Thuexemay.Models.TrangThaiDon.ChoDuyet',
    '== "DaDuyet"': '== Thuexemay.Models.TrangThaiDon.DaDuyet',
    '== "DangThue"': '== Thuexemay.Models.TrangThaiDon.DangThue',
    '== "HoanThanh"': '== Thuexemay.Models.TrangThaiDon.HoanThanh',
    '== "Huy"': '== Thuexemay.Models.TrangThaiDon.DaHuy', # Wait, let's check enum. It might be DaHuy or Huy
    
    # 2. DonDatXe Navigation
    '.TenXe': '?.XeMay?.TenXe',
    'item.Gia': 'item.XeMay?.GiaTheoNgay',
    'x.Gia': 'x.GiaTheoNgay',
    'item.Payment': 'item.ThanhToan?.PhuongThuc',
    '.Gia': '.GiaTheoNgay',
}

# Let's write a safer replace logic for specific files based on errors
# We will do literal replacements

def fix_file(path, reps):
    if not os.path.exists(path): return
    with open(path, 'r') as f:
        content = f.read()
    for old, new in reps.items():
        content = content.replace(old, new)
    with open(path, 'w') as f:
        f.write(content)

# Admin.cshtml
fix_file(os.path.join(base_dir, "xe/Admin.cshtml"), {
    '== "ChoDuyet"': '== Thuexemay.Models.TrangThaiDon.ChoDuyet',
    '== "DaDuyet"': '== Thuexemay.Models.TrangThaiDon.DaDuyet',
    '== "DangThue"': '== Thuexemay.Models.TrangThaiDon.DangThue',
    '== "HoanThanh"': '== Thuexemay.Models.TrangThaiDon.HoanThanh',
    '== "Huy"': '== Thuexemay.Models.TrangThaiDon.DaHuy',
    
    'item.TenXe': 'item.XeMay?.TenXe',
    'item.Gia': 'item.XeMay?.GiaTheoNgay',
    'x.Gia': 'x.GiaTheoNgay',
})

# DonDatXe/Index.cshtml
fix_file(os.path.join(base_dir, "DonDatXe/Index.cshtml"), {
    '== "ChoDuyet"': '== Thuexemay.Models.TrangThaiDon.ChoDuyet',
    '== "DaDuyet"': '== Thuexemay.Models.TrangThaiDon.DaDuyet',
    '== "DangThue"': '== Thuexemay.Models.TrangThaiDon.DangThue',
    '== "HoanThanh"': '== Thuexemay.Models.TrangThaiDon.HoanThanh',
    '== "Huy"': '== Thuexemay.Models.TrangThaiDon.DaHuy',
    
    'item.TenXe': 'item.XeMay?.TenXe',
    'item.Payment': 'item.ThanhToan?.PhuongThuc.ToString()',
})

# xe/TrangChu.cshtml
fix_file(os.path.join(base_dir, "xe/TrangChu.cshtml"), {
    'x.Gia': 'x.GiaTheoNgay',
})

