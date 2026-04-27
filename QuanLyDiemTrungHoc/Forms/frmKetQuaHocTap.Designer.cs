namespace QuanLyDiemTrungHoc.Forms
{
    partial class frmKetQuaHocTap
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
            cboHocSinh = new ComboBox();
            cboLop = new ComboBox();
            cboKhoi = new ComboBox();
            cboNamHoc = new ComboBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            lblTieuDeChinh = new Label();
            lblHocKy = new Label();
            lblKhoi = new Label();
            lblLop = new Label();
            lblHoTen = new Label();
            dgvKetQua = new DataGridView();
            STT = new DataGridViewTextBoxColumn();
            TenMon = new DataGridViewTextBoxColumn();
            TX1 = new DataGridViewTextBoxColumn();
            TX2 = new DataGridViewTextBoxColumn();
            GK = new DataGridViewTextBoxColumn();
            CK = new DataGridViewTextBoxColumn();
            Tbm = new DataGridViewTextBoxColumn();
            panel1 = new Panel();
            btnThoat = new Button();
            btnInPhieu = new Button();
            btnXuatExcel = new Button();
            txtNhanXet = new TextBox();
            lblHanhKiem = new Label();
            lblDiemTBHK = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            pnlFilterAdmin = new Panel();
            cboHocKy = new ComboBox();
            lblNamHoc = new Label();
            pnlReportHost = new Panel();
            ((System.ComponentModel.ISupportInitialize)dgvKetQua).BeginInit();
            panel1.SuspendLayout();
            pnlFilterAdmin.SuspendLayout();
            SuspendLayout();
            // 
            // cboHocSinh
            // 
            cboHocSinh.Font = new Font("Times New Roman", 10.2F);
            cboHocSinh.FormattingEnabled = true;
            cboHocSinh.Location = new Point(843, 27);
            cboHocSinh.Name = "cboHocSinh";
            cboHocSinh.Size = new Size(151, 27);
            cboHocSinh.TabIndex = 10;
            cboHocSinh.SelectedIndexChanged += cboHocSinh_SelectedIndexChanged;
            // 
            // cboLop
            // 
            cboLop.Font = new Font("Times New Roman", 10.2F);
            cboLop.FormattingEnabled = true;
            cboLop.Location = new Point(622, 22);
            cboLop.Name = "cboLop";
            cboLop.Size = new Size(107, 27);
            cboLop.TabIndex = 9;
            cboLop.SelectedIndexChanged += cboLop_SelectedIndexChanged;
            // 
            // cboKhoi
            // 
            cboKhoi.Font = new Font("Times New Roman", 10.2F);
            cboKhoi.FormattingEnabled = true;
            cboKhoi.Location = new Point(421, 27);
            cboKhoi.Name = "cboKhoi";
            cboKhoi.Size = new Size(86, 27);
            cboKhoi.TabIndex = 8;
            cboKhoi.SelectedIndexChanged += cboKhoi_SelectedIndexChanged;
            // 
            // cboNamHoc
            // 
            cboNamHoc.Font = new Font("Times New Roman", 10.2F);
            cboNamHoc.FormattingEnabled = true;
            cboNamHoc.Location = new Point(82, 27);
            cboNamHoc.Name = "cboNamHoc";
            cboNamHoc.Size = new Size(88, 27);
            cboNamHoc.TabIndex = 6;
            cboNamHoc.SelectedIndexChanged += cboNamHoc_SelectedIndexChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 10.2F);
            label6.Location = new Point(750, 30);
            label6.Name = "label6";
            label6.Size = new Size(75, 19);
            label6.TabIndex = 5;
            label6.Text = "Học sinh:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 10.2F);
            label5.Location = new Point(562, 30);
            label5.Name = "label5";
            label5.Size = new Size(41, 19);
            label5.TabIndex = 4;
            label5.Text = "Lớp:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 10.2F);
            label4.Location = new Point(348, 30);
            label4.Name = "label4";
            label4.Size = new Size(48, 19);
            label4.TabIndex = 3;
            label4.Text = "Khối:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 10.2F);
            label3.Location = new Point(167, 30);
            label3.Name = "label3";
            label3.Size = new Size(63, 19);
            label3.TabIndex = 2;
            label3.Text = "Học kỳ:";
            // 
            // lblTieuDeChinh
            // 
            lblTieuDeChinh.AutoSize = true;
            lblTieuDeChinh.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDeChinh.Location = new Point(382, 9);
            lblTieuDeChinh.Name = "lblTieuDeChinh";
            lblTieuDeChinh.Size = new Size(193, 23);
            lblTieuDeChinh.TabIndex = 0;
            lblTieuDeChinh.Text = "KẾT QUẢ HỌC TẬP";
            // 
            // lblHocKy
            // 
            lblHocKy.AutoSize = true;
            lblHocKy.Font = new Font("Times New Roman", 10.2F);
            lblHocKy.Location = new Point(706, 143);
            lblHocKy.Name = "lblHocKy";
            lblHocKy.Size = new Size(60, 19);
            lblHocKy.TabIndex = 14;
            lblHocKy.Text = "label10";
            // 
            // lblKhoi
            // 
            lblKhoi.AutoSize = true;
            lblKhoi.Font = new Font("Times New Roman", 10.2F);
            lblKhoi.Location = new Point(499, 143);
            lblKhoi.Name = "lblKhoi";
            lblKhoi.Size = new Size(51, 19);
            lblKhoi.TabIndex = 13;
            lblKhoi.Text = "label9";
            // 
            // lblLop
            // 
            lblLop.AutoSize = true;
            lblLop.Font = new Font("Times New Roman", 10.2F);
            lblLop.Location = new Point(273, 143);
            lblLop.Name = "lblLop";
            lblLop.Size = new Size(51, 19);
            lblLop.TabIndex = 12;
            lblLop.Text = "label8";
            // 
            // lblHoTen
            // 
            lblHoTen.AutoSize = true;
            lblHoTen.Font = new Font("Times New Roman", 10.2F);
            lblHoTen.Location = new Point(12, 143);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(51, 19);
            lblHoTen.TabIndex = 11;
            lblHoTen.Text = "label7";
            // 
            // dgvKetQua
            // 
            dgvKetQua.AllowUserToAddRows = false;
            dgvKetQua.AllowUserToDeleteRows = false;
            dgvKetQua.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvKetQua.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKetQua.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKetQua.Columns.AddRange(new DataGridViewColumn[] { STT, TenMon, TX1, TX2, GK, CK, Tbm });
            dgvKetQua.Location = new Point(0, 181);
            dgvKetQua.MultiSelect = false;
            dgvKetQua.Name = "dgvKetQua";
            dgvKetQua.RowHeadersWidth = 51;
            dgvKetQua.Size = new Size(1004, 201);
            dgvKetQua.TabIndex = 1;
            dgvKetQua.CellFormatting += dgvKetQua_CellFormatting;
            // 
            // STT
            // 
            STT.DataPropertyName = "STT";
            STT.HeaderText = "STT";
            STT.MinimumWidth = 6;
            STT.Name = "STT";
            // 
            // TenMon
            // 
            TenMon.DataPropertyName = "TenMon";
            TenMon.HeaderText = "Tên môn học";
            TenMon.MinimumWidth = 6;
            TenMon.Name = "TenMon";
            // 
            // TX1
            // 
            TX1.DataPropertyName = "TX1";
            TX1.HeaderText = "TX1";
            TX1.MinimumWidth = 6;
            TX1.Name = "TX1";
            // 
            // TX2
            // 
            TX2.DataPropertyName = "TX2";
            TX2.HeaderText = "TX2";
            TX2.MinimumWidth = 6;
            TX2.Name = "TX2";
            // 
            // GK
            // 
            GK.DataPropertyName = "GK";
            GK.HeaderText = "GK";
            GK.MinimumWidth = 6;
            GK.Name = "GK";
            // 
            // CK
            // 
            CK.DataPropertyName = "CK";
            CK.HeaderText = "CK";
            CK.MinimumWidth = 6;
            CK.Name = "CK";
            // 
            // Tbm
            // 
            Tbm.DataPropertyName = "Tbm";
            Tbm.HeaderText = "Tbm";
            Tbm.MinimumWidth = 6;
            Tbm.Name = "Tbm";
            // 
            // panel1
            // 
            panel1.Controls.Add(btnThoat);
            panel1.Controls.Add(btnInPhieu);
            panel1.Controls.Add(btnXuatExcel);
            panel1.Controls.Add(txtNhanXet);
            panel1.Controls.Add(lblHanhKiem);
            panel1.Controls.Add(lblDiemTBHK);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label7);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 388);
            panel1.Name = "panel1";
            panel1.Size = new Size(1006, 89);
            panel1.TabIndex = 15;
            // 
            // btnThoat
            // 
            btnThoat.BackColor = SystemColors.ControlLight;
            btnThoat.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnThoat.Location = new Point(772, 12);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(94, 29);
            btnThoat.TabIndex = 8;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = false;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnInPhieu
            // 
            btnInPhieu.BackColor = SystemColors.ControlLight;
            btnInPhieu.Font = new Font("Times New Roman", 10.2F);
            btnInPhieu.Location = new Point(885, 51);
            btnInPhieu.Name = "btnInPhieu";
            btnInPhieu.Size = new Size(94, 29);
            btnInPhieu.TabIndex = 7;
            btnInPhieu.Text = "In phiếu";
            btnInPhieu.UseVisualStyleBackColor = false;
            btnInPhieu.Click += btnInPhieu_Click;
            // 
            // btnXuatExcel
            // 
            btnXuatExcel.BackColor = SystemColors.ControlLight;
            btnXuatExcel.Font = new Font("Times New Roman", 10.2F);
            btnXuatExcel.Location = new Point(885, 12);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Size = new Size(94, 29);
            btnXuatExcel.TabIndex = 6;
            btnXuatExcel.Text = "Xuất...";
            btnXuatExcel.UseVisualStyleBackColor = false;
            btnXuatExcel.Click += btnXuatExcel_Click;
            // 
            // txtNhanXet
            // 
            txtNhanXet.Font = new Font("Times New Roman", 10.2F);
            txtNhanXet.Location = new Point(382, 12);
            txtNhanXet.Name = "txtNhanXet";
            txtNhanXet.Size = new Size(125, 27);
            txtNhanXet.TabIndex = 5;
            // 
            // lblHanhKiem
            // 
            lblHanhKiem.AutoSize = true;
            lblHanhKiem.Font = new Font("Times New Roman", 10.2F);
            lblHanhKiem.Location = new Point(108, 55);
            lblHanhKiem.Name = "lblHanhKiem";
            lblHanhKiem.Size = new Size(59, 19);
            lblHanhKiem.TabIndex = 4;
            lblHanhKiem.Text = "label11";
            // 
            // lblDiemTBHK
            // 
            lblDiemTBHK.AutoSize = true;
            lblDiemTBHK.Font = new Font("Times New Roman", 10.2F);
            lblDiemTBHK.Location = new Point(184, 12);
            lblDiemTBHK.Name = "lblDiemTBHK";
            lblDiemTBHK.Size = new Size(60, 19);
            lblDiemTBHK.TabIndex = 3;
            lblDiemTBHK.Text = "label10";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Times New Roman", 10.2F);
            label9.Location = new Point(292, 16);
            label9.Name = "label9";
            label9.Size = new Size(74, 19);
            label9.TabIndex = 2;
            label9.Text = "Nhận xét:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Times New Roman", 10.2F);
            label8.Location = new Point(12, 55);
            label8.Name = "label8";
            label8.Size = new Size(87, 19);
            label8.TabIndex = 1;
            label8.Text = "Hạnh kiểm:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 10.2F);
            label7.Location = new Point(12, 12);
            label7.Name = "label7";
            label7.Size = new Size(158, 19);
            label7.TabIndex = 0;
            label7.Text = "Điểm trung bình môn:";
            // 
            // pnlFilterAdmin
            // 
            pnlFilterAdmin.Controls.Add(cboHocKy);
            pnlFilterAdmin.Controls.Add(lblNamHoc);
            pnlFilterAdmin.Controls.Add(cboHocSinh);
            pnlFilterAdmin.Controls.Add(cboNamHoc);
            pnlFilterAdmin.Controls.Add(label6);
            pnlFilterAdmin.Controls.Add(cboLop);
            pnlFilterAdmin.Controls.Add(label5);
            pnlFilterAdmin.Controls.Add(cboKhoi);
            pnlFilterAdmin.Controls.Add(label4);
            pnlFilterAdmin.Controls.Add(label3);
            pnlFilterAdmin.Location = new Point(0, 36);
            pnlFilterAdmin.Name = "pnlFilterAdmin";
            pnlFilterAdmin.Size = new Size(1006, 74);
            pnlFilterAdmin.TabIndex = 16;
            // 
            // cboHocKy
            // 
            cboHocKy.FormattingEnabled = true;
            cboHocKy.Location = new Point(236, 26);
            cboHocKy.Name = "cboHocKy";
            cboHocKy.Size = new Size(68, 28);
            cboHocKy.TabIndex = 12;
            // 
            // lblNamHoc
            // 
            lblNamHoc.AutoSize = true;
            lblNamHoc.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNamHoc.Location = new Point(3, 30);
            lblNamHoc.Name = "lblNamHoc";
            lblNamHoc.Size = new Size(75, 19);
            lblNamHoc.TabIndex = 11;
            lblNamHoc.Text = "Năm học:";
            // 
            // pnlReportHost
            // 
            pnlReportHost.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlReportHost.Location = new Point(1, 181);
            pnlReportHost.Name = "pnlReportHost";
            pnlReportHost.Size = new Size(1003, 201);
            pnlReportHost.TabIndex = 17;
            pnlReportHost.Visible = false;
            // 
            // frmKetQuaHocTap
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1006, 477);
            Controls.Add(pnlReportHost);
            Controls.Add(pnlFilterAdmin);
            Controls.Add(panel1);
            Controls.Add(lblHocKy);
            Controls.Add(lblHoTen);
            Controls.Add(lblKhoi);
            Controls.Add(dgvKetQua);
            Controls.Add(lblLop);
            Controls.Add(lblTieuDeChinh);
            Name = "frmKetQuaHocTap";
            Text = "Kết Quả Học Tập";
            Load += frmKetQuaHocTap_Load;
            ((System.ComponentModel.ISupportInitialize)dgvKetQua).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            pnlFilterAdmin.ResumeLayout(false);
            pnlFilterAdmin.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblTieuDeChinh;
        private ComboBox cboHocSinh;
        private ComboBox cboLop;
        private ComboBox cboKhoi;
        private ComboBox cboNamHoc;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label lblHocKy;
        private Label lblKhoi;
        private Label lblLop;
        private Label lblHoTen;
        private DataGridView dgvKetQua;
        private Panel panel1;
        private Button btnInPhieu;
        private Button btnXuatExcel;
        private TextBox txtNhanXet;
        private Label lblHanhKiem;
        private Label lblDiemTBHK;
        private Label label9;
        private Label label8;
        private Label label7;
        private DataGridViewTextBoxColumn STT;
        private DataGridViewTextBoxColumn TenMon;
        private DataGridViewTextBoxColumn TX1;
        private DataGridViewTextBoxColumn TX2;
        private DataGridViewTextBoxColumn GK;
        private DataGridViewTextBoxColumn CK;
        private DataGridViewTextBoxColumn Tbm;
        private Panel pnlFilterAdmin;
        private Label lblNamHoc;
        private ComboBox cboHocKy;
        private Button btnThoat;
        private Panel pnlReportHost;
    }
}