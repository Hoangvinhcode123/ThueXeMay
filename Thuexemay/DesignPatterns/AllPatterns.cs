using System;
using System.Collections.Generic;
using Thuexemay.Models;

namespace Thuexemay.DesignPatterns
{
    // 1. SINGLETON:
    public sealed class Database {
        private static readonly Lazy<Database> _in = new(() => new());
        private Database() {}
        public static Database Instance => _in.Value;
        public string Connect() => "✔ DB OK";
    }

    // 2. FACTORY: 
  // Trong file DesignPatterns.cs
public static class XeFactory
    {
        public static XeMay Create(string l)=>l.ToLower() switch
        {
            "Wave"=>new (){TenXe="Honda wave",GiaTheoNgay=120000,HinhAnh="/img/6-1.jpg"},
            "vision"=>new (){TenXe="Honda Vision",GiaTheoNgay=200000,HinhAnh="/img/6-2.jpg"},
            _=>new (){TenXe="xe pho thong",GiaTheoNgay=120000,HinhAnh="/img/6-1.jpg"}
        };
    }
    // 3. STRATEGY: 
public interface IPayment{string Pay();}
public class TienMat:IPayment{public string Pay()=>"Thanh Toan qua tien mat";}
public class Momo:IPayment{public string Pay()=>"Thanh Toan qua Momo";}
public class NganHang:IPayment{public string Pay()=>"chuyen khoan qua ngan hang";}

public class ThanhToan
    {
        private IPayment? _p;
        public  void Set(IPayment p)=>_p=p;
        public string chay()=>_p?.Pay()??"chua chon phuong thuc";
    }


    // 4. PROTOTYPE: 
    public class XePrototype {
        public string Ten = "";
        public XePrototype Clone() => (XePrototype)MemberwiseClone();
    }

    // 5. PROXY:
    public interface IService { string Access(); }
    public class Real : IService { public string Access() => "Hệ thống thật"; }
    public class Proxy : IService {
        private Real? _r;
        public string Access() => $"✔ Đã check quyền -> {(_r ??= new()).Access()}";
    }

    // 6. DECORATOR: 
    public interface IXeDV { int Cost(); }
    public class XeCoBan : IXeDV { public int Cost() => 100; }
    public class BaoHiem(IXeDV xe) : IXeDV {
        public int Cost() => xe.Cost() + 50;
    }

    // 7. ADAPTER: 
    public class Adapter {
        public string Convert(string xml) => "✔ XML -> JSON";
    }

    // 8. FACADE: 
    public class Facade {
        public string DatXe() => "✔ Check kho -> Tao don -> Thanh cong";
    }

    // 9. COMPOSITE: 
    public interface IItem { void Show(); }
    public class XeLa : IItem { public void Show() => Console.Write("Xe"); }
    public class DanhMuc : IItem {
        private readonly List<IItem> _l = new();
        public void Add(IItem i) => _l.Add(i);
        public void Show() => _l.ForEach(x => x.Show());
    }

    // 10. BRIDGE: 
    public interface IHang { string Name(); }
    public class Honda : IHang { public string Name() => "Honda"; }
    public class XeBridge(IHang h) {
        public string Show() => $"Hãng: {h.Name()}";
    }
}