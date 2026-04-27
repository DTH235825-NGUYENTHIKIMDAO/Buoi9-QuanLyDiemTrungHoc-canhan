CREATE DATABASE QLDTH;
GO

USE QLDTH;
GO

-- =====================
-- 1. NAM HOC
-- =====================
CREATE TABLE NamHoc (
    NamHocID INT IDENTITY(1,1) PRIMARY KEY,
    TenNamHoc NVARCHAR(50),
    TrangThai NVARCHAR(50)
);

-- =====================
-- 2. HOC KY
-- =====================
CREATE TABLE HocKy (
    HocKyID INT IDENTITY(1,1) PRIMARY KEY,
    TenHocKy NVARCHAR(50),
    NamHocID INT,
    FOREIGN KEY (NamHocID) REFERENCES NamHoc(NamHocID)
);

-- =====================
-- 3. KHOI
-- =====================
CREATE TABLE Khoi (
    KhoiID INT IDENTITY(1,1) PRIMARY KEY,
    TenKhoi NVARCHAR(50),
    GiaTri INT
);

-- =====================
-- 4. LOP
-- =====================
CREATE TABLE Lop (
    LopID INT IDENTITY(1,1) PRIMARY KEY,
    TenLop NVARCHAR(50),
    KhoiID INT,
    NamHocID INT,
    FOREIGN KEY (KhoiID) REFERENCES Khoi(KhoiID),
    FOREIGN KEY (NamHocID) REFERENCES NamHoc(NamHocID)
);

-- =====================
-- 5. MON HOC
-- =====================
CREATE TABLE MonHoc (
    MonHocID INT IDENTITY(1,1) PRIMARY KEY,
    TenMon NVARCHAR(100)
);

-- =====================
-- 6. GIAO VIEN
-- =====================
CREATE TABLE GiaoVien (
    GiaoVienID INT IDENTITY(1,1) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    SDT VARCHAR(20),
    Email VARCHAR(100),
    MonChuyenMonID INT NOT NULL,

    CONSTRAINT FK_GiaoVien_MonHoc
    FOREIGN KEY (MonChuyenMonID) REFERENCES MonHoc(MonHocID)
);
-- =====================
-- 7. PHAN CONG GIANG DAY
-- =====================
CREATE TABLE PhanCongGiangDay (
    PCGDID INT IDENTITY(1,1) PRIMARY KEY,
    GiaoVienID INT,
    LopID INT,
    MonHocID INT,
    HocKyID INT,
    FOREIGN KEY (GiaoVienID) REFERENCES GiaoVien(GiaoVienID),
    FOREIGN KEY (LopID) REFERENCES Lop(LopID),
    FOREIGN KEY (MonHocID) REFERENCES MonHoc(MonHocID),
    FOREIGN KEY (HocKyID) REFERENCES HocKy(HocKyID)
);

-- =====================
-- 8. HOC SINH
-- =====================
CREATE TABLE HocSinh (
    HocSinhID INT IDENTITY(1,1) PRIMARY KEY,
    HoTen NVARCHAR(100),
    NgaySinh DATE,
    GioiTinh NVARCHAR(10),
    DiaChi NVARCHAR(100),
    LopID INT,
    TrangThaiHoc NVARCHAR(50),
    FOREIGN KEY (LopID) REFERENCES Lop(LopID)
);

-- =====================
-- 9. LOAI DIEM
-- =====================
CREATE TABLE LoaiDiem (
    LoaiDiemID INT IDENTITY(1,1) PRIMARY KEY,
    TenLoaiDiem NVARCHAR(50),
    HeSo INT
);

-- =====================
-- 10. DIEM
-- =====================
CREATE TABLE Diem (
    DiemID INT IDENTITY(1,1) PRIMARY KEY,
    HocSinhID INT,
    MonHocID INT,
    LoaiDiemID INT,
    HocKyID INT,
    DiemSo FLOAT,
    NgayNhap DATE,
    FOREIGN KEY (HocSinhID) REFERENCES HocSinh(HocSinhID),
    FOREIGN KEY (MonHocID) REFERENCES MonHoc(MonHocID),
    FOREIGN KEY (LoaiDiemID) REFERENCES LoaiDiem(LoaiDiemID),
    FOREIGN KEY (HocKyID) REFERENCES HocKy(HocKyID)
);

