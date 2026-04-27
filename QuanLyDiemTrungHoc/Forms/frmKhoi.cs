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
    public partial class frmKhoi : Form
    {
        QLDTHDbContext context = new QLDTHDbContext();
        bool xuLyThem = false;
        int id;
        public frmKhoi()
        {
            InitializeComponent();
        }

        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            txtTenKhoi.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }

        
        
        private void frmKhoi_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);

            dataGridView.AutoGenerateColumns = false;

            // Lấy danh sách Khối
            List<Khoi> list = context.Khoi.ToList();

            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = list;

            // Bind TextBox
            txtTenKhoi.DataBindings.Clear();
            txtTenKhoi.DataBindings.Add("Text", bindingSource, "TenKhoi", false, DataSourceUpdateMode.Never);

            txtGiaTri.DataBindings.Clear();
            txtGiaTri.DataBindings.Add("Text", bindingSource, "GiaTri", false, DataSourceUpdateMode.Never);

            // Bind DataGridView
            dataGridView.DataSource = bindingSource;

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);

            txtTenKhoi.Clear();
            txtGiaTri.Clear();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null) return;

            xuLyThem = false;
            BatTatChucNang(true);

            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["KhoiID"].Value);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenKhoi.Text) ||
                string.IsNullOrWhiteSpace(txtGiaTri.Text))
            {
                MessageBox.Show("Nhập đầy đủ thông tin!");
                return;
            }

            if (xuLyThem)
            {
                Khoi k = new Khoi();
                k.TenKhoi = txtTenKhoi.Text;
                k.GiaTri = int.Parse(txtGiaTri.Text);

                context.Khoi.Add(k);
            }
            else
            {
                Khoi k = context.Khoi.Find(id);
                if (k != null)
                {
                    k.TenKhoi = txtTenKhoi.Text;
                    k.GiaTri = int.Parse(txtGiaTri.Text);

                    context.Khoi.Update(k);
                }
            }

            context.SaveChanges();
            // LoadData();
            frmKhoi_Load(sender, e);
            BatTatChucNang(false);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null) return;

            if (MessageBox.Show("Bạn có chắc muốn xóa khối này?",
                "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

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

            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["KhoiID"].Value);

            Khoi k = context.Khoi.Find(id);

            if (k != null)
            {
                // check FK (Lớp đang dùng khối)
                bool coLop = context.Lop.Any(l => l.KhoiID == id);
                if (coLop)
                {
                    MessageBox.Show("Khối đang có lớp, không xóa được!");
                    return;
                }

                context.Khoi.Remove(k);
                context.SaveChanges();
            }
            frmKhoi_Load(sender, e);
            //LoadData();
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmKhoi_Load(sender, e);
            //LoadData();
            BatTatChucNang(false);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
