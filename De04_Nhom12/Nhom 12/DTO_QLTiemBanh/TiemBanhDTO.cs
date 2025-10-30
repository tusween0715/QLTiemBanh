using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_QLTiemBanh
{
    public abstract class TiemBanhDTO
    {
        protected string tenBanh;
        protected DateTime ngaySanXuat;
        protected DateTime hanSuDung;
        protected double giaBan;
        public TiemBanhDTO()
        {

        }
        public string TenBanh
        {
            get { return tenBanh; }
            set
            {
                tenBanh = value;
            }
        }

        public DateTime NgaySanXuat
        {
            get { return ngaySanXuat; }
            set
            {
                if (value.Date <= DateTime.Today)
                    ngaySanXuat = value;
                else
                    throw new Exception("Ngay san xuat khong hop le");
            }
        }

        public DateTime HanSuDung
        {
            get { return hanSuDung; }
            set
            {
                if (value >= NgaySanXuat)
                    hanSuDung = value;
                else
                    throw new Exception("Han su dung khong hop le");
            }
        }

        public double GiaBan
        {
            get { return giaBan; }
            set
            {
                giaBan = value;
            }
        }
        public TiemBanhDTO(string tenbanh, DateTime ngaysx, DateTime hsd, double giaban)
        {
            TenBanh = tenbanh;
            NgaySanXuat = ngaysx;
            HanSuDung = hsd;
            GiaBan = giaban;
        }

        public abstract double tinhGiamGia();

        public virtual void xuat()
        {
            Console.WriteLine($"{TenBanh,-30}{NgaySanXuat.ToString("dd/MM/yyyy"),-20}{HanSuDung.ToString("dd/MM/yyyy"),-20}{GiaBan,-16}{tinhGiamGia()}");
        }
    }
    public interface ITroGia
    {
        double tinhTroGia();
    }
    public class BanhKem : TiemBanhDTO
    {
        private int kichThuoc;

        public BanhKem() : base()
        {

        }

        public BanhKem(string ten, DateTime nsx, DateTime hsd, double gia, int kt) : base(ten, nsx, hsd, gia)
        {
            KichThuoc = kt;
        }

        public int KichThuoc
        {
            get { return kichThuoc; }
            set
            {
                if (value >= 18 && value <= 32 && value % 2 == 0)
                    kichThuoc = value;
                else
                    //throw new Exception("Sai kich thuoc banh");
                    kichThuoc = 0;
            }
        }

        public override double tinhGiamGia()
        {
            if (KichThuoc >= 28)
                return GiaBan * 0.07;
            else
                return 0;
        }

        public override void xuat()
        {
            base.xuat();
            Console.WriteLine("Kich thuoc banh: {0}", KichThuoc);
        }
    }

    public class BanhHandmade : TiemBanhDTO,ITroGia
    {
        private string dongBanh;
        private int soLuong;

        public BanhHandmade() : base()
        {

        }

        public BanhHandmade(string ten, DateTime nsx, DateTime hsd, double gia, string dong, int sl) : base(ten, nsx, hsd, gia)
        {
            DongBanh = dong;
            SoLuong = sl;
        }

        public string DongBanh
        {
            get { return dongBanh; }
            set
            {
                dongBanh = value;
            }
        }

        public int SoLuong
        {
            get { return soLuong; }
            set
            {
                soLuong = value;
            }
        }

        public override double tinhGiamGia()
        {
            if (SoLuong >= 5)
                return GiaBan * 0.05;
            else
                return 0;
        }

        public double tinhTroGia()
        {
            return 2000;
        }

        public override void xuat()
        {
            base.xuat();
            Console.WriteLine("Dong banh: {0}, So luong: {1}, Tro gia: {2}", DongBanh, SoLuong, tinhTroGia());
        }
    }

    public class BanhNgot : TiemBanhDTO, ITroGia
    {
        private string cachBaoQuan;

        public BanhNgot() : base()
        {

        }

        public BanhNgot(string ten, DateTime nsx, DateTime hsd, double gia, string bq) : base(ten, nsx, hsd, gia)
        {
            CachBaoQuan = bq;
        }

        public string CachBaoQuan
        {
            get { return cachBaoQuan; }
            set
            {
                if (value == "Lanh" || value == "Khong lanh")
                    cachBaoQuan = value;
                else
                    throw new Exception("Khong co cach bao quan nay");
            }
        }

        public override double tinhGiamGia()
        {
            int hsd = (HanSuDung.Date - DateTime.Today).Days;
            if (hsd <= 2)
                return GiaBan * 0.3;
            else
                return 0;
        }

        public double tinhTroGia()
        {
            return 1000;
        }

        public override void xuat()
        {
            base.xuat();
            Console.WriteLine("Cach bao quan: {0}, Tro gia: {1}", CachBaoQuan, tinhTroGia());
        }
    }
}

