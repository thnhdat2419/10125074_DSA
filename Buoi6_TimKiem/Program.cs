using System;

class NguoiDung
        {
            public string Ten;
            public string SDT;

            public NguoiDung(string ten, string sdt)
            {
                Ten = ten;
                SDT = sdt;
            }
        }

        class DanhBa
        {
            public List<NguoiDung> danhSach = new List<NguoiDung>();

            public void TaoDuLieu()
            {
                danhSach.Add(new NguoiDung("Pham Van Nam", "0981234567"));
                danhSach.Add(new NguoiDung("Nguyen Thi Hoa", "0912345678"));
                danhSach.Add(new NguoiDung("Tran Minh Duc", "0976543210"));
                danhSach.Add(new NguoiDung("Le Thu Trang", "0905123456"));
                danhSach.Add(new NguoiDung("Hoang Van Long", "0967891234"));
            }

            public void HienThi()
            {
                foreach (NguoiDung nguoi in danhSach)
                {
                    Console.WriteLine(nguoi.Ten + " - " + nguoi.SDT);
                }
            }

            // Tim kiem tuan tu
            public void TimKiem(string tuKhoa)
            {
                bool timThay = false;

                foreach (NguoiDung nguoi in danhSach)
                {
                    if (nguoi.Ten.ToLower().Contains(tuKhoa.ToLower()) ||
                        nguoi.SDT.Contains(tuKhoa))
                    {
                        Console.WriteLine(nguoi.Ten + " - " + nguoi.SDT);
                        timThay = true;
                    }
                }

                if (!timThay)
                    Console.WriteLine("Khong tim thay!");
            }

            // Sap xep Bubble Sort
            public void SapXep()
            {
                for (int i = 0; i < danhSach.Count - 1; i++)
                {
                    for (int j = 0; j < danhSach.Count - i - 1; j++)
                    {
                        if (string.Compare(danhSach[j].Ten, danhSach[j + 1].Ten) > 0)
                        {
                            NguoiDung tam = danhSach[j];
                            danhSach[j] = danhSach[j + 1];
                            danhSach[j + 1] = tam;
                        }
                    }
                }
            }

            // Tim kiem nhi phan
            public void TimNhiPhan(string ten)
            {
                SapXep();

                int dau = 0;
                int cuoi = danhSach.Count - 1;

                while (dau <= cuoi)
                {
                    int giua = (dau + cuoi) / 2;
                    int kq = string.Compare(danhSach[giua].Ten, ten);

                    if (kq == 0)
                    {
                        Console.WriteLine("Tim thay: " + danhSach[giua].Ten);
                        return;
                    }
                    else if (kq < 0)
                        dau = giua + 1;
                    else
                        cuoi = giua - 1;
                }

                Console.WriteLine("Khong tim thay!");
            }

            public void Them(string ten, string sdt)
            {
                danhSach.Add(new NguoiDung(ten, sdt));
            }

            public void Xoa(string ten)
            {
                int soLuong = danhSach.RemoveAll(x => x.Ten == ten);

                if (soLuong > 0)
                    Console.WriteLine("Da xoa!");
                else
                    Console.WriteLine("Khong tim thay!");
            }
        }

        // ===== BAI 2: CAY NHI PHAN TIM KIEM =====

        class SinhVien
        {
            public string MaSV;
            public string HoTen;
            public double DiemTB;

            public SinhVien(string ma, string ten, double diem)
            {
                MaSV = ma;
                HoTen = ten;
                DiemTB = diem;
            }
        }

        class Node
        {
            public SinhVien DuLieu;
            public Node Trai;
            public Node Phai;

            public Node(SinhVien sv)
            {
                DuLieu = sv;
                Trai = null;
                Phai = null;
            }
        }

        class CayBST
        {
            public Node Goc;

            // Them sinh vien vao cay
            public Node Them(Node goc, SinhVien sv)
            {
                if (goc == null)
                    return new Node(sv);

                if (string.Compare(sv.MaSV, goc.DuLieu.MaSV) < 0)
                    goc.Trai = Them(goc.Trai, sv);
                else if (string.Compare(sv.MaSV, goc.DuLieu.MaSV) > 0)
                    goc.Phai = Them(goc.Phai, sv);

                return goc;
            }

            // Tim sinh vien
            public SinhVien Tim(string ma)
            {
                Node p = Goc;

                while (p != null)
                {
                    int kq = string.Compare(ma, p.DuLieu.MaSV);

                    if (kq == 0)
                        return p.DuLieu;
                    else if (kq < 0)
                        p = p.Trai;
                    else
                        p = p.Phai;
                }

                return null;
            }

            // Duyet cay theo thu tu LNR
            public void Duyet(Node goc)
            {
                if (goc == null)
                    return;

                Duyet(goc.Trai);

                Console.WriteLine(goc.DuLieu.MaSV + " - " +
                    goc.DuLieu.HoTen + " - " + goc.DuLieu.DiemTB);

                Duyet(goc.Phai);
            }
        }

        class Program
        {
            static void Main()
            {
                DanhBa db = new DanhBa();
                db.TaoDuLieu();

                Console.WriteLine("BAI 1: DANH BA");
                db.HienThi();

                Console.WriteLine("\nTim kiem tuan tu:");
                db.TimKiem("Nam");

                Console.WriteLine("\nDanh sach sau khi sap xep:");
                db.SapXep();
                db.HienThi();

                Console.WriteLine("\nTim kiem nhi phan:");
                db.TimNhiPhan("Tran Minh Duc");

                CayBST cay = new CayBST();

                cay.Goc = cay.Them(cay.Goc,
                    new SinhVien("SV04", "Doan Van Hung", 7.5));

                cay.Goc = cay.Them(cay.Goc,
                    new SinhVien("SV02", "Nguyen Thi Mai", 8.2));

                cay.Goc = cay.Them(cay.Goc,
                    new SinhVien("SV06", "Tran Quoc Bao", 6.8));

                cay.Goc = cay.Them(cay.Goc,
                    new SinhVien("SV01", "Le Van An", 9.0));

                cay.Goc = cay.Them(cay.Goc,
                    new SinhVien("SV03", "Pham Thu Ha", 8.5));

                Console.WriteLine("\n BAI 2: CAY BST");
                Console.WriteLine("Danh sach sinh vien theo ma:");

                cay.Duyet(cay.Goc);

                Console.WriteLine("\nTim sinh vien SV03:");
                SinhVien sv = cay.Tim("SV03");

                if (sv != null)
                    Console.WriteLine(sv.MaSV + " - " + sv.HoTen + " - " + sv.DiemTB);
                else
                    Console.WriteLine("Khong tim thay sinh vien!");
            }
        }
