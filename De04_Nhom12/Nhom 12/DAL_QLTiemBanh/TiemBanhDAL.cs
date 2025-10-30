using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using DTO_QLTiemBanh;

namespace DAL_QLTiemBanh
{
    public class TiemBanhDAL
    {
        List<TiemBanhDTO> SanPhams = new List<TiemBanhDTO>();
        
        
        public List<TiemBanhDTO> readfile(string filename)
        {
            try
            {
                List<TiemBanhDTO> SanPhams = new List<TiemBanhDTO>();
                XmlDocument doc = new XmlDocument();
                doc.Load(filename);
                XmlNodeList listSP = doc.SelectNodes("/cuahang/danhsachsanpham/sanpham");
                foreach (XmlNode node in listSP)
                {
                    string loai = node.Attributes["loai"].Value;
                    string tenbanh = node["tenbanh"].InnerText;
                    DateTime ngaysx = DateTime.Parse(node["ngaysx"].InnerText);
                    DateTime hsd = DateTime.Parse(node["hsd"].InnerText);
                    double giaban = double.Parse(node["giaban"].InnerText);
                    if (loai == "1")
                    {
                        int kichthuoc = int.Parse(node["kichthuoc"].InnerText);
                        SanPhams.Add(new BanhKem(tenbanh, ngaysx, hsd, giaban, kichthuoc));
                    }
                    else if (loai == "2")
                    {
                        string dongbanh = node["dongbanh"].InnerText;
                        int sl = node["soluong"] != null ? int.Parse(node["soluong"].InnerText) : 0;  
                        SanPhams.Add(new BanhHandmade(tenbanh, ngaysx, hsd, giaban, dongbanh, sl));
                    }
                    else
                    {
                        string cachbaoquan = node["cachbaoquan"].InnerText;
                        SanPhams.Add(new BanhNgot(tenbanh, ngaysx, hsd, giaban, cachbaoquan));
                    }
                }
                return SanPhams;
            }
            catch (Exception e)
            {
               
                return null; 
            }
        }

       
    }
}
