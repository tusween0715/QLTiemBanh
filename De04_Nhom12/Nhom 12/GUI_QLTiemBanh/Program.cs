using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using GUI_QLTiemBanh;

namespace QLTiemBanh
{
    class Program
    {
        static void Main(string[] args)
        {
            TiemBanhGUI gui = new TiemBanhGUI();
            KhachHangGUI khgui=new KhachHangGUI();
            
            int luachon;
            do
            {
                Console.WriteLine("1.Danh sach san pham");
                Console.WriteLine("2.Danh sach khach hang");
            Console.WriteLine("Nhap lua chon: ");
            luachon = int.Parse(Console.ReadLine());
                switch (luachon)
                {
                    case 1:
                        {
                        gui.process();
                            break;
                        }
                    case 2:
                        {
                            khgui.process();
                            break;
                        }
                }
                Console.WriteLine("Nhan phim de tiep tuc");
                Console.WriteLine("-----------------------------------------------------");
                Console.ReadKey();

            } while (luachon != 0);
            
        }
    }
}