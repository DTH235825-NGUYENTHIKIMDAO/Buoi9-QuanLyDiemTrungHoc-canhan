namespace QuanLyDiemTrungHoc.Forms
{
    partial class frmSoDiem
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            panel1 = new Panel();
            lblGiaoVien = new Label();
            label5 = new Label();
            btnLoad = new Button();
            cboMonHoc = new ComboBox();
            cboLop = new ComboBox();
            cboHocKy = new ComboBox();
            cboNamHoc = new ComboBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            dgvNhapDiem = new DataGridView();
            HocSinhID = new DataGridViewTextBoxColumn();
            STT = new DataGridViewTextBoxColumn();
            HoTen = new DataGridViewTextBoxColumn();
            Mieng = new DataGridViewTextBoxColumn();
            Diem15p = new DataGridViewTextBoxColumn();
            GiuaKy = new DataGridViewTextBoxColumn();
            CuoiKy = new DataGridViewTextBoxColumn();
            DiemTB = new DataGridViewTextBoxColumn();
            NgayNhap = new DataGridViewTextBoxColumn();
            btnLuu = new Button();
            btnNhap = new Button();
            btnXuat = new Button();
            btnIn = new Button();
            chkChoPhepSua = new CheckBox();
            btnThoat = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhapDiem).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(lblGiaoVien);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(btnLoad);
            panel1.Controls.Add(cboMonHoc);
            panel1.Controls.Add(cboLop);
            panel1.Controls.Add(cboHocKy);
            panel1.Controls.Add(cboNamHoc);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1006, 119);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // lblGiaoVien
            // 
            lblGiaoVien.AutoSize = true;
            lblGiaoVien.Font = new Font("Times New Roman", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGiaoVien.Location = new Point(165, 81);
            lblGiaoVien.Name = "lblGiaoVien";
            lblGiaoVien.Size = new Size(0, 19);
            lblGiaoVien.TabIndex = 10;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(10, 82);
            label5.Name = "label5";
            label5.Size = new Size(146, 19);
            label5.TabIndex = 9;
            label5.Text = "Giáo viên giảng dạy:";
            // 
            // btnLoad
            // 
            btnLoad.BackColor = SystemColors.ControlLight;
            btnLoad.Font = new Font("Times New Roman", 10.2F);
            btnLoad.Location = new Point(901, 20);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(94, 38);
            btnLoad.TabIndex = 8;
            btnLoad.Text = "Load";
            btnLoad.UseVisualStyleBackColor = false;
            btnLoad.Click += btnLoad_Click;
            // 
            // cboMonHoc
            // 
            cboMonHoc.Font = new Font("Times New Roman", 10.2F);
            cboMonHoc.FormattingEnabled = true;
            cboMonHoc.Location = new Point(702, 26);
            cboMonHoc.Name = "cboMonHoc";
            cboMonHoc.Size = new Size(151, 27);
            cboMonHoc.TabIndex = 7;
            cboMonHoc.SelectedIndexChanged += cboMonHoc_SelectedIndexChanged;
            // 
            // cboLop
            // 
            cboLop.Font = new Font("Times New Roman", 10.2F);
            cboLop.FormattingEnabled = true;
            cboLop.Location = new Point(491, 26);
            cboLop.Name = "cboLop";
            cboLop.Size = new Size(92, 27);
            cboLop.TabIndex = 6;
            cboLop.SelectedIndexChanged += cboLop_SelectedIndexChanged;
            // 
            // cboHocKy
            // 
            cboHocKy.Font = new Font("Times New Roman", 10.2F);
            cboHocKy.FormattingEnabled = true;
            cboHocKy.Location = new Point(290, 27);
            cboHocKy.Name = "cboHocKy";
            cboHocKy.Size = new Size(104, 27);
            cboHocKy.TabIndex = 5;
            cboHocKy.SelectedIndexChanged += cboHocKy_SelectedIndexChanged;
            // 
            // cboNamHoc
            // 
            cboNamHoc.Font = new Font("Times New Roman", 10.2F);
            cboNamHoc.FormattingEnabled = true;
            cboNamHoc.Location = new Point(91, 26);
            cboNamHoc.Name = "cboNamHoc";
            cboNamHoc.Size = new Size(103, 27);
            cboNamHoc.TabIndex = 4;
            cboNamHoc.SelectedIndexChanged += cboNamHoc_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 10.2F);
            label4.Location = new Point(609, 29);
            label4.Name = "label4";
            label4.Size = new Size(75, 19);
            label4.TabIndex = 3;
            label4.Text = "Môn học:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 10.2F);
            label3.Location = new Point(432, 29);
            label3.Name = "label3";
            label3.Size = new Size(41, 19);
            label3.TabIndex = 2;
            label3.Text = "Lớp:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 10.2F);
            label2.Location = new Point(214, 29);
            label2.Name = "label2";
            label2.Size = new Size(63, 19);
            label2.TabIndex = 1;
            label2.Text = "Học kỳ:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 10.2F);
            label1.Location = new Point(10, 30);
            label1.Name = "label1";
            label1.Size = new Size(75, 19);
            label1.TabIndex = 0;
            label1.Text = "Năm học:";
            // 
            // dgvNhapDiem
            // 
            dgvNhapDiem.AllowUserToAddRows = false;
            dgvNhapDiem.AllowUserToDeleteRows = false;
            dgvNhapDiem.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvNhapDiem.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNhapDiem.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNhapDiem.Columns.AddRange(new DataGridViewColumn[] { HocSinhID, STT, HoTen, Mieng, Diem15p, GiuaKy, CuoiKy, DiemTB, NgayNhap });
            dgvNhapDiem.Location = new Point(1, 125);
            dgvNhapDiem.MultiSelect = false;
            dgvNhapDiem.Name = "dgvNhapDiem";
            dgvNhapDiem.RowHeadersWidth = 51;
            dgvNhapDiem.Size = new Size(1005, 284);
            dgvNhapDiem.TabIndex = 1;
            dgvNhapDiem.CellBeginEdit += dgvNhapDiem_CellBeginEdit;
            dgvNhapDiem.CellFormatting += dgvNhapDiem_CellFormatting;
            dgvNhapDiem.CellParsing += dgvNhapDiem_CellParsing;
            dgvNhapDiem.CellValueChanged += dgvNhapDiem_CellValueChanged;
            dgvNhapDiem.DataError += dgvNhapDiem_DataError;
            // 
            // HocSinhID
            // 
            HocSinhID.DataPropertyName = "HocSinhID";
            HocSinhID.HeaderText = "MãHS";
            HocSinhID.MinimumWidth = 6;
            HocSinhID.Name = "HocSinhID";
            HocSinhID.Visible = false;
            // 
            // STT
            // 
            STT.DataPropertyName = "STT";
            STT.HeaderText = "STT";
            STT.MinimumWidth = 6;
            STT.Name = "STT";
            // 
            // HoTen
            // 
            HoTen.DataPropertyName = "HoTen";
            HoTen.HeaderText = "Họ và tên";
            HoTen.MinimumWidth = 6;
            HoTen.Name = "HoTen";
            // 
            // Mieng
            // 
            Mieng.DataPropertyName = "Mieng";
            Mieng.HeaderText = "TX1";
            Mieng.MinimumWidth = 6;
            Mieng.Name = "Mieng";
            // 
            // Diem15p
            // 
            Diem15p.DataPropertyName = "Diem15p";
            Diem15p.HeaderText = "TX2";
            Diem15p.MinimumWidth = 6;
            Diem15p.Name = "Diem15p";
            // 
            // GiuaKy
            // 
            GiuaKy.DataPropertyName = "GiuaKy";
            GiuaKy.HeaderText = "GK";
            GiuaKy.MinimumWidth = 6;
            GiuaKy.Name = "GiuaKy";
            // 
            // CuoiKy
            // 
            CuoiKy.DataPropertyName = "CuoiKy";
            CuoiKy.HeaderText = "CK";
            CuoiKy.MinimumWidth = 6;
            CuoiKy.Name = "CuoiKy";
            // 
            // DiemTB
            // 
            DiemTB.DataPropertyName = "DiemTB";
            DiemTB.HeaderText = "Tbm";
            DiemTB.MinimumWidth = 6;
            DiemTB.Name = "DiemTB";
            // 
            // NgayNhap
            // 
            NgayNhap.DataPropertyName = "NgayNhap";
            dataGridViewCellStyle1.Format = "dd/MM/yyyy";
            NgayNhap.DefaultCellStyle = dataGridViewCellStyle1;
            NgayNhap.HeaderText = "Ngày nhập";
            NgayNhap.MinimumWidth = 6;
            NgayNhap.Name = "NgayNhap";
            // 
            // btnLuu
            // 
            btnLuu.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLuu.BackColor = SystemColors.ControlLight;
            btnLuu.Font = new Font("Times New Roman", 10.2F);
            btnLuu.Location = new Point(62, 428);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(94, 36);
            btnLuu.TabIndex = 2;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnNhap
            // 
            btnNhap.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnNhap.BackColor = SystemColors.ControlLight;
            btnNhap.Font = new Font("Times New Roman", 10.2F);
            btnNhap.Location = new Point(465, 428);
            btnNhap.Name = "btnNhap";
            btnNhap.Size = new Size(94, 34);
            btnNhap.TabIndex = 5;
            btnNhap.Text = "Nhập...";
            btnNhap.UseVisualStyleBackColor = false;
            btnNhap.Click += btnNhap_Click;
            // 
            // btnXuat
            // 
            btnXuat.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnXuat.BackColor = SystemColors.ControlLight;
            btnXuat.Font = new Font("Times New Roman", 10.2F);
            btnXuat.Location = new Point(609, 428);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(94, 31);
            btnXuat.TabIndex = 6;
            btnXuat.Text = "Xuất...";
            btnXuat.UseVisualStyleBackColor = false;
            btnXuat.Click += btnXuat_Click;
            // 
            // btnIn
            // 
            btnIn.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnIn.BackColor = SystemColors.ControlLight;
            btnIn.Font = new Font("Times New Roman", 10.2F);
            btnIn.Location = new Point(744, 425);
            btnIn.Name = "btnIn";
            btnIn.Size = new Size(94, 34);
            btnIn.TabIndex = 7;
            btnIn.Text = "In...";
            btnIn.UseVisualStyleBackColor = false;
            btnIn.Click += btnIn_Click;
            // 
            // chkChoPhepSua
            // 
            chkChoPhepSua.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            chkChoPhepSua.AutoSize = true;
            chkChoPhepSua.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkChoPhepSua.Location = new Point(190, 436);
            chkChoPhepSua.Name = "chkChoPhepSua";
            chkChoPhepSua.Size = new Size(248, 23);
            chkChoPhepSua.TabIndex = 8;
            chkChoPhepSua.Text = "Cho phép chỉnh sửa điểm đã lưu";
            chkChoPhepSua.UseVisualStyleBackColor = true;
            chkChoPhepSua.CheckedChanged += chkChoPhepSua_CheckedChanged;
            // 
            // btnThoat
            // 
            btnThoat.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnThoat.BackColor = SystemColors.ControlLight;
            btnThoat.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnThoat.Location = new Point(879, 425);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(91, 34);
            btnThoat.TabIndex = 9;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = false;
            btnThoat.Click += btnThoat_Click;
            // 
            // frmSoDiem
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(1006, 477);
            Controls.Add(btnThoat);
            Controls.Add(chkChoPhepSua);
            Controls.Add(btnIn);
            Controls.Add(btnXuat);
            Controls.Add(btnNhap);
            Controls.Add(btnLuu);
            Controls.Add(dgvNhapDiem);
            Controls.Add(panel1);
            Name = "frmSoDiem";
            Text = "Sổ điểm";
            Load += frmSoDiem_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhapDiem).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Button btnLoad;
        private ComboBox cboMonHoc;
        private ComboBox cboLop;
        private ComboBox cboHocKy;
        private ComboBox cboNamHoc;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private DataGridView dgvNhapDiem;
        private Button btnLuu;
        private Button btnNhap;
        private Button btnXuat;
        private Button btnIn;
        private DataGridViewTextBoxColumn HocSinhID;
        private DataGridViewTextBoxColumn STT;
        private DataGridViewTextBoxColumn HoTen;
        private DataGridViewTextBoxColumn Mieng;
        private DataGridViewTextBoxColumn Diem15p;
        private DataGridViewTextBoxColumn GiuaKy;
        private DataGridViewTextBoxColumn CuoiKy;
        private DataGridViewTextBoxColumn DiemTB;
        private DataGridViewTextBoxColumn NgayNhap;
        private Label lblGiaoVien;
        private Label label5;
        private CheckBox chkChoPhepSua;
        private Button btnThoat;
    }
}

  
    