-- =====================
-- 11. KET QUA REN LUYEN
-- =====================
CREATE TABLE KetQuaRenLuyen (
    KQRLID INT IDENTITY(1,1) PRIMARY KEY,
    HocSinhID INT,
    HocKyID INT,
    LoaiHanhKiem NVARCHAR(50),
    NhanXet NVARCHAR(255)
);

-- =====================
-- 12. PHAN QUYEN
-- =====================
CREATE TABLE PhanQuyen (
    QuyenID INT IDENTITY(1,1) PRIMARY KEY,
    TenQuyen NVARCHAR(50)
);

-- =====================
-- 13. DANG NHAP
-- =====================
CREATE TABLE DangNhap (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Username VARCHAR(50),
    Password VARCHAR(50),
    QuyenID INT,
    LienKetID INT,
    FOREIGN KEY (QuyenID) REFERENCES PhanQuyen(QuyenID)
);

-- =====================
-- 14. NHAT KY
-- =====================
CREATE TABLE NhatKy (
    NhatKyID INT IDENTITY(1,1) PRIMARY KEY,
    NguoiDungID INT,
    HanhDong NVARCHAR(100),
    NoiDungChiTiet NVARCHAR(255)
);

INSERT INTO NamHoc (TenNamHoc, TrangThai)
VALUES 
(N'2025-2026', N'Đang diễn ra'),
(N'2024-2025', N'Đã kết thúc'),
(N'2023-2024', N'Đã kết thúc');

INSERT INTO HocKy (TenHocKy, NamHocID)
VALUES 
(N'Học kỳ 1', 1),
(N'Học kỳ 2', 1);

INSERT INTO Khoi (TenKhoi, GiaTri)
VALUES 
(N'Khối 10','10'),
(N'Khối 11', '11'),
(N'Khối 12','12');

INSERT INTO Lop (TenLop, KhoiID, NamHocID)
VALUES 
(N'10A1', 1, 1),
(N'10A2', 1, 1),
(N'10A3', 1, 1),
(N'10A4', 1, 1),

(N'11A1', 2, 1),
(N'11A2', 2, 1),
(N'11A3', 2, 1),
(N'11A4', 2, 1),

(N'12A1', 3, 1),
(N'12A2', 3, 1),
(N'12A3', 3, 1),
(N'12A4', 3, 1);



INSERT INTO MonHoc (TenMon)
VALUES
(N'Toán'),
(N'Ngữ văn'),
(N'Tiếng Anh'),
(N'Lịch sử'),
(N'Địa lý'),
(N'Vật lý'),
(N'Hóa học'),
(N'Sinh học'),
(N'Giáo dục kinh tế và pháp luật'),
(N'Tin học'),
(N'Công nghệ'),
(N'Giáo dục thể chất'),
(N'Giáo dục quốc phòng và an ninh'),
(N'Hoạt động trải nghiệm, hướng nghiệp'),
(N'Nội dung giáo dục địa phương'); 

INSERT INTO GiaoVien (HoTen, SDT, Email, MonChuyenMonID)
VALUES
(N'Nguyễn Văn An', '0912345678', 'annguyen@gmail.com', 1),
(N'Trần Thị Văn', '0987654321', 'vantran@gmail.com', 2),
(N'Lê Anh Anh', '0398765432', 'anhle@gmail.com', 3),
(N'Phạm Văn Hòa', '0376543219', 'hoapham@gmail.com', 4),
(N'Nguyễn Hoàng Lý', '0356789123', 'lynguyen@gmail.com', 5),
(N'Nguyễn Phạm Anh Thư', '0334567891', 'thunguyen@gmail.com', 6),
(N'Trần Thị Kim Hoa', '0321678945', 'hoatran@gmail.com', 7),
(N'Lê Bình An', '0389123456', 'anle@gmail.com', 8),
(N'Phạm Hoàng Như Anh', '0367891234', 'anhpham@gmail.com', 9),
(N'Trần Trường An', '0345678912', 'antran@gmail.com', 10),
(N'Nguyễn Công Toàn', '0978123456', 'toannguyen@gmail.com', 11),
(N'Trần Thị Linh', '0967345128', 'linhtran@gmail.com', 12),
(N'Lê Quốc Trường', '0956234789', 'truongle@gmail.com', 13),
(N'Phạm Hoàng Quyên', '0945123678', 'quyenpham@gmail.com', 14),
(N'Trần Nguyễn Hoàng Phương', '0934567812', 'phuongtran@gmail.com', 15);

