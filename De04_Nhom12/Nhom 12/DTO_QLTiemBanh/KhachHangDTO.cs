using DTO_QLTiemBanh;
using System;
using System.Collections.Generic;

public class KhachHangDTO
{
    private string maKH;
    private string tenKH;
    private string soDienThoai;

    public KhachHangDTO()
    {
        SanPhams = new List<TiemBanhDTO>();
    }

    public List<TiemBanhDTO> SanPhams { get; set; }

    public string MaKH
    {
        get { return maKH; }
        set
        {
            maKH = value;
        }
    }

    public string TenKH
    {
        get { return tenKH; }
        set
        {
            tenKH = value;
        }
    }

    public string SoDienThoai
    {
        get { return soDienThoai; }
        set
        {
            soDienThoai = value;
        }
    }


    public void xuatkh()
    {
        Console.WriteLine($"Khach hang: {MaKH} {TenKH} - SĐT: {SoDienThoai}");
        Console.WriteLine("Cac san pham da mua:");
        Console.WriteLine($"{"Ten Banh",-30}{"Ngay San Xuat",-20}{"Han Su Dung",-20}{"Gia Ban",-16}{"Giam Gia"}");
        foreach (var sp in SanPhams)
        {
            sp.xuat();
           
        }
    }
}

 
