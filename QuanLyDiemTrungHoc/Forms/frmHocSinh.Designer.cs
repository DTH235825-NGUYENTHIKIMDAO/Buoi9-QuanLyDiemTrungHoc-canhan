namespace QuanLyDiemTrungHoc.Forms
{
    partial class frmHocSinh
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
            groupBox2 = new GroupBox();
            dataGridView = new DataGridView();
            HocSinhID = new DataGridViewTextBoxColumn();
            HoTen = new DataGridViewTextBoxColumn();
            NgaySinh = new DataGridViewTextBoxColumn();
            GioiTinh = new DataGridViewTextBoxColumn();
            DiaChi = new DataGridViewTextBoxColumn();
            TenLop = new DataGridViewTextBoxColumn();
            TrangThaiHoc = new DataGridViewTextBoxColumn();
            groupBox1 = new GroupBox();
            cboLocLop = new ComboBox();
            label7 = new Label();
            txtDiaChi = new TextBox();
            txtTrangThaiHoc = new TextBox();
            radNu = new RadioButton();
            radNam = new RadioButton();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            btnXuat = new Button();
            btnNhap = new Button();
            btnTimKiem = new Button();
            cboLop = new ComboBox();
            label3 = new Label();
            dtpNgaySinh = new DateTimePicker();
            label2 = new Label();
            btnThoat = new Button();
            btnHuyBo = new Button();
            btnLuu = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            txtHoTen = new TextBox();
            label1 = new Label();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dataGridView);
            groupBox2.Location = new Point(6, 201);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(988, 266);
            groupBox2.TabIndex = 5;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách học sinh";
            // 
            // dataGridView
            // 
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Columns.AddRange(new DataGridViewColumn[] { HocSinhID, HoTen, NgaySinh, GioiTinh, DiaChi, TenLop, TrangThaiHoc });
            dataGridView.Location = new Point(6, 26);
            dataGridView.MultiSelect = false;
            dataGridView.Name = "dataGridView";
            dataGridView.RowHeadersWidth = 51;
            dataGridView.Size = new Size(982, 234);
            dataGridView.TabIndex = 0;
            // 
            // HocSinhID
            // 
            HocSinhID.DataPropertyName = "HocSinhID";
            HocSinhID.HeaderText = "ID";
            HocSinhID.MinimumWidth = 6;
            HocSinhID.Name = "HocSinhID";
            // 
            // HoTen
            // 
            HoTen.DataPropertyName = "HoTen";
            HoTen.HeaderText = "Họ tên";
            HoTen.MinimumWidth = 6;
            HoTen.Name = "HoTen";
            // 
            // NgaySinh
            // 
            NgaySinh.DataPropertyName = "NgaySinh";
            NgaySinh.HeaderText = "Ngày sinh";
            NgaySinh.MinimumWidth = 6;
            NgaySinh.Name = "NgaySinh";
            // 
            // GioiTinh
            // 
            GioiTinh.DataPropertyName = "GioiTinh";
            GioiTinh.HeaderText = "Giới tính";
            GioiTinh.MinimumWidth = 6;
            GioiTinh.Name = "GioiTinh";
            // 
            // DiaChi
            // 
            DiaChi.DataPropertyName = "DiaChi";
            DiaChi.HeaderText = "Địa chỉ";
            DiaChi.MinimumWidth = 6;
            DiaChi.Name = "DiaChi";
            // 
            // TenLop
            // 
            TenLop.DataPropertyName = "TenLop";
            TenLop.HeaderText = "Lớp";
            TenLop.MinimumWidth = 6;
            TenLop.Name = "TenLop";
            // 
            // TrangThaiHoc
            // 
            TrangThaiHoc.DataPropertyName = "TrangThaiHoc";
            TrangThaiHoc.HeaderText = "Trạng thái học";
            TrangThaiHoc.MinimumWidth = 6;
            TrangThaiHoc.Name = "TrangThaiHoc";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cboLocLop);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(txtDiaChi);
            groupBox1.Controls.Add(txtTrangThaiHoc);
            groupBox1.Controls.Add(radNu);
            groupBox1.Controls.Add(radNam);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(btnXuat);
            groupBox1.Controls.Add(btnNhap);
            groupBox1.Controls.Add(btnTimKiem);
            groupBox1.Controls.Add(cboLop);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(dtpNgaySinh);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(btnThoat);
            groupBox1.Controls.Add(btnHuyBo);
            groupBox1.Controls.Add(btnLuu);
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Controls.Add(txtHoTen);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(9, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(988, 183);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin học sinh";
            // 
            // cboLocLop
            // 
            cboLocLop.FormattingEnabled = true;
            cboLocLop.Location = new Point(168, 146);
            cboLocLop.Name = "cboLocLop";
            cboLocLop.Size = new Size(171, 27);
            cboLocLop.TabIndex = 23;
            cboLocLop.SelectedIndexChanged += cboLocLop_SelectedIndexChanged;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(6, 154);
            label7.Name = "label7";
            label7.Size = new Size(101, 19);
            label7.TabIndex = 22;
            label7.Text = "Lọc theo lớp:";
            // 
            // txtDiaChi
            // 
            txtDiaChi.Location = new Point(479, 129);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(162, 27);
            txtDiaChi.TabIndex = 21;
            // 
            // txtTrangThaiHoc
            // 
            txtTrangThaiHoc.Location = new Point(168, 75);
            txtTrangThaiHoc.Name = "txtTrangThaiHoc";
            txtTrangThaiHoc.Size = new Size(171, 27);
            txtTrangThaiHoc.TabIndex = 20;
            // 
            // radNu
            // 
            radNu.AutoSize = true;
            radNu.Location = new Point(288, 120);
            radNu.Name = "radNu";
            radNu.Size = new Size(51, 23);
            radNu.TabIndex = 19;
            radNu.TabStop = true;
            radNu.Text = "Nữ";
            radNu.UseVisualStyleBackColor = true;
            // 
            // radNam
            // 
            radNam.AutoSize = true;
            radNam.Location = new Point(168, 117);
            radNam.Name = "radNam";
            radNam.Size = new Size(62, 23);
            radNam.TabIndex = 18;
            radNam.TabStop = true;
            radNam.Text = "Nam";
            radNam.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 82);
            label6.Name = "label6";
            label6.Size = new Size(109, 19);
            label6.TabIndex = 17;
            label6.Text = "Trạng thái học:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(371, 137);
            label5.Name = "label5";
            label5.Size = new Size(63, 19);
            label5.TabIndex = 16;
            label5.Text = "Địa chỉ:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 122);
            label4.Name = "label4";
            label4.Size = new Size(75, 19);
            label4.TabIndex = 15;
            label4.Text = "Giới tính:";
            // 
            // btnXuat
            // 
            btnXuat.BackColor = SystemColors.ControlLight;
            btnXuat.Location = new Point(888, 110);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(94, 36);
            btnXuat.TabIndex = 14;
            btnXuat.Text = "Xuất...";
            btnXuat.UseVisualStyleBackColor = false;
            // 
            // btnNhap
            // 
            btnNhap.BackColor = SystemColors.ControlLight;
            btnNhap.Location = new Point(888, 68);
            btnNhap.Name = "btnNhap";
            btnNhap.Size = new Size(94, 34);
            btnNhap.TabIndex = 13;
            btnNhap.Text = "Nhập...";
            btnNhap.UseVisualStyleBackColor = false;
            // 
            // btnTimKiem
            // 
            btnTimKiem.BackColor = SystemColors.ControlLight;
            btnTimKiem.Location = new Point(888, 26);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(94, 36);
            btnTimKiem.TabIndex = 12;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = false;
            // 
            // cboLop
            // 
            cboLop.FormattingEnabled = true;
            cboLop.Location = new Point(479, 83);
            cboLop.Name = "cboLop";
            cboLop.Size = new Size(162, 27);
            cboLop.TabIndex = 11;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(371, 90);
            label3.Name = "label3";
            label3.Size = new Size(41, 19);
            label3.TabIndex = 10;
            label3.Text = "Lớp:";
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            dtpNgaySinh.Format = DateTimePickerFormat.Custom;
            dtpNgaySinh.Location = new Point(479, 33);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(162, 27);
            dtpNgaySinh.TabIndex = 9;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(371, 39);
            label2.Name = "label2";
            label2.Size = new Size(81, 19);
            label2.TabIndex = 8;
            label2.Text = "Ngày sinh:";
            // 
            // btnThoat
            // 
            btnThoat.BackColor = SystemColors.ControlLight;
            btnThoat.Location = new Point(788, 110);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(94, 36);
            btnThoat.TabIndex = 7;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = false;
            btnThoat.Click += btnThoat_Click_1;
            // 
            // btnHuyBo
            // 
            btnHuyBo.BackColor = SystemColors.ControlLight;
            btnHuyBo.Location = new Point(788, 66);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(94, 36);
            btnHuyBo.TabIndex = 6;
            btnHuyBo.Text = "Hủy bỏ";
            btnHuyBo.UseVisualStyleBackColor = false;
            // 
            // btnLuu
            // 
            btnLuu.BackColor = SystemColors.ControlLight;
            btnLuu.ForeColor = Color.Blue;
            btnLuu.Location = new Point(786, 26);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(94, 34);
            btnLuu.TabIndex = 5;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = false;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = SystemColors.ControlLight;
            btnXoa.ForeColor = Color.Red;
            btnXoa.Location = new Point(667, 110);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 36);
            btnXoa.TabIndex = 4;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            // 
            // btnSua
            // 
            btnSua.BackColor = SystemColors.ControlLight;
            btnSua.Location = new Point(667, 68);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 34);
            btnSua.TabIndex = 3;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            // 
            // btnThem
            // 
            btnThem.BackColor = SystemColors.ControlLight;
            btnThem.Location = new Point(667, 26);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 36);
            btnThem.TabIndex = 2;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(168, 35);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(171, 27);
            txtHoTen.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(6, 39);
            label1.Name = "label1";
            label1.Size = new Size(156, 19);
            label1.TabIndex = 0;
            label1.Text = "Nhập tên học sinh(*):";
            // 
            // frmHocSinh
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1006, 477);
            Controls.Add(groupBox1);
            Controls.Add(groupBox2);
            Name = "frmHocSinh";
            Text = "Học sinh";
            Load += frmHocSinh_Load;
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private GroupBox groupBox2;
        private DataGridView dataGridView;
        private DataGridViewTextBoxColumn HocSinhID;
        private DataGridViewTextBoxColumn HoTen;
        private DataGridViewTextBoxColumn NgaySinh;
        private DataGridViewTextBoxColumn GioiTinh;
        private DataGridViewTextBoxColumn DiaChi;
        private DataGridViewTextBoxColumn TenLop;
        private DataGridViewTextBoxColumn TrangThaiHoc;
        private GroupBox groupBox1;
        private TextBox txtDiaChi;
        private TextBox txtTrangThaiHoc;
        private RadioButton radNu;
        private RadioButton radNam;
        private Label label6;
        private Label label5;
        private Label label4;
        private Button btnXuat;
        private Button btnNhap;
        private Button btnTimKiem;
        private ComboBox cboLop;
        private Label label3;
        private DateTimePicker dtpNgaySinh;
        private Label label2;
        private Button btnThoat;
        private Button btnHuyBo;
        private Button btnLuu;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private TextBox txtHoTen;
        private Label label1;
        private ComboBox cboLocLop;
        private Label label7;
    }
}