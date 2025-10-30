using BLL_QLTiemBanh;
using DTO_QLTiemBanh;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GUI_QLTiemBanh
{
    public class KhachHangGUI
    {
        KhachHangBLL khBLL = new KhachHangBLL();
        public void showKhachHang()
        {
            List<KhachHangDTO> khachHangs = khBLL.docfile();
            Console.WriteLine("---------------Danh sach khach hang da mua banh------------");
            Console.WriteLine("Ma khach hang \t Ten khach hang \t SDT");
            foreach (KhachHangDTO kh in khachHangs)
            {
                kh.xuatkh();
                Console.WriteLine();
            }
        }
        public void menuKH()
        {
            Console.WriteLine("1. Doc danh sach khach hang tu file xml");
            Console.WriteLine("2. Xuat danh sach khach hang da mua banh");
            Console.WriteLine("3. Xuat san pham da mua khi biet ten khach hang");
            Console.WriteLine("4. In danh sach khach hàng mua nhieu hon 3 san pham");
            Console.WriteLine("5. In ra khach hang mua hang nhieu nhat");
        }

        public void process()
        {
            List<KhachHangDTO> dsKH = new List<KhachHangDTO>();
            int chon;
            do
            {
                menuKH();
                Console.WriteLine("Nhap lua chon: ");
                chon = int.Parse(Console.ReadLine());
                switch (chon)
                {
                    case 1:
                        {

                            khBLL.docfile();
                            Console.WriteLine("Doc file thanh cong");
                            break;
                        }
                    case 2:
                        {
                            showKhachHang();
                            break;
                        }
                    case 3:
                        {
                            khBLL.XuatSP_DaMua_TheoTenKH();
                            break;
                        }
                    case 4:
                        {
                            khBLL.InKhachHangMuaHon3SP();
                            break;
                        }
                    case 5:
                        {
                            khBLL.xuatKHMuaHangMax();
                            break;
                        }
                }
                
            } while(chon!=0);
            }
    }
}