INSERT INTO PhanCongGiangDay (GiaoVienID, LopID, MonHocID, HocKyID) 
VALUES 

-- ===== KHỐI 10 =====5 9 11
-- 10A1
(1,1,1,1),(2,1,2,1),(3,1,3,1),(4,1,4,1),(6,1,6,1),
(7,1,7,1),(8,1,8,1),(10,1,10,1),(12,1,12,1),(13,1,13,1),
(14,1,14,1),(15,1,15,1),

-- 10A2
(1,2,1,1),(2,2,2,1),(3,2,3,1),(4,2,4,1),(6,2,6,1),
(7,2,7,1),(8,2,8,1),(10,2,10,1),(12,2,12,1),(13,2,13,1),
(14,2,14,1),(15,2,15,1),

-- 10A3

(1,3,1,1),(2,3,2,1),(3,3,3,1),(4,3,4,1),(6,3,6,1),
(7,3,7,1),(8,3,8,1),(10,3,10,1),(12,3,12,1),(13,3,13,1),
(14,3,14,1),(15,3,15,1),

-- 10A4

(1,4,1,1),(2,4,2,1),(3,4,3,1),(4,4,4,1),(5,4,5,1),
(7,4,7,1),(9,4,9,1),(11,4,11,1),(12,4,12,1),(13,4,13,1),
(14,4,14,1),(15,4,15,1),

-- ===== KHỐI 11 =====

-- 11A1 
(1,5,1,1),(2,5,2,1),(3,5,3,1),(4,5,4,1),(6,5,6,1),
(7,5,7,1),(8,5,8,1),(10,5,10,1),(12,5,12,1),(13,5,13,1),
(14,5,14,1),(15,5,15,1),

-- 11A2

(1,6,1,1),(2,6,2,1),(3,6,3,1),(4,6,4,1),(6,6,6,1),
(7,6,7,1),(8,6,8,1),(10,6,10,1),(12,6,12,1),(13,6,13,1),
(14,6,14,1),(15,6,15,1),

-- 11A3

(1,7,1,1),(2,7,2,1),(3,7,3,1),(4,7,4,1),(6,7,6,1),
(7,7,7,1),(8,7,8,1),(10,7,10,1),(12,7,12,1),(13,7,13,1),
(14,7,14,1),(15,7,15,1),

-- 11A4

(1,8,1,1),(2,8,2,1),(3,8,3,1),(4,8,4,1),(5,8,5,1),
(7,8,7,1),(9,8,9,1),(11,8,11,1),(12,8,12,1),(13,8,13,1),
(14,8,14,1),(15,8,15,1),

-- ===== KHỐI 12 =====
-- 12A1

(1,9,1,1),(2,9,2,1),(3,9,3,1),(4,9,4,1),(6,9,6,1),
(7,9,7,1),(8,9,8,1),(10,9,10,1),(12,9,12,1),(13,9,13,1),
(14,9,14,1),(15,9,15,1),

-- 12A2

(1,10,1,1),(2,10,2,1),(3,10,3,1),(4,10,4,1),(6,10,6,1),
(7,10,7,1),(8,10,8,1),(10,10,10,1),(12,10,12,1),(13,10,13,1),
(14,10,14,1),(15,10,15,1),
-- 12A3 

(1,11,1,1),(2,11,2,1),(3,11,3,1),(4,11,4,1),(6,11,6,1),
(7,11,7,1),(8,11,8,1),(10,11,10,1),(12,11,12,1),(13,11,13,1),
(14,11,14,1),(15,11,15,1),
-- 12A4 
(1,12,1,1),(2,12,2,1),(3,12,3,1),(4,12,4,1),(5,12,5,1),
(7,12,7,1),(9,12,9,1),(11,12,11,1),(12,12,12,1),(13,12,13,1),
(14,12,14,1),(15,12,15,1);


