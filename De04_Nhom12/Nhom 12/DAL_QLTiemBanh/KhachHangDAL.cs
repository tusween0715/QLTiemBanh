using DTO_QLTiemBanh;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace DAL_QLTiemBanh
{
    public class KhachHangDAL
    {
        List<KhachHangDTO> khachHangs = new List<KhachHangDTO>();
     public List<KhachHangDTO> docfile(string filename)
        {
            try
            {
                List<KhachHangDTO> khachHangs = new List<KhachHangDTO>();
                XmlDocument doc = new XmlDocument();
                doc.Load(filename);
                XmlNodeList listKH = doc.GetElementsByTagName("danhsachkhachhang");
                foreach (XmlNode khnode in listKH)
                {
                    KhachHangDTO kh = new KhachHangDTO();
                    kh.MaKH= khnode["makh"].InnerText;
                    kh.TenKH = khnode["tenkh"].InnerText;
                    kh.SoDienThoai = khnode["sdt"].InnerText;
                    XmlNodeList listSP = khnode.SelectNodes("sanphammua");
                    foreach (XmlNode spNode in listSP)
                    {
                        string loai = spNode.Attributes["loai"].Value;
                        string tenbanh = spNode["tenbanh"].InnerText;
                        DateTime ngaysx = DateTime.Parse(spNode["ngaysx"].InnerText);
                        DateTime hsd = DateTime.Parse(spNode["hsd"].InnerText);
                        double giaban = double.Parse(spNode["giaban"].InnerText);
                        TiemBanhDTO sp = null;
                        if (loai == "1")
                        {
                            int kichthuoc = int.Parse(spNode["kichthuoc"].InnerText);
                            sp = new BanhKem(tenbanh, ngaysx, hsd, giaban, kichthuoc);
                        }
                        else if (loai == "2")
                        {
                            string dongbanh = spNode["dongbanh"].InnerText;
                            int sl = int.Parse(spNode["soluong"].InnerText);  
                            sp = new BanhHandmade(tenbanh, ngaysx, hsd, giaban, dongbanh, sl);
                        }
                        else
                        {
                            string cachbaoquan = spNode["cachbaoquan"].InnerText;
                            sp = new BanhNgot(tenbanh, ngaysx, hsd, giaban, cachbaoquan);
                        }
                        kh.SanPhams.Add(sp);
                    }
                    khachHangs.Add(kh);
                }
                return khachHangs;
            }
            catch (Exception e)
            {
                Console.WriteLine("Loi khi doc file: " + e.Message);
                return null;
            }
        }
    }
}
