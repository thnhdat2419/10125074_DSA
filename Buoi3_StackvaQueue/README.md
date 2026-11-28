
# BUỔI 03: STACK VÀ QUEUE

## 1. GIỚI THIỆU

Buổi 03 gồm 6 bài tập về cấu trúc dữ liệu Stack và Queue, được viết bằng ngôn ngữ lập trình C#.

Danh sách bài tập:

- Bài 1: Kiểm tra dấu ngoặc trong biểu thức.
- Bài 2: Mô phỏng lịch sử trình duyệt web.
- Bài 3: Mô phỏng Function Call Stack.
- Bài 4: Mô phỏng hệ thống in ấn.
- Bài 5: Mô phỏng đường truyền dữ liệu mạng.
- Bài 6: Quản lý hàng đợi khách hàng.

---

## 2. KẾT QUẢ CHẠY CHƯƠNG TRÌNH

### BÀI 1: KIỂM TRA DẤU NGO
```text
Nhap bieu thuc: (a + b) * [c - d]
Bieu thuc hop le
```

### BÀI 2: LỊCH SỬ TRÌNH DUYỆT WEB
```text
Nhap trang web ban dau: google.com
Trang hien tai: google.com
Chon: 1
Nhap dia chi trang web: facebook.com
Da truy cap: facebook.com

Trang hien tai: facebook.com
Chon: 1
Nhap dia chi trang web: youtube.com
Da truy cap: youtube.com

Trang hien tai: youtube.com
Chon: 2
Da quay lai: facebook.com

Trang hien tai: facebook.com
Chon: 3
Da tien toi: youtube.com

Trang hien tai: youtube.com
Chon: 0
```

### BÀI 3: MÔ PHỎNG FUNCTION CALL STACK
```text
Chon: 1
Nhap ten ham: Main()
Da goi ham: Main()

Chon: 1
Nhap ten ham: TinhTong()
Da goi ham: TinhTong()

Chon: 1
Nhap ten ham: KiemTraSo()
Da goi ham: KiemTraSo()

Chon: 3
Call Stack:
KiemTraSo()
TinhTong()
Main()

Chon: 2
Ket thuc ham: KiemTraSo()

Chon: 3
Call Stack:
TinhTong()
Main()

Chon: 0
```

### BÀI 4: MÔ PHỎNG HỆ THỐNG IN ẤN
```text
So tai lieu dang cho: 0

Chon: 1
Nhap ten tai lieu: BaoCao.pdf
Da them tai lieu

Chon: 1
Nhap ten tai lieu: DeThi.docx
Da them tai lieu

Chon: 1
Nhap ten tai lieu: AnhThe.png
Da them tai lieu

Chon: 3
BaoCao.pdf
DeThi.docx
AnhThe.png

Chon: 2
Dang in: BaoCao.pdf

Chon: 3
DeThi.docx
AnhThe.png

Chon: 0
```

### BÀI 5: MÔ PHỎNG ĐƯỜNG TRUYỀN DỮ LIỆU MẠNG
```text
Danh sach goi tin:
Packet_01
Packet_02
Packet_03

Bat dau xu ly goi tin:
Da xu ly: Packet_01
Da xu ly: Packet_02
Da xu ly: Packet_03
```

### BÀI 6: QUẢN LÝ HÀNG ĐỢI KHÁCH HÀNG
```text
Chon: 1
Nhap ho ten: Nguyen Van An
Nhap dich vu: Mo the
Da them khach hang vao hang doi

Chon: 1
Nhap ho ten: Tran Thi Binh
Nhap dich vu: Gui tiet kiem
Da them khach hang vao hang doi

Chon: 1
Nhap ho ten: Le Hoang Cuong
Nhap dich vu: Chuyen tien
Da them khach hang vao hang doi

Chon: 3
So thu tu: 1
Ho ten: Nguyen Van An
Dich vu: Mo the
Thoi gian den: [gio he thong]
----------------------

So thu tu: 2
Ho ten: Tran Thi Binh
Dich vu: Gui tiet kiem
Thoi gian den: [gio he thong]
----------------------

So thu tu: 3
Ho ten: Le Hoang Cuong
Dich vu: Chuyen tien
Thoi gian den: [gio he thong]
----------------------

Chon: 2
Moi khach hang so 1 vao quay
Ho ten: Nguyen Van An
Dich vu: Mo the

Chon: 3
So thu tu: 2
Ho ten: Tran Thi Binh
Dich vu: Gui tiet kiem
----------------------

So thu tu: 3
Ho ten: Le Hoang Cuong
Dich vu: Chuyen tien
----------------------