INSERT INTO HocSinh (HoTen, NgaySinh, GioiTinh, DiaChi, LopID, TrangThaiHoc)
VALUES
(N'Lê Minh Khang', '2008-05-10', N'Nam', N'An Giang', 1, N'Đang học'),
(N'Phạm Ngọc Anh', '2008-09-12', N'Nữ', N'An Giang', 1, N'Đang học'),

(N'Nguyễn Quốc anh','2008-01-11',N'Nam',N'An Giang',1,N'Đang học'),
(N'Nguyễn Thanh Phương','2008-04-02',N'Nữ',N'An Giang',1,N'Đang học'),
(N'Lê Anh Khoa','2008-01-23',N'Nam',N'An Giang',1,N'Đang học'),
(N'Nguyễn Hải Đường','2008-06-04',N'Nữ',N'An Giang',1,N'Đang học'),
(N'Đoàn Nhật Nam','2008-07-25',N'Nam',N'An Giang',1,N'Đang học'),

(N'Trần Kiều Liên','2008-02-01',N'Nữ',N'An Giang',1,N'Đang học'),
(N'Lê Gia Minh','2008-09-25',N'Nam',N'An Giang',1,N'Đang học'),
(N'Nguyễn Trần Mai Ngọc','2008-12-13',N'Nữ',N'An Giang',1,N'Đang học'),
(N'Trần Thanh Tùng','2008-02-04',N'Nam',N'An Giang',1,N'Đang học'),
(N'Phậm Lê Nguyệt Anh','2008-02-25',N'Nữ',N'An Giang',1,N'Đang học'),

(N'Trương Đức Duy','2008-10-01',N'Nam',N'An Giang',1,N'Đang học'),
(N'Lê Phương Oanh','2008-03-22',N'Nữ',N'An Giang',1,N'Đang học'),
(N'Huỳnh Hữu Đạt','2008-05-03',N'Nam',N'An Giang',1,N'Đang học'),
(N'Lê Thục Nghi','2008-02-04',N'Nữ',N'An Giang',1,N'Đang học'),
(N'Bùi Quang Khải','2008-11-25',N'Nam',N'An Giang',1,N'Đang học'),

(N'Võ Phạm Phương Vy','2008-04-11',N'Nữ',N'An Giang',1,N'Đang học'),
(N'Phạm Minh Hiếu','2008-05-22',N'Nam',N'An Giang',1,N'Đang học'),
(N'Đỗ Thanh Mai','2008-04-03',N'Nữ',N'An Giang',1,N'Đang học'),
(N'Phạm Lê Gia Hưng','2008-09-24',N'Nam',N'An Giang',1,N'Đang học'),
(N'Đặng Hoàng Lam','2008-04-15',N'Nữ',N'An Giang',1,N'Đang học'),

(N'Bùi Gia Khiêm','2008-05-28',N'Nam',N'An Giang',1,N'Đang học'),
(N'Nguyễn Hoàng Lam Anh','2008-12-02',N'Nữ',N'An Giang',1,N'Đang học'),
(N'Hoàng Trần Gia Bảo','2008-07-03',N'Nam',N'An Giang',1,N'Đang học'),
(N'Nguyễn Tô Ánh Duyên','2008-05-30',N'Nữ',N'An Giang',1,N'Đang học'),
(N'Huỳnh Anh Đức','2008-10-22',N'Nam',N'An Giang',1,N'Đang học'),

(N'Đỗ Thị Hoàng Yến','2008-01-24',N'Nữ',N'An Giang',1,N'Đang học'),
(N'Đỗ Hoàng Bảo Dũng','2008-10-18',N'Nam',N'An Giang',1,N'Đang học'),
(N'Trần Thị Nhã Hà','2008-08-03',N'Nữ',N'An Giang',1,N'Đang học'),
(N'Phạm Nhật Minh','2008-06-04',N'Nam',N'An Giang',1,N'Đang học'),
(N'Lê Thị Thanh Trúc','2008-09-05',N'Nữ',N'An Giang',1,N'Đang học'),


