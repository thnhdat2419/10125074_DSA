
using System;
using System.Text;

class node
{
    public int Data;
    public node Left;
    public node Right;

    public node(int data)
    {
        Data = data;
        Left = null;
        Right = null;
    }
}

class CayNhiPhan
{
    public node Goc;

    public CayNhiPhan()
    {
        Goc = null;
    }

    // Tao cay nhi phan mau
    public void TaoCayMau()
    {
        Goc = new node(10);

        Goc.Left = new node(5);
        Goc.Right = new node(8);

        Goc.Left.Left = new node(4);
        Goc.Left.Right = new node(7);

        Goc.Right.Left = new node(6);
        Goc.Right.Right = new node(9);

        Goc.Left.Left.Left = new node(2);
        Goc.Left.Left.Right = new node(3);
    }

    // Bai 1: Dem so nut
    public int DemNut(node p)
    {
        if (p == null)
            return 0;

        return 1 + DemNut(p.Left) + DemNut(p.Right);
    }

    // Bai 2: Tinh tong gia tri cac nut
    public int TongNut(node p)
    {
        if (p == null)
            return 0;

        return p.Data + TongNut(p.Left) + TongNut(p.Right);
    }

    // Bai 3: Duyet NLR
    public void NLR(node p)
    {
        if (p == null)
            return;

        Console.Write(p.Data + " ");
        NLR(p.Left);
        NLR(p.Right);
    }

    // Bai 4: Hien thi cac nut chan
    public void HienThiChan(node p)
    {
        if (p == null)
            return;

        if (p.Data % 2 == 0)
            Console.Write(p.Data + " ");

        HienThiChan(p.Left);
        HienThiChan(p.Right);
    }

    // Bai 5: Dem cac nut chan
    public int DemChan(node p)
    {
        if (p == null)
            return 0;

        int dem = 0;

        if (p.Data % 2 == 0)
            dem = 1;

        return dem + DemChan(p.Left) + DemChan(p.Right);
    }

    // Bai 6: Tim nut trong cay nhi phan
    public node Tim(node p, int x)
    {
        if (p == null)
            return null;

        if (p.Data == x)
            return p;

        node kq = Tim(p.Left, x);

        if (kq != null)
            return kq;

        return Tim(p.Right, x);
    }

    // Dem so con cua mot nut
    public int DemCon(node p)
    {
        if (p == null)
            return 0;

        int dem = 0;

        if (p.Left != null)
            dem++;

        if (p.Right != null)
            dem++;

        return dem;
    }

    // Bai 7: Duyet cay con trai
    public void Bai7()
    {
        if (Goc == null || Goc.Left == null)
        {
            Console.WriteLine("Cay khong co cay con trai");
            return;
        }

        Console.WriteLine("Cac nut tren cay con trai:");
        NLR(Goc.Left);
    }

    // Bai 8: Duyet LNR
    public void LNR(node p)
    {
        if (p == null)
            return;

        LNR(p.Left);
        Console.Write(p.Data + " ");
        LNR(p.Right);
    }

    // Bai 8: Duyet LRN
    public void LRN(node p)
    {
        if (p == null)
            return;

        LRN(p.Left);
        LRN(p.Right);
        Console.Write(p.Data + " ");
    }
}

class BT_Chuong6
{
    static CayNhiPhan Cay = new CayNhiPhan();

    // Bai 1
    static void Bai1()
    {
        Console.WriteLine("BAI 1: DEM SO NUT");
        Console.WriteLine("So nut tren cay: " + Cay.DemNut(Cay.Goc));
    }

    // Bai 2
    static void Bai2()
    {
        Console.WriteLine("BAI 2: TINH TONG CAC NUT");
        Console.WriteLine("Tong gia tri cac nut: " + Cay.TongNut(Cay.Goc));
    }

    // Bai 3
    static void Bai3()
    {
        Console.WriteLine("BAI 3: DUYET NLR");
        Console.Write("NLR: ");
        Cay.NLR(Cay.Goc);
        Console.WriteLine();
    }

    // Bai 4
    static void Bai4()
    {
        Console.WriteLine("BAI 4: HIEN THI NUT CHAN");
        Console.Write("Cac nut chan: ");
        Cay.HienThiChan(Cay.Goc);
        Console.WriteLine();
    }

    // Bai 5
    static void Bai5()
    {
        Console.WriteLine("BAI 5: DEM NUT CHAN");
        Console.WriteLine("So nut chan: " + Cay.DemChan(Cay.Goc));
    }

    // Bai 6
    static void Bai6()
    {
        Console.WriteLine("BAI 6: TIM NUT VA DEM SO CON");

        Console.Write("Nhap gia tri nut can tim: ");
        int x = int.Parse(Console.ReadLine());

        node p = Cay.Tim(Cay.Goc, x);

        if (p == null)
        {
            Console.WriteLine("Khong tim thay nut " + x);
        }
        else
        {
            Console.WriteLine("Tim thay nut " + x);
            Console.WriteLine("So con cua nut: " + Cay.DemCon(p));
        }
    }

    // Bai 7
    static void Bai7()
    {
        Console.WriteLine("BAI 7: DUYET CAY CON TRAI");
        Cay.Bai7();
    }

    // Bai 8
    static void Bai8()
    {
        Console.WriteLine("BAI 8: CAC THU TU DUYET CAY");

        Console.Write("NLR: ");
        Cay.NLR(Cay.Goc);

        Console.WriteLine();

        Console.Write("LNR: ");
        Cay.LNR(Cay.Goc);

        Console.WriteLine();

        Console.Write("LRN: ");
        Cay.LRN(Cay.Goc);

        Console.WriteLine();
    }

    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        Cay.TaoCayMau();

        Bai1();
        Console.ReadKey();

        Console.Clear();
        Bai2();
        Console.ReadKey();

        Console.Clear();
        Bai3();
        Console.ReadKey();

        Console.Clear();
        Bai4();
        Console.ReadKey();

        Console.Clear();
        Bai5();
        Console.ReadKey();

        Console.Clear();
        Bai6();
        Console.ReadKey();

        Console.Clear();
        Bai7();
        Console.ReadKey();

        Console.Clear();
        Bai8();
        Console.ReadKey();

        Console.ReadKey();
    }
}
