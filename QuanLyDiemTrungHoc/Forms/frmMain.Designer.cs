namespace QuanLyDiemTrungHoc.Forms
{
    partial class frmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            mnuHeThong = new ToolStripMenuItem();
            menuDangNhap = new ToolStripMenuItem();
            mnuDangXuat = new ToolStripMenuItem();
            menuDoiMatKhau = new ToolStripMenuItem();
            mnuThoat = new ToolStripMenuItem();
            mnuQuanLy = new ToolStripMenuItem();
            mnuToChucTruongHoc = new ToolStripMenuItem();
            menuNamHoc = new ToolStripMenuItem();
            menuKhoi = new ToolStripMenuItem();
            mnuLop = new ToolStripMenuItem();
            menuMonHoc = new ToolStripMenuItem();
            menuLoaiDiem = new ToolStripMenuItem();
            mnuHoSoNhanSu = new ToolStripMenuItem();
            mnuGiaoVien = new ToolStripMenuItem();
            mnuHocSinh = new ToolStripMenuItem();
            mnuPhanCongCongTac = new ToolStripMenuItem();
            mnuPhanCong = new ToolStripMenuItem();
            mnuNghiepVu = new ToolStripMenuItem();
            mnuSoDiem = new ToolStripMenuItem();
            mnuKetQuaHocTap = new ToolStripMenuItem();
            mnuBaoCao = new ToolStripMenuItem();
            mnuThongKeDiemLop = new ToolStripMenuItem();
            mnuInPhieu = new ToolStripMenuItem();
            menuStrip1 = new MenuStrip();
            statusStrip1 = new StatusStrip();
            lblNguoiDung = new ToolStripStatusLabel();
            lblQuyen = new ToolStripStatusLabel();
            lblSpring = new ToolStripStatusLabel();
            lblNamHoc = new ToolStripStatusLabel();
            lblThoiGian = new ToolStripStatusLabel();
            pnlContent = new Panel();
            timer1 = new System.Windows.Forms.Timer(components);
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // mnuHeThong
            // 
            mnuHeThong.DropDownItems.AddRange(new ToolStripItem[] { menuDangNhap, mnuDangXuat, menuDoiMatKhau, mnuThoat });
            mnuHeThong.Name = "mnuHeThong";
            mnuHeThong.Size = new Size(85, 24);
            mnuHeThong.Text = "Hệ thống";
            // 
            // menuDangNhap
            // 
            menuDangNhap.Name = "menuDangNhap";
            menuDangNhap.Size = new Size(181, 26);
            menuDangNhap.Text = "Đăng nhập";
            menuDangNhap.Click += menuDangNhap_Click;
            // 
            // mnuDangXuat
            // 
            mnuDangXuat.Name = "mnuDangXuat";
            mnuDangXuat.Size = new Size(181, 26);
            mnuDangXuat.Text = "Đăng xuất";
            mnuDangXuat.Click += mnuDangXuat_Click;
            // 
            // menuDoiMatKhau
            // 
            menuDoiMatKhau.Name = "menuDoiMatKhau";
            menuDoiMatKhau.Size = new Size(181, 26);
            menuDoiMatKhau.Text = "Đổi mật khẩu";
            menuDoiMatKhau.Click += menuDoiMatKhau_Click;
            // 
            // mnuThoat
            // 
            mnuThoat.Name = "mnuThoat";
            mnuThoat.Size = new Size(181, 26);
            mnuThoat.Text = "Thoát";
            mnuThoat.Click += mnuThoat_Click;
            // 
            // mnuQuanLy
            // 
            mnuQuanLy.DropDownItems.AddRange(new ToolStripItem[] { mnuToChucTruongHoc, mnuHoSoNhanSu, mnuPhanCongCongTac });
            mnuQuanLy.Name = "mnuQuanLy";
            mnuQuanLy.Size = new Size(73, 24);
            mnuQuanLy.Text = "Quản lý";
            // 
            // mnuToChucTruongHoc
            // 
            mnuToChucTruongHoc.DropDownItems.AddRange(new ToolStripItem[] { menuNamHoc, menuKhoi, mnuLop, menuMonHoc, menuLoaiDiem });
            mnuToChucTruongHoc.Name = "mnuToChucTruongHoc";
            mnuToChucTruongHoc.Size = new Size(222, 26);
            mnuToChucTruongHoc.Text = "Tổ chức trường học";
            // 
            // menuNamHoc
            // 
            menuNamHoc.Name = "menuNamHoc";
            menuNamHoc.Size = new Size(158, 26);
            menuNamHoc.Text = "Năm học";
            // 
            // menuKhoi
            // 
            menuKhoi.Name = "menuKhoi";
            menuKhoi.Size = new Size(158, 26);
            menuKhoi.Text = "Khối";
            // 
            // mnuLop
            // 
            mnuLop.Name = "mnuLop";
            mnuLop.Size = new Size(158, 26);
            mnuLop.Text = "Lớp";
            mnuLop.Click += mnuLop_Click;
            // 
            // menuMonHoc
            // 
            menuMonHoc.Name = "menuMonHoc";
            menuMonHoc.Size = new Size(158, 26);
            menuMonHoc.Text = "Môn Học";
            // 
            // menuLoaiDiem
            // 
            menuLoaiDiem.Name = "menuLoaiDiem";
            menuLoaiDiem.Size = new Size(158, 26);
            menuLoaiDiem.Text = "Loại điểm";
            // 
            // mnuHoSoNhanSu
            // 
            mnuHoSoNhanSu.DropDownItems.AddRange(new ToolStripItem[] { mnuGiaoVien, mnuHocSinh });
            mnuHoSoNhanSu.Name = "mnuHoSoNhanSu";
            mnuHoSoNhanSu.Size = new Size(222, 26);
            mnuHoSoNhanSu.Text = "Hồ sơ nhân sự";
            // 
            // mnuGiaoVien
            // 
            mnuGiaoVien.Name = "mnuGiaoVien";
            mnuGiaoVien.Size = new Size(154, 26);
            mnuGiaoVien.Text = "Giáo viên";
            mnuGiaoVien.Click += mnuGiaoVien_Click;
            // 
            // mnuHocSinh
            // 
            mnuHocSinh.Name = "mnuHocSinh";
            mnuHocSinh.Size = new Size(154, 26);
            mnuHocSinh.Text = "Học sinh";
            mnuHocSinh.Click += mnuHocSinh_Click;
            // 
            // mnuPhanCongCongTac
            // 
            mnuPhanCongCongTac.DropDownItems.AddRange(new ToolStripItem[] { mnuPhanCong });
            mnuPhanCongCongTac.Name = "mnuPhanCongCongTac";
            mnuPhanCongCongTac.Size = new Size(222, 26);
            mnuPhanCongCongTac.Text = "Phân công công tác";
            // 
            // mnuPhanCong
            // 
            mnuPhanCong.Name = "mnuPhanCong";
            mnuPhanCong.Size = new Size(231, 26);
            mnuPhanCong.Text = "Phân công giảng dạy";
            mnuPhanCong.Click += mnuPhanCong_Click;
            // 
            // mnuNghiepVu
            // 
            mnuNghiepVu.DropDownItems.AddRange(new ToolStripItem[] { mnuSoDiem, mnuKetQuaHocTap });
            mnuNghiepVu.Name = "mnuNghiepVu";
            mnuNghiepVu.Size = new Size(91, 24);
            mnuNghiepVu.Text = "Nghiệp vụ";
            // 
            // mnuSoDiem
            // 
            mnuSoDiem.Name = "mnuSoDiem";
            mnuSoDiem.Size = new Size(224, 26);
            mnuSoDiem.Text = "Sổ điểm";
            mnuSoDiem.Click += mnuSoDiem_Click;
            // 
            // mnuKetQuaHocTap
            // 
            mnuKetQuaHocTap.Name = "mnuKetQuaHocTap";
            mnuKetQuaHocTap.Size = new Size(224, 26);
            mnuKetQuaHocTap.Text = "Kết quả học tập";
            mnuKetQuaHocTap.Click += mnuKetQuaHocTap_Click;
            // 
            // mnuBaoCao
            // 
            mnuBaoCao.DropDownItems.AddRange(new ToolStripItem[] { mnuThongKeDiemLop, mnuInPhieu });
            mnuBaoCao.Name = "mnuBaoCao";
            mnuBaoCao.Size = new Size(152, 24);
            mnuBaoCao.Text = "Báo cáo - Thống kê";
            // 
            // mnuThongKeDiemLop
            // 
            mnuThongKeDiemLop.Name = "mnuThongKeDiemLop";
            mnuThongKeDiemLop.Size = new Size(217, 26);
            mnuThongKeDiemLop.Text = "Thống kê điểm lớp";
            // 
            // mnuInPhieu
            // 
            mnuInPhieu.Name = "mnuInPhieu";
            mnuInPhieu.Size = new Size(217, 26);
            mnuInPhieu.Text = "In phiếu liên lac";
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuHeThong, mnuQuanLy, mnuNghiepVu, mnuBaoCao });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(981, 28);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblNguoiDung, lblQuyen, lblSpring, lblNamHoc, lblThoiGian });
            statusStrip1.Location = new Point(0, 451);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(981, 26);
            statusStrip1.TabIndex = 2;
            statusStrip1.Text = "statusStrip1";
            // 
            // lblNguoiDung
            // 
            lblNguoiDung.Name = "lblNguoiDung";
            lblNguoiDung.Size = new Size(89, 20);
            lblNguoiDung.Text = "Người dùng";
            // 
            // lblQuyen
            // 
            lblQuyen.Name = "lblQuyen";
            lblQuyen.Size = new Size(79, 20);
            lblQuyen.Text = "Quyền hạn";
            // 
            // lblSpring
            // 
            lblSpring.Name = "lblSpring";
            lblSpring.Size = new Size(658, 20);
            lblSpring.Spring = true;
            // 
            // lblNamHoc
            // 
            lblNamHoc.Name = "lblNamHoc";
            lblNamHoc.Size = new Size(69, 20);
            lblNamHoc.Text = "Năm học";
            // 
            // lblThoiGian
            // 
            lblThoiGian.Name = "lblThoiGian";
            lblThoiGian.Size = new Size(71, 20);
            lblThoiGian.Text = "Thời gian";
            // 
            // pnlContent
            // 
            pnlContent.BorderStyle = BorderStyle.FixedSingle;
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 28);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(981, 423);
            pnlContent.TabIndex = 3;
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Tick += timer1_Tick;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(981, 477);
            Controls.Add(pnlContent);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý điểm";
            WindowState = FormWindowState.Maximized;
            Load += frmMain_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStripMenuItem mnuHeThong;
        private ToolStripMenuItem menuDangNhap;
        private ToolStripMenuItem mnuDangXuat;
        private ToolStripMenuItem menuDoiMatKhau;
        private ToolStripMenuItem mnuThoat;
        private ToolStripMenuItem mnuQuanLy;
        private ToolStripMenuItem mnuToChucTruongHoc;
        private ToolStripMenuItem menuNamHoc;
        private ToolStripMenuItem menuKhoi;
        private ToolStripMenuItem mnuLop;
        private ToolStripMenuItem menuMonHoc;
        private ToolStripMenuItem menuLoaiDiem;
        private ToolStripMenuItem mnuHoSoNhanSu;
        private ToolStripMenuItem mnuGiaoVien;
        private ToolStripMenuItem mnuHocSinh;
        private ToolStripMenuItem mnuPhanCongCongTac;
        private ToolStripMenuItem mnuPhanCong;
        private ToolStripMenuItem mnuNghiepVu;
        private ToolStripMenuItem mnuSoDiem;
        private ToolStripMenuItem mnuKetQuaHocTap;
        private ToolStripMenuItem mnuBaoCao;
        private ToolStripMenuItem mnuThongKeDiemLop;
        private ToolStripMenuItem mnuInPhieu;
        private MenuStrip menuStrip1;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblNguoiDung;
        private ToolStripStatusLabel lblQuyen;
        private ToolStripStatusLabel lblSpring;
        private ToolStripStatusLabel lblNamHoc;
        private ToolStripStatusLabel lblThoiGian;
        private Panel pnlContent;
        private System.Windows.Forms.Timer timer1;
    }
}