(N'Nguyễn Minh Khang','2009-07-12',N'Nam',N'An Giang',5,N'Đang học'),
(N'Trần Ngọc Anh','2009-03-25',N'Nữ',N'An Giang',5,N'Đang học'),
(N'Lê Hoàng Phúc','2009-11-03',N'Nam',N'An Giang',5,N'Đang học'),
(N'Phạm Thảo My','2009-01-18',N'Nữ',N'An Giang',5,N'Đang học'),
(N'Hoàng Gia Bảo','2009-09-07',N'Nam',N'An Giang',5,N'Đang học'),

(N'Đỗ Khánh Linh','2009-06-22',N'Nữ',N'An Giang',5,N'Đang học'),
(N'Nguyễn Quốc Anh','2009-12-14',N'Nam',N'An Giang',5,N'Đang học'),
(N'Trần Minh Thư','2009-02-09',N'Nữ',N'An Giang',5,N'Đang học'),
(N'Lê Thanh Tùng','2009-08-30',N'Nam',N'An Giang',5,N'Đang học'),
(N'Phạm Ngọc Hân','2009-04-11',N'Nữ',N'An Giang',5,N'Đang học'),

(N'Hoàng Minh Quân','2009-10-05',N'Nam',N'An Giang',5,N'Đang học'),
(N'Đỗ Mỹ Duyên','2009-05-19',N'Nữ',N'An Giang',5,N'Đang học'),
(N'Nguyễn Thành Đạt','2009-01-27',N'Nam',N'An Giang',5,N'Đang học'),
(N'Trần Bảo Ngọc','2009-07-08',N'Nữ',N'An Giang',5,N'Đang học'),
(N'Lê Quốc Bảo','2009-03-16',N'Nam',N'An Giang',5,N'Đang học'),

(N'Phạm Thu Trang','2009-11-21',N'Nữ',N'An Giang',5,N'Đang học'),
(N'Hoàng Văn Nam','2009-06-03',N'Nam',N'An Giang',5,N'Đang học'),
(N'Đỗ Phương Anh','2009-09-28',N'Nữ',N'An Giang',5,N'Đang học'),
(N'Nguyễn Trung Hiếu','2009-02-14',N'Nam',N'An Giang',5,N'Đang học'),
(N'Trần Ngọc Bích','2009-12-01',N'Nữ',N'An Giang',5,N'Đang học'),

(N'Lê Minh Tuấn','2009-08-17',N'Nam',N'An Giang',5,N'Đang học'),
(N'Phạm Quỳnh Như','2009-04-26',N'Nữ',N'An Giang',5,N'Đang học'),
(N'Hoàng Anh Tú','2009-10-12',N'Nam',N'An Giang',5,N'Đang học'),
(N'Đỗ Thị Hồng','2009-05-07',N'Nữ',N'An Giang',5,N'Đang học'),
(N'Nguyễn Văn Phúc','2009-01-09',N'Nam',N'An Giang',5,N'Đang học'),

(N'Trần Thị Mai','2009-07-23',N'Nữ',N'An Giang',5,N'Đang học'),
(N'Lê Quốc Khánh','2009-03-04',N'Nam',N'An Giang',5,N'Đang học'),
(N'Phạm Thanh Huyền','2009-11-29',N'Nữ',N'An Giang',5,N'Đang học'),
(N'Hoàng Đức Anh','2009-06-15',N'Nam',N'An Giang',5,N'Đang học'),
(N'Đỗ Ngọc Trâm','2009-08-02',N'Nữ',N'An Giang',5,N'Đang học'),


(N'Nguyễn Minh Khôi','2010-07-12',N'Nam',N'An Giang',10,N'Đang học'),
(N'Trần Ngọc Ánh','2010-03-25',N'Nữ',N'An Giang',10,N'Đang học'),
(N'Lê Hoàng Phúc Hưng','2010-11-03',N'Nam',N'An Giang',10,N'Đang học'),
(N'Phạm Thảo Mi','2010-01-18',N'Nữ',N'An Giang',10,N'Đang học'),
(N'Hoàng Quốc An','2010-09-07',N'Nam',N'An Giang',10,N'Đang học'),

