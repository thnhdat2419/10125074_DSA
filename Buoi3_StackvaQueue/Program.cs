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

            while (true)
            {
                Console.WriteLine("\nSo khach dang cho: " + hangDoi.Count);
                Console.WriteLine("1. Them khach hang");
                Console.WriteLine("2. Phuc vu khach tiep theo");
                Console.WriteLine("3. Xem danh sach khach dang cho");
                Console.WriteLine("0. Ket thuc bai nay");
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

            Bai1.Run();
            Bai2.Run();
            Bai3.Run();
            Bai4.Run();
            Bai5.Run();
            Bai6.Run();

            Console.WriteLine("\nDa hoan thanh tat ca cac bai!");
        }
    }
}
