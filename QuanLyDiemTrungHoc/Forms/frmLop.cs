using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using QuanLyDiemTrungHoc.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyDiemTrungHoc.Forms
{
    public partial class frmLop : Form
    {
        QLDTHDbContext context = new QLDTHDbContext(); // Ngữ cảnh CSDL
        bool xuLyThem = false; // Kiểm tra nhấn Thêm hay Sửa
        int id; // Lưu ID lớp khi Sửa hoặc Xóa
        public frmLop()
        {
            InitializeComponent();
        }
        private void LoadData()
        {
            // 1. QUAN TRỌNG: Xóa sạch cột cũ và tắt tự tạo cột để tránh hiện số 1 2 3
            dataGridView.Columns.Clear();
            dataGridView.AutoGenerateColumns = false;

            // 2. Lấy dữ liệu kèm theo Tên Khối và Tên Năm Học
            var data = context.Lop
                .Select(l => new
                {
                    ID = l.LopID,
                    TenLop = l.TenLop,
                    HienThiKhoi = l.Khoi.TenKhoi,      // Lấy chữ "Khối 10"
                    HienThiNamHoc = l.NamHoc.TenNamHoc, // Lấy chữ "2025-2026"
                    KhoiID = l.KhoiID,                 // Giữ ID để xử lý RowEnter
                    NamHocID = l.NamHocID              // Giữ ID để xử lý RowEnter
                }).ToList();

            // 3. Tự tạo các cột hiển thị bằng code (Thay thế cho việc chỉnh Design)
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ID", HeaderText = "ID", Name = "ID", Width = 50 });
             dataGridView.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TenLop", HeaderText = "Tên lớp", Name = "TenLop", Width = 120 });
             dataGridView.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "HienThiKhoi", HeaderText = "Khối", Name = "HienThiKhoi", Width = 100 });
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "HienThiNamHoc", HeaderText = "Năm học", Name = "HienThiNamHoc", Width = 120 });

            // 4. Tạo 2 cột ẩn để lưu ID phục vụ cho việc click dòng hiện lên ComboBox
             dataGridView.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "KhoiID", Name = "KhoiID", Visible = false });
            dataGridView.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NamHocID", Name = "NamHocID", Visible = false });

            dataGridView.DataSource = data;
        }
        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            txtTenLop.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }
        private void frmLop_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);

            LoadData();


            // 2. Load dữ liệu vào ComboBox Khối (Sử dụng context.Khoi)
            cboKhoi.DataSource = context.Khoi.ToList();
            cboKhoi.DisplayMember = "TenKhoi";
            cboKhoi.ValueMember = "KhoiID";

            // 3. Load dữ liệu vào ComboBox Năm học (Sử dụng context.NamHoc)
            cboNamHoc.DataSource = context.NamHoc.ToList();
            cboNamHoc.DisplayMember = "TenNamHoc";
            cboNamHoc.ValueMember = "NamHocID";



            dataGridView.RowEnter -= dataGridView_RowEnter_1;
            dataGridView.RowEnter += dataGridView_RowEnter_1;


        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            txtTenLop.Clear();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow != null)
            {
                xuLyThem = false;
                BatTatChucNang(true);
                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenLop.Text))
            {
                MessageBox.Show("Vui lòng nhập tên lớp?", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (xuLyThem)
            {
                Lop lop = new Lop();
                lop.TenLop = txtTenLop.Text;
                context.Lop.Add(lop);
                // Gán ID từ ComboBox (Nhớ kiểm tra tên thuộc tính trong Class Lop của bạn)
                lop.KhoiID = (int)cboKhoi.SelectedValue;
                lop.NamHocID = (int)cboNamHoc.SelectedValue;
            }
            else
            {
                Lop lop = context.Lop.Find(id);
                if (lop != null)
                {
                    lop.TenLop = txtTenLop.Text;
                    // Cập nhật giá trị mới
                    lop.KhoiID = (int)cboKhoi.SelectedValue;
                    lop.NamHocID = (int)cboNamHoc.SelectedValue;
                    context.Lop.Update(lop);
                }
            }

            context.SaveChanges();
            frmLop_Load(sender, e);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow != null &&
            MessageBox.Show("Xác nhận xóa lớp?", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // Bước 2: nhập mật khẩu admin
                string matKhau = Interaction.InputBox(
                    "Nhập mật khẩu Admin để xác nhận:",
                    "Xác thực",
                    "");

                //  đổi mật khẩu tại đây
                if (matKhau != "admin123")
                {
                    MessageBox.Show("Sai mật khẩu! Không được phép xóa!",
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }
                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
                Lop lop = context.Lop.Find(id);
                if (lop != null)
                {
                    // Có thể kiểm tra học sinh trong lớp trước khi xóa
                    bool coHocSinh = context.HocSinh.Any(hs => hs.LopID == id);
                    if (coHocSinh)
                    {
                        MessageBox.Show("Không thể xóa lớp đang có học sinh!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    context.Lop.Remove(lop);
                    context.SaveChanges();
                    frmLop_Load(sender, e);
                }
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmLop_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close ();
        }

        private void dataGridView_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void dataGridView_RowEnter_1(object sender, DataGridViewCellEventArgs e)
        {

            // Kiểm tra chỉ số dòng hợp lệ
            if (e.RowIndex < 0 || e.RowIndex >= dataGridView.Rows.Count) return;

            var row = dataGridView.Rows[e.RowIndex];

            // Dùng Try-Catch hoặc kiểm tra ContainsColumn để tránh văng lỗi Parameter 'columnName'
            if (dataGridView.Columns.Contains("TenLop"))
            {
                txtTenLop.Text = row.Cells["TenLop"].Value?.ToString();
            }

            if (dataGridView.Columns.Contains("KhoiID") && row.Cells["KhoiID"].Value != null)
            {
                cboKhoi.SelectedValue = row.Cells["KhoiID"].Value;
            }

            if (dataGridView.Columns.Contains("NamHocID") && row.Cells["NamHocID"].Value != null)
            {
                cboNamHoc.SelectedValue = row.Cells["NamHocID"].Value;
            }
        }
    }
}