(N'Đỗ Hoàng Khánh Linh','2010-06-22',N'Nữ',N'An Giang',10,N'Đang học'),
(N'Nguyễn Quốc Anh','2010-12-14',N'Nam',N'An Giang',10,N'Đang học'),
(N'Trần Ngọc Minh Thư','2010-02-09',N'Nữ',N'An Giang',10,N'Đang học'),
(N'Lê Phan Thanh Hiếu','2010-08-30',N'Nam',N'An Giang',10,N'Đang học'),
(N'Phạm Ngọc Gia Hân','2010-04-11',N'Nữ',N'An Giang',10,N'Đang học'),

(N'Trần Hoàng Gia Quân','2010-10-05',N'Nam',N'An Giang',10,N'Đang học'),
(N'Phạm Đỗ Mỹ Quyên','2010-05-19',N'Nữ',N'An Giang',10,N'Đang học'),
(N'Nguyễn Đăng Khoa','2010-01-27',N'Nam',N'An Giang',10,N'Đang học'),
(N'Trần Lê Bảo Ngọc','2010-07-08',N'Nữ',N'An Giang',10,N'Đang học'),
(N'Lê Duy Anh','2010-03-16',N'Nam',N'An Giang',10,N'Đang học'),

(N'Phạm Trần Thu Trang','2010-11-21',N'Nữ',N'An Giang',10,N'Đang học'),
(N'Đỗ Hoàng Nhật Nam','2010-06-03',N'Nam',N'An Giang',10,N'Đang học'),
(N'Đỗ Hoàng Phương Anh','2010-09-28',N'Nữ',N'An Giang',10,N'Đang học'),
(N'Phạm Lê Trung Hiếu','2010-02-14',N'Nam',N'An Giang',10,N'Đang học'),
(N'Trần Ngọc Bích tuyền','2010-12-01',N'Nữ',N'An Giang',10,N'Đang học'),

(N'Lê Minh Ngọc','2010-08-17',N'Nam',N'An Giang',10,N'Đang học'),
(N'Phạm Quỳnh Tố Như','2010-04-26',N'Nữ',N'An Giang',10,N'Đang học'),
(N'Nguyễn Hoàng Anh Tú','2010-10-12',N'Nam',N'An Giang',10,N'Đang học'),
(N'Đỗ Thị Hồng Ánh','2010-05-07',N'Nữ',N'An Giang',10,N'Đang học'),
(N'Nguyễn Văn Anh Phúc','2010-01-09',N'Nam',N'An Giang',10,N'Đang học'),

(N'Trần Thị Mai Ngọc','2010-07-23',N'Nữ',N'An Giang',10,N'Đang học'),
(N'Lê Huỳnh Quốc Khánh','2010-03-04',N'Nam',N'An Giang',10,N'Đang học'),
(N'Nguyễn Thị Thanh Huyền','2010-11-29',N'Nữ',N'An Giang',10,N'Đang học'),
(N'Đỗ Huỳnh Đức Anh','2010-06-15',N'Nam',N'An Giang',10,N'Đang học'),
(N'Huỳnh Ngọc Trâm','2010-08-02',N'Nữ',N'An Giang',10,N'Đang học');

INSERT INTO LoaiDiem (TenLoaiDiem, HeSo)
VALUES
(N'Miệng', 1),
(N'15 phút', 1),
(N'Giữa kỳ', 2),
(N'Cuối kỳ', 3);

INSERT INTO Diem (HocSinhID, MonHocID, LoaiDiemID, HocKyID, DiemSo, NgayNhap)
VALUES
-- Toán - học sinh 1
(1, 1, 1, 1, 9, GETDATE()),  -- miệng
(1, 1, 2, 1, 7, GETDATE()),  -- 15p
(1, 1, 3, 1, 8.5, GETDATE()),-- giữa kỳ
(1, 1, 4, 1, 7, GETDATE()),  -- cuối kỳ


-- Toán - học sinh 2
(2, 1, 1, 1, 7.5, GETDATE()),
(2, 1, 2, 1, 5, GETDATE()),
(2, 1, 3, 1, 8.5, GETDATE()),
(2, 1, 4, 1, 7, GETDATE()),



