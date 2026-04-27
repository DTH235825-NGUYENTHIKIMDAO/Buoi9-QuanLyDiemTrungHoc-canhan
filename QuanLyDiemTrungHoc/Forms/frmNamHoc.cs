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
    public partial class frmNamHoc : Form
    {
        QLDTHDbContext context = new QLDTHDbContext();
        bool xuLyThem = false;
        int id;
        public frmNamHoc()
        {
            InitializeComponent();
        }

        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;

            txtTenNamHoc.Enabled = giaTri;
            txtTrangThai.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }

        private void frmNamHoc_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);

            dataGridView.AutoGenerateColumns = false;

            List<NamHoc> list = context.NamHoc.ToList();

            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = list;

            txtTenNamHoc.DataBindings.Clear();
            txtTenNamHoc.DataBindings.Add("Text", bindingSource, "TenNamHoc", false, DataSourceUpdateMode.Never);

            txtTrangThai.DataBindings.Clear();
            txtTrangThai.DataBindings.Add("Text", bindingSource, "TrangThai", false, DataSourceUpdateMode.Never);

            dataGridView.DataSource = bindingSource;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);

            txtTenNamHoc.Clear();
            txtTrangThai.Clear();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);

            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["NamHocID"].Value);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenNamHoc.Text))
            {
                MessageBox.Show("Nhập tên năm học!");
                return;
            }

            if (xuLyThem)
            {
                NamHoc nh = new NamHoc();
                nh.TenNamHoc = txtTenNamHoc.Text;
                nh.TrangThai = txtTrangThai.Text;

                context.NamHoc.Add(nh);
            }
            else
            {
                NamHoc nh = context.NamHoc.Find(id);
                if (nh != null)
                {
                    nh.TenNamHoc = txtTenNamHoc.Text;
                    nh.TrangThai = txtTrangThai.Text;

                    context.NamHoc.Update(nh);
                }
            }

            context.SaveChanges();
            frmNamHoc_Load(sender, e);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string input = Microsoft.VisualBasic.Interaction.InputBox(
        "Nhập mật khẩu admin để xóa:", "Xác thực", "");

            if (input != "admin123") //  đổi mật khẩu tùy bạn
            {
                MessageBox.Show("Sai mật khẩu!");
                return;
            }

            if (MessageBox.Show("Bạn chắc chắn muốn xóa năm học?", "Xóa", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["NamHocID"].Value);

                NamHoc nh = context.NamHoc.Find(id);

                if (nh != null)
                {
                    // check FK (rất quan trọng)
                    bool coHocKy = context.HocKy.Any(h => h.NamHocID == id);

                    if (coHocKy)
                    {
                        MessageBox.Show("Năm học này đã có học kỳ, không xóa được!");
                        return;
                    }

                    context.NamHoc.Remove(nh);
                    context.SaveChanges();
                }

                frmNamHoc_Load(sender, e);
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmNamHoc_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
