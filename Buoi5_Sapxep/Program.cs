
using System;

class SinhVien
{
    public string MaSV;
    public string HoTen;
    public double Diem1;
    public double Diem2;
    public double Diem3;

    public double DiemTB
    {
        get
        {
            return (Diem1 + Diem2 + Diem3) / 3;
        }
    }

    public SinhVien(string masv, string hoten,
                    double diem1, double diem2, double diem3)
    {
        MaSV = masv;
        HoTen = hoten;
        Diem1 = diem1;
        Diem2 = diem2;
        Diem3 = diem3;
    }

    public string ThongTin()
    {
        return $"Ma SV: {MaSV} | " +
               $"Ho ten: {HoTen} | " +
               $"Diem 1: {Diem1} | " +
               $"Diem 2: {Diem2} | " +
               $"Diem 3: {Diem3} | " +
               $"Diem TB: {DiemTB:F2}";
    }
}

class DSSinhVien
{
    public SinhVien[] DS = new SinhVien[5];
    public int ViTri = 0;

    // Them sinh vien
    public void ThemSV(SinhVien a)
    {
        if (ViTri >= DS.Length)
        {
            Console.WriteLine("Danh sach da day!");
            return;
        }

        DS[ViTri] = a;
        ViTri++;
    }

    // Hien thi danh sach
    public void HienThi()
    {
        for (int i = 0; i < ViTri; i++)
        {
            Console.WriteLine(DS[i].ThongTin());
        }
    }

    // Bai 1: Sap xep diem trung binh giam dan
    public void SapXepDiemTB()
    {
        for (int i = 0; i < ViTri - 1; i++)
        {
            for (int j = 0; j < ViTri - 1 - i; j++)
            {
                if (DS[j].DiemTB < DS[j + 1].DiemTB)
                {
                    SinhVien tam = DS[j];

                    DS[j] = DS[j + 1];

                    DS[j + 1] = tam;
                }
            }
        }
    }

    // Bai 2: Sap xep ho ten tang dan
    public void SapXepHoTen()
    {
        for (int i = 0; i < ViTri - 1; i++)
        {
            for (int j = 0; j < ViTri - 1 - i; j++)
            {
                if (string.Compare(
                    DS[j].HoTen,
                    DS[j + 1].HoTen,
                    StringComparison.OrdinalIgnoreCase) > 0)
                {
                    SinhVien tam = DS[j];

                    DS[j] = DS[j + 1];

                    DS[j + 1] = tam;
                }
            }
        }
    }
}

class BT_Chuong7
{
    // Tao danh sach sinh vien
    static DSSinhVien TaoDS()
    {
        DSSinhVien a = new DSSinhVien();

        a.ThemSV(new SinhVien("SV01", "Tran Van Binh", 7, 8, 9));
        a.ThemSV(new SinhVien("SV02", "Giang Anh Quang", 6, 7, 5));
        a.ThemSV(new SinhVien("SV03", "Le Chi Truong", 9, 9, 8));
        a.ThemSV(new SinhVien("SV04", "Nguyen Tuan Linh", 5, 6, 8));
        a.ThemSV(new SinhVien("SV05", "Giang Minh Thuy", 8, 7, 7));

        return a;
    }

    // Bai 1
    static void Bai1()
    {
        Console.WriteLine("BAI 1:");

        DSSinhVien a1 = TaoDS();

        Console.WriteLine("Danh sach ban dau:");
        a1.HienThi();

        a1.SapXepDiemTB();

        Console.WriteLine("\nDanh sach sau khi sap xep diem TB giam dan:");
        a1.HienThi();
    }

    // Bai 2
    static void Bai2()
    {
        Console.WriteLine("BAI 2:");

        DSSinhVien a2 = TaoDS();

        Console.WriteLine("Danh sach ban dau:");
        a2.HienThi();

        a2.SapXepHoTen();

        Console.WriteLine("\nDanh sach sau khi sap xep ho ten tang dan:");
        a2.HienThi();
    }

    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;


        Bai1();
        Console.ReadKey();

        Bai2();
        Console.ReadKey();
    }
}

