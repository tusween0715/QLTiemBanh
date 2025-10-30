using DAL_QLTiemBanh;
using DTO_QLTiemBanh;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL_QLTiemBanh
{
    public class TiemBanhBLL
    {
        TiemBanhDAL tbDAL = new TiemBanhDAL();
        List<TiemBanhDTO> tbDTO = new List<TiemBanhDTO>();

        public List<TiemBanhDTO> DocFile()
        {
            tbDTO = tbDAL.readfile("../../../Data/sanpham.xml");
            //if (tbDTO == null) tbDTO = new List<TiemBanhDTO>();
            return tbDTO;
        }

        public void ShowTiemBanh()
        {
            if (tbDTO == null || tbDTO.Count == 0)
            {
                Console.WriteLine("Chua co du lieu vui long doc file truoc");
                return;
            }

            Console.WriteLine("------------ Danh sach san pham hien tai ------------");
            Console.WriteLine($"{"Ten Banh",-30}{"Ngay SX",-20}{"HSD",-20}{"Gia Ban",-16}{"Giam gia"}");
            foreach (var sp in tbDTO)
            {
                sp.xuat();
                Console.WriteLine();
            }
            Console.WriteLine("-----------------------------------------------------");
        }


        public void themSP()
        {
            Console.WriteLine("-----THEM SAN PHAM MOI-----");
            Console.Write("Nhap loai banh (1. Banh kem, 2. Banh handmade, 3. Banh ngot): ");
            string loai = Console.ReadLine();

            Console.Write("Nhap ten banh: ");
            string tenbanh = Console.ReadLine();

            Console.Write("Nhap gia ban: ");
            double giaban = double.Parse(Console.ReadLine());

            Console.Write("Nhap ngay san xuat (dd/MM/yyyy): ");
            DateTime ngaysx = DateTime.ParseExact(Console.ReadLine(), "dd/MM/yyyy", null);

            Console.Write("Nhap han su dung (dd/MM/yyyy): ");
            DateTime hsd = DateTime.ParseExact(Console.ReadLine(), "dd/MM/yyyy", null);

             TiemBanhDTO sp = null;

            if (loai == "1")
            {
                Console.Write("Nhap kich thuoc (cm): ");
                int kichthuoc = int.Parse(Console.ReadLine());
                sp = new BanhKem(tenbanh, ngaysx, hsd, giaban, kichthuoc);
            }
            else if (loai == "2")
            {
                Console.Write("Nhap dong banh: ");
                string dongbanh = Console.ReadLine();
                Console.WriteLine("Nhap so luong mua: ");
                int sl = int.Parse(Console.ReadLine());
                sp = new BanhHandmade(tenbanh, ngaysx, hsd, giaban, dongbanh, sl);
            }
            else if (loai == "3")
            {
                Console.Write("Nhap cach bao quan: ");
                string cachbaoquan = Console.ReadLine();
                sp = new BanhNgot(tenbanh, ngaysx, hsd, giaban, cachbaoquan);
            }
            if (sp != null)
            {
                tbDTO.Add(sp);
            }
                ShowTiemBanh();
        }
        public void TimSP_TheoTenBanh()
        {
            Console.WriteLine("Nhap ten banh can tim: ");
            string tenbanh = Console.ReadLine();
            TiemBanhDTO sp = tbDTO.FirstOrDefault(p => p.TenBanh.Equals(tenbanh, StringComparison.OrdinalIgnoreCase));
            if (sp == null)
            {
                Console.WriteLine($"Khong tim thay {tenbanh}");
                return;
            }
            Console.WriteLine("Thong tin san pham tim duoc la: ");
            Console.WriteLine($"{"Ten Banh",-30}{"Ngay San Xuat",-20}{"Han Su Dung",-20}{"Gia Ban",-16}{"Giam Gia"}");
            sp.xuat();
            Console.WriteLine();
        }
        public void CapNhatBanhHandMade()
        {
            bool found = false;
            foreach (var sp in tbDTO)
            {
                if (sp is BanhHandmade)
                    sp.GiaBan *= 1.03;
                found = true;
            }
            if (found)
            {
                Console.WriteLine("Da cap nhat gia ban");
                Console.WriteLine("Danh sach sau khi cap nhat: ");
                Console.WriteLine($"{"Ten Banh",-30}{"Ngay San Xuat",-20}{"Han Su Dung",-20}{"Gia Ban",-16}{"Giam Gia"}");
                foreach (var sp in tbDTO)
                {
                    sp.xuat();
                    Console.WriteLine();
                }
            }
            else
                Console.WriteLine("Khong co banh handmade nao trong danh sach");
        }
        public void XuatDanhSachBanhGiaTren150()
        {
            var danhSach = tbDTO.Where(sp => sp.GiaBan > 150000).ToList();
            if (danhSach.Count == 0)
            {
                Console.WriteLine("Khong co loai banh nao co gia ban tren 150000");
                return;
            }
            Console.WriteLine("Danh sach cac loai banh co gia ban tren 150000: \n");
            Console.WriteLine($"{"Ten Banh",-30}{"Ngay San Xuat",-20}{"Han Su Dung",-20}{"Gia Ban",-16}{"Giam Gia"}");
            foreach (var p in danhSach)
            {
                p.xuat();
                Console.WriteLine();
            }
        }
        public void XuatDanhSachBanhKem()
        {
            var danhSach = tbDTO.Where(sp => sp.GetType() == typeof(BanhKem)).ToList();
            if (danhSach.Count == 0)
            {
                Console.WriteLine("Khong co san pham nao thuoc loai banh kem");
            }
            Console.WriteLine("Danh sach cac san pham thuoc loai banh kem: \n");
            Console.WriteLine($"{"Ten Banh",-30}{"Ngay San Xuat",-20}{"Han Su Dung",-20}{"Gia Ban",-16}{"Giam Gia"}");
            foreach (var p in danhSach)
            {
                p.xuat();
                Console.WriteLine();
            }
        }
        public void InSanPhamSanXuatHon3Thang()
        {
            Console.WriteLine("------ Danh sach san pham co ngay san xuat tren 3 thang ------");

            List<TiemBanhDTO> spHon3Thang = tbDTO.Where(sp => (sp.HanSuDung - sp.NgaySanXuat).TotalDays > 90).ToList();

            if (spHon3Thang.Count == 0)
            {
                Console.WriteLine("Khong co san pham nao co ngay san xuat tren 3 thang.");
            }
            else
            {
                Console.WriteLine($"{"Ten Banh",-30}{"Ngay San Xuat",-20}{"Han Su Dung",-20}{"Gia Ban",-16}{"Giam Gia"}");
                foreach (var sp in spHon3Thang)
                {
                    sp.xuat();
                }
            }
        }
        public void TimGiaCaoNhat()
        {
            var max = tbDTO.Max(x => x.GiaBan);
            Console.WriteLine($"{"Ten Banh",-30}{"Ngay San Xuat",-20}{"Han Su Dung",-20}{"Gia Ban",-16}{"Giam Gia"}");
            foreach (var sp in tbDTO)
            {
                if (sp.GiaBan == max) 
                    sp.xuat();
            }
        }
        public void DemSoLuongBanh()
        {
            Console.WriteLine($"So luong banh hien co trong cua hang la: {tbDTO.Count}");
        }


    }
}
