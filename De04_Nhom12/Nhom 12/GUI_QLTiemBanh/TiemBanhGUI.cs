using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLL_QLTiemBanh;
using DTO_QLTiemBanh;

namespace GUI_QLTiemBanh
{
    public class TiemBanhGUI
    {
        TiemBanhBLL tbBLL = new TiemBanhBLL();
        public void showTiemBanh()
        {
            List<TiemBanhDTO> SanPhams = tbBLL.DocFile();
            Console.WriteLine("----------------Danh sach banh tai cua hang---------------");
            Console.WriteLine($"{"Ten Banh",-30}{"Ngay San Xuat",-20}{"Han Su Dung",-20}{"Gia Ban",-16}{"Giam Gia",-10}");
            foreach (TiemBanhDTO t in SanPhams)
            {
                t.xuat();
                Console.WriteLine();
            }
        }
        public void menu()
        {
            Console.WriteLine("1.Doc danh sach san pham file xml");
            Console.WriteLine("2.Them 1 san pham");
            Console.WriteLine("3.Xuat danh sach san pham");
            Console.WriteLine("4.Tim kiem san pham khi ten banh");
            Console.WriteLine("5.Cap nhat gia ban cho banh handmade");
            Console.WriteLine("6.Xuat danh sach cac loai banh co gia tren 150");
            Console.WriteLine("7.Xuat danh sach san pham thuoc loai banh kem");
            Console.WriteLine("8.In san pham co ngay san xuat tren 3 thang");
            Console.WriteLine("9.Tim banh co gia cao nhat");
            Console.WriteLine("10.Dem so luong banh co trong cua hang");
        }
        public void process()
        {
            List<TiemBanhDTO> dsSP = new List<TiemBanhDTO>();
            
            int chon;
            do
            {
                menu();
                Console.WriteLine("Nhap lua chon: ");
                chon = int.Parse(Console.ReadLine());
                switch (chon)
                {
                    case 1:
                        {

                            tbBLL.DocFile();
                            Console.WriteLine("Doc file thanh cong");
                            break;
                        }
                    case 2:
                        {
                           
                            tbBLL.themSP();
                            
                            break;
                        }
                    case 3:
                        {
                            showTiemBanh();
                            break;
                        }
                    case 4:
                        {
                            tbBLL.TimSP_TheoTenBanh();
                            break;
                        }
                    case 5:
                        {
                            tbBLL.CapNhatBanhHandMade();
                            break;
                        }
                    case 6:
                        {
                            tbBLL.XuatDanhSachBanhGiaTren150(); 
                            break;
                        }
                    case 7:
                        {
                            tbBLL.XuatDanhSachBanhKem();
                            break;
                        }
                    case 8:
                        {
                            tbBLL.InSanPhamSanXuatHon3Thang();
                            break;
                        }
                    case 9:
                        {
                            Console.WriteLine("Banh co gia cao nhat:");
                            tbBLL.TimGiaCaoNhat();
                            break;
                        }
                    case 10:
                        {
                            tbBLL.DemSoLuongBanh();
                            break;
                        }
                }

            } while (chon != 0);
        }

    }
}