-- Toán
(3,1,1,1,8,GETDATE()),
(3,1,2,1,7.8,GETDATE()),
(3,1,3,1,7.5,GETDATE()),
(3,1,4,1,8,GETDATE()),

-- Văn
(2,2,1,1,9,GETDATE()),
(2,2,2,1,7.5,GETDATE()),
(2,2,3,1,6,GETDATE()),
(2,2,4,1,7.5,GETDATE()),

-- Lý
(2,6,1,1,8,GETDATE()),
(2,6,2,1,6.5,GETDATE()),
(2,6,3,1,8.5,GETDATE()),
(2,6,4,1,7,GETDATE());

INSERT INTO Ketquarenluyen (HocSinhID, HocKyID, LoaiHanhKiem, NhanXet)
VALUES
(1, 1, N'Tốt', N'Tốt, tích cực'),
(2, 1, N'Khá', N'Khá');

INSERT INTO PhanQuyen (TenQuyen)
VALUES (N'Admin'), (N'GiaoVien'), (N'HocSinh');

INSERT INTO DangNhap (Username, Password, QuyenID, LienKetID)
VALUES
('admin', '123456', 1, NULL),
('gv1', '123456', 2, 1),
('hs1', '123456', 3, 1);

INSERT INTO Nhatky (NguoiDungID, HanhDong, NoiDungChiTiet)
VALUES
(1,N'Thêm học sinh',N'Thêm Lê Minh Khang'),
(2,N'Nhập điểm',N'Nhập điểm Toán HK1');

SELECT * FROM NamHoc
SELECT * FROM HocKy
SELECT * FROM Khoi
SELECT * FROM Lop

SELECT * FROM HocSinh
SELECT * FROM MonHoc
SELECT * FROM LoaiDiem
SELECT * FROM Diem

SELECT * FROM PhanCongGiangDay
SELECT * FROM GiaoVien
SELECT * FROM Ketquarenluyen



SELECT DB_NAME();
GO

DELETE FROM Diem;
DELETE FROM PhanCongGiangDay;
DELETE FROM HocSinh;
DELETE FROM GiaoVien;
DELETE FROM Lop;
DELETE FROM MonHoc;
DELETE FROM HocKy;
DELETE FROM NamHoc;
DELETE FROM Khoi;

DBCC CHECKIDENT ('Diem', RESEED, 0);
DBCC CHECKIDENT ('PhanCongGiangDay', RESEED, 0);
DBCC CHECKIDENT ('HocSinh', RESEED, 0);
DBCC CHECKIDENT ('GiaoVien', RESEED, 0);
DBCC CHECKIDENT ('Lop', RESEED, 0);
DBCC CHECKIDENT ('MonHoc', RESEED, 0);
DBCC CHECKIDENT ('HocKy', RESEED, 0);
DBCC CHECKIDENT ('NamHoc', RESEED, 0);
DBCC CHECKIDENT ('Khoi', RESEED, 0);

USE master;
GO

ALTER DATABASE QLDTH SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
GO

DROP DATABASE QLDTH;
GO
SELECT name FROM sys.databases;

USE master
DROP DATABASE QLDTH


 ALTER TABLE GiaoVien
DROP CONSTRAINT FK_GiaoVien_MonHoc;

DROP TABLE GiaoVien;

DROP TABLE IF EXISTS PhanCongGiangDay;
DROP TABLE IF EXISTS Diem;
DROP TABLE IF EXISTS KetQuaRenLuyen;
DROP TABLE IF EXISTS DangNhap;
DROP TABLE IF EXISTS NhatKy;
DROP TABLE IF EXISTS HocSinh;
DROP TABLE IF EXISTS GiaoVien;
DROP TABLE IF EXISTS Lop;
DROP TABLE IF EXISTS MonHoc;
DROP TABLE IF EXISTS LoaiDiem;
DROP TABLE IF EXISTS HocKy;
DROP TABLE IF EXISTS NamHoc;
DROP TABLE IF EXISTS Khoi;
DROP TABLE IF EXISTS PhanQuyen;