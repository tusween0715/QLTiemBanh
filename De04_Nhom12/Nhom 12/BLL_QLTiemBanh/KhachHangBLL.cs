using DAL_QLTiemBanh;
using DTO_QLTiemBanh;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL_QLTiemBanh
{
    public class KhachHangBLL
    {
        KhachHangDAL khDAL = new KhachHangDAL();
        List<KhachHangDTO> khDTO = new List<KhachHangDTO>();

        public List<KhachHangDTO> docfile()
        {
            khDTO = khDAL.docfile("../../../Data/khachhang.xml");
            if (khDTO == null) khDTO = new List<KhachHangDTO>();
            return khDTO;

        }
        public void ShowKhachHang()
        {
            if (khDTO == null || khDTO.Count == 0)
            {
                Console.WriteLine("Chua co du lieu vui long doc file truoc");
                return;
            }
            foreach (var kh in khDTO)
            {
                kh.xuatkh();
                Console.WriteLine();
            }
            Console.WriteLine("-----------------------------------------------------");
        }
        public void XuatSP_DaMua_TheoTenKH()
        {
            Console.WriteLine("Ten khach hang can tra cuu: ");
            string Tencantim = Console.ReadLine().Trim();
            var kh = khDTO.FirstOrDefault(k => k.TenKH.Equals(Tencantim, StringComparison.OrdinalIgnoreCase));
            if (kh == null)
            {
                Console.WriteLine($"Khong tim thay khach hang: {Tencantim}");
                return;
            }
            Console.WriteLine($"\n==== danh sach san pham khach hang {kh.TenKH} da mua ====");
            Console.WriteLine($"{"Ten Banh",-30}{"Ngay San Xuat",-20}{"Han Su Dung",-20}{"Gia Ban",-16}{"Giam Gia"}");
            if (kh.SanPhams.Count == 0)
            {
                Console.WriteLine("Khong co san pham nao da mua");
                return;
            }
            foreach (TiemBanhDTO sp in kh.SanPhams)
            {
                sp.xuat();
                Console.WriteLine();
            }
            Console.WriteLine("-----------------------------------------------------");
        }
        public void InKhachHangMuaHon3SP()
        {
            Console.WriteLine("------ Danh sach khach hang mua hon 3 san pham ------");

            List<KhachHangDTO> khachMuaNhieu = khDTO.Where(kh => kh.SanPhams.Count > 3).ToList();

            if (khachMuaNhieu.Count == 0)
            {
                Console.WriteLine("Khong co khach hang nao mua hon 3 san pham.");
            }
            else
            {
                foreach (var kh in khachMuaNhieu)
                {
                    kh.xuatkh();
                }
            }
        }
        public void xuatKHMuaHangMax()
        {
            var khachMax = khDTO.OrderByDescending(kh => kh.SanPhams.Count).FirstOrDefault();

            if (khachMax != null)
            {
                Console.WriteLine("----- Khach hang mua nhieu nhat -----");
                Console.WriteLine($"Ten khach hang: {khachMax.TenKH}");
                Console.WriteLine($"So san pham da mua: {khachMax.SanPhams.Count}");
                Console.WriteLine("Danh sach san pham da mua:");

                Console.WriteLine($"{"Ten Banh",-30}{"Ngay San Xuat",-20}{"Han Su Dung",-20}{"Gia Ban",-16}{"Giam Gia"}");
                foreach (var sp in khachMax.SanPhams)
                {
                    sp.xuat();
                    Console.WriteLine();
                }
            }
            else
            {
                Console.WriteLine("Khong co khach hang nao trong danh sach!");
            }
        }
    }
}
