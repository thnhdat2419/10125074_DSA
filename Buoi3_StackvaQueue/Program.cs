using System;
using System.Collections.Generic;
using System.Text;

namespace Buoi03_Stack_Queue
{
    // BAI 1: KIEM TRA DAU NGOAC
    class Bai1
    {
        static bool KiemTraBieuThuc(string s)
        {
            Stack<char> st = new Stack<char>();

            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];

                // Gap dau ngoac mo thi dua vao Stack
                if (c == '(' || c == '[' || c == '{')
                {
                    st.Push(c);
                }
                // Gap dau ngoac dong thi kiem tra
                else if (c == ')' || c == ']' || c == '}')
                {
                    if (st.Count == 0)
                    {
                        return false;
                    }

                    char dauMo = st.Pop();

                    if (c == ')' && dauMo != '(')
                        return false;

                    if (c == ']' && dauMo != '[')
                        return false;

                    if (c == '}' && dauMo != '{')
                        return false;
                }
            }

            // Stack rong nghia la cac dau ngoac da duoc dong day du
            if (st.Count == 0)
                return true;

            return false;
        }

        public static void Run()
        {
            Console.WriteLine("\n--- BAI 1: KIEM TRA DAU NGOAC ---");

            string[] mau = {
                "{[a + (b * c)] - d}",
                "[(a + b) * (c - d]",
                "((a + b))"
            };

            for (int i = 0; i < mau.Length; i++)
            {
                Console.WriteLine(mau[i]);

                if (KiemTraBieuThuc(mau[i]))
                    Console.WriteLine("Hop le");
                else
                    Console.WriteLine("Khong hop le");
            }

            Console.Write("Nhap bieu thuc cua ban: ");
            string s = Console.ReadLine();

            if (KiemTraBieuThuc(s))
                Console.WriteLine("Bieu thuc hop le");
            else
                Console.WriteLine("Bieu thuc khong hop le");
        }
    }

    // BAI 2: LICH SU TRINH DUYET WEB
    class Bai2
    {
        public static void Run()
        {
            Console.WriteLine("\n--- BAI 2: LICH SU TRINH DUYET WEB ---");

            Stack<string> back = new Stack<string>();
            Stack<string> forward = new Stack<string>();

            string hienTai = "https://google.com";
            string chon;

            while (true)
            {
                Console.WriteLine("\nTrang hien tai: " + hienTai);
                Console.WriteLine("1. Truy cap trang moi");
                Console.WriteLine("2. Back");
                Console.WriteLine("3. Forward");
                Console.WriteLine("0. Quay lai");
                Console.Write("Chon: ");
                chon = Console.ReadLine();

                if (chon == "1")
                {
                    Console.Write("Nhap dia chi trang web: ");
                    string trangMoi = Console.ReadLine();

                    back.Push(hienTai);
                    hienTai = trangMoi;

                    // Truy cap trang moi thi xoa lich su Forward
                    forward.Clear();

                    Console.WriteLine("Da truy cap: " + hienTai);
                }
                else if (chon == "2")
                {
                    if (back.Count > 0)
                    {
                        forward.Push(hienTai);
                        hienTai = back.Pop();

                        Console.WriteLine("Da quay lai: " + hienTai);
                    }
                    else
                    {
                        Console.WriteLine("Khong co trang truoc do");
                    }
                }
                else if (chon == "3")
                {
                    if (forward.Count > 0)
                    {
                        back.Push(hienTai);
                        hienTai = forward.Pop();

                        Console.WriteLine("Da tien toi: " + hienTai);
                    }
                    else
                    {
                        Console.WriteLine("Khong co trang tiep theo");
                    }
                }
                else if (chon == "0")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Lua chon khong hop le");
                }
            }
        }
    }

    // BAI 3: MO PHONG FUNCTION CALL STACK
    class Bai3
    {
        static Stack<string> callStack = new Stack<string>();

        static void HienThiStack()
        {
            Console.WriteLine("Call Stack:");

            foreach (string tenHam in callStack)
            {
                Console.WriteLine(tenHam);
            }

            if (callStack.Count == 0)
                Console.WriteLine("Stack rong");
        }

        static void GoiHam(string tenHam)
        {
            Console.WriteLine("\nGoi ham: " + tenHam);
            callStack.Push(tenHam);
            HienThiStack();
        }

        static void KetThucHam()
        {
            if (callStack.Count > 0)
            {
                string tenHam = callStack.Pop();

                Console.WriteLine("\nKet thuc ham: " + tenHam);
                HienThiStack();
            }
            else
            {
                Console.WriteLine("Stack dang rong");
            }
        }

        public static void Run()
        {
            Console.WriteLine("\n--- BAI 3: FUNCTION CALL STACK ---");

            callStack.Clear();

            GoiHam("Main()");
            GoiHam("TinhTong()");
            GoiHam("KiemTraSo()");

            KetThucHam();
            KetThucHam();

            GoiHam("InKetQua()");

            KetThucHam();
            KetThucHam();
        }
    }

    // BAI 4: MO PHONG HE THONG IN
    class Bai4
    {
        public static void Run()
        {
            Console.WriteLine("\n--- BAI 4: HE THONG IN AN ---");

            Queue<string> hangDoi = new Queue<string>();

            hangDoi.Enqueue("TaiLieu_BaoCaoDSA.pdf");
            hangDoi.Enqueue("DeThi_LapTrinh.docx");
            hangDoi.Enqueue("AnhThe.png");

            string chon;

            while (true)
            {
                Console.WriteLine("\nSo tai lieu dang cho: " + hangDoi.Count);
                Console.WriteLine("1. Them tai lieu");
                Console.WriteLine("2. In tai lieu");
                Console.WriteLine("3. Xem danh sach");
                Console.WriteLine("0. Quay lai");
                Console.Write("Chon: ");
                chon = Console.ReadLine();

                if (chon == "1")
                {
                    Console.Write("Nhap ten tai lieu: ");
                    string ten = Console.ReadLine();

                    hangDoi.Enqueue(ten);
                    Console.WriteLine("Da them tai lieu");
                }
                else if (chon == "2")
                {
                    if (hangDoi.Count > 0)
                    {
                        string taiLieu = hangDoi.Dequeue();
                        Console.WriteLine("Dang in: " + taiLieu);
                    }
                    else
                    {
                        Console.WriteLine("Hang doi dang rong");
                    }
                }
                else if (chon == "3")
                {
                    if (hangDoi.Count == 0)
                    {
                        Console.WriteLine("Hang doi dang rong");
                    }
                    else
                    {
                        foreach (string ten in hangDoi)
                        {
                            Console.WriteLine(ten);
                        }
                    }
                }
                else if (chon == "0")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Lua chon khong hop le");
                }
            }
        }
    }

    // BAI 5: MO PHONG DUONG TRUYEN DU LIEU MANG
    class Bai5
    {
        public static void Run()
        {
            Console.WriteLine("\n--- BAI 5: DUONG TRUYEN DU LIEU MANG ---");

            Queue<string> hangDoi = new Queue<string>();

            // Dua cac goi tin vao Queue
            hangDoi.Enqueue("Packet_01 [SYN]");
            hangDoi.Enqueue("Packet_02 [ACK]");
            hangDoi.Enqueue("Packet_03 [DATA: Hello]");
            hangDoi.Enqueue("Packet_04 [FIN]");

            Console.WriteLine("Danh sach goi tin da gui:");

            foreach (string goiTin in hangDoi)
            {
                Console.WriteLine(goiTin);
            }

            // Lay goi tin ra theo thu tu den
            Console.WriteLine("\nBat dau xu ly goi tin:");

            while (hangDoi.Count > 0)
            {
                string goiTin = hangDoi.Dequeue();
                Console.WriteLine("Da xu ly: " + goiTin);
            }
        }
    }

    // BAI 6: QUAN LY HANG DOI KHACH HANG
    class Bai6
    {
        class KhachHang
        {
            public int SoThuTu;
            public string HoTen;
            public string DichVu;
            public string ThoiGianDen;
        }

        public static void Run()
        {
            Console.WriteLine("\n--- BAI 6: HANG DOI KHACH HANG ---");

            Queue<KhachHang> hangDoi = new Queue<KhachHang>();
            int stt = 1;
            string chon;

            // Them khach hang mau
            KhachHang kh1 = new KhachHang();
            kh1.SoThuTu = stt++;
            kh1.HoTen = "Nguyen Van An";
            kh1.DichVu = "Mo the";
            kh1.ThoiGianDen = "08:05";
            hangDoi.Enqueue(kh1);

            KhachHang kh2 = new KhachHang();
            kh2.SoThuTu = stt++;
            kh2.HoTen = "Tran Thi Binh";
            kh2.DichVu = "Gui tiet kiem";
            kh2.ThoiGianDen = "08:10";
            hangDoi.Enqueue(kh2);

            KhachHang kh3 = new KhachHang();
            kh3.SoThuTu = stt++;
            kh3.HoTen = "Le Hoang Cuong";
            kh3.DichVu = "Chuyen tien";
            kh3.ThoiGianDen = "08:12";
            hangDoi.Enqueue(kh3);

            while (true)
            {
                Console.WriteLine("\nSo khach dang cho: " + hangDoi.Count);
                Console.WriteLine("1. Them khach hang");
                Console.WriteLine("2. Phuc vu khach tiep theo");
                Console.WriteLine("3. Xem danh sach khach dang cho");
                Console.WriteLine("0. Quay lai");
                Console.Write("Chon: ");
                chon = Console.ReadLine();

                if (chon == "1")
                {
                    KhachHang kh = new KhachHang();

                    kh.SoThuTu = stt++;

                    Console.Write("Nhap ho ten: ");
                    kh.HoTen = Console.ReadLine();

                    Console.Write("Nhap dich vu: ");
                    kh.DichVu = Console.ReadLine();

                    kh.ThoiGianDen = DateTime.Now.ToString("HH:mm");

                    hangDoi.Enqueue(kh);

                    Console.WriteLine("Da them khach hang vao hang doi");
                }
                else if (chon == "2")
                {
                    if (hangDoi.Count > 0)
                    {
                        KhachHang kh = hangDoi.Dequeue();

                        Console.WriteLine("Moi khach hang so " + kh.SoThuTu + " vao quay");
                        Console.WriteLine("Ho ten: " + kh.HoTen);
                        Console.WriteLine("Dich vu: " + kh.DichVu);
                        Console.WriteLine("Thoi gian den: " + kh.ThoiGianDen);
                    }
                    else
                    {
                        Console.WriteLine("Khong co khach hang dang cho");
                    }
                }
                else if (chon == "3")
                {
                    if (hangDoi.Count == 0)
                    {
                        Console.WriteLine("Hang doi dang rong");
                    }
                    else
                    {
                        foreach (KhachHang kh in hangDoi)
                        {
                            Console.WriteLine("So thu tu: " + kh.SoThuTu);
                            Console.WriteLine("Ho ten: " + kh.HoTen);
                            Console.WriteLine("Dich vu: " + kh.DichVu);
                            Console.WriteLine("Thoi gian den: " + kh.ThoiGianDen);
                            Console.WriteLine("----------------------");
                        }
                    }
                }
                else if (chon == "0")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Lua chon khong hop le");
                }
            }
        }
    }

    // CHUONG TRINH CHINH
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            string chon;

            while (true)
            {
                Console.WriteLine("\n========== BUOI 03: STACK VA QUEUE ==========");
                Console.WriteLine("1. Bai 1: Kiem tra dau ngoac");
                Console.WriteLine("2. Bai 2: Lich su trinh duyet web");
                Console.WriteLine("3. Bai 3: Function Call Stack");
                Console.WriteLine("4. Bai 4: He thong in an");
                Console.WriteLine("5. Bai 5: Duong truyen du lieu mang");
                Console.WriteLine("6. Bai 6: Hang doi khach hang");
                Console.WriteLine("0. Thoat");
                Console.Write("Chon bai: ");

                chon = Console.ReadLine();

                if (chon == "1")
                    Bai1.Run();
                else if (chon == "2")
                    Bai2.Run();
                else if (chon == "3")
                    Bai3.Run();
                else if (chon == "4")
                    Bai4.Run();
                else if (chon == "5")
                    Bai5.Run();
                else if (chon == "6")
                    Bai6.Run();
                else if (chon == "0")
                    break;
                else
                    Console.WriteLine("Lua chon khong hop le");
            }
        }
    }
}
