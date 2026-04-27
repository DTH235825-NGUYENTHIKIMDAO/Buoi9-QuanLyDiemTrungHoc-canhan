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
    public partial class frmMonHoc : Form
    {
        QLDTHDbContext context = new QLDTHDbContext();
        bool xuLyThem = false;
        int id;
        public frmMonHoc()
        {
            InitializeComponent();
        }
        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            txtTenMon.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }
        private void frmMonHoc_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            dataGridView.AutoGenerateColumns = false;
            List<MonHoc> list = context.MonHoc.ToList();
        
            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = list;

            txtTenMon.DataBindings.Clear();
            txtTenMon.DataBindings.Add("Text", bindingSource, "TenMon", false, DataSourceUpdateMode.Never);

           
            dataGridView.DataSource = bindingSource;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            txtTenMon.Clear();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);
            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenMon.Text))
            {
                MessageBox.Show("Nhập tên môn học!");
                return;
            }

            if (xuLyThem)
            {
                MonHoc mon = new MonHoc();
                mon.TenMon = txtTenMon.Text;
                context.MonHoc.Add(mon);
            }
            else
            {
                MonHoc mon = context.MonHoc.Find(id);
                if (mon != null)
                {
                    mon.TenMon = txtTenMon.Text;
                    context.MonHoc.Update(mon);
                }
            }

            context.SaveChanges();
            frmMonHoc_Load(sender, e);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xóa môn học?", "Xóa", MessageBoxButtons.YesNo) == DialogResult.Yes)
               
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
                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value);
                MonHoc mon = context.MonHoc.Find(id);

                if (mon != null)
                {
                    // check FK
                    bool coDiem = context.Diem.Any(d => d.MonHocID == id);
                    if (coDiem)
                    {
                        MessageBox.Show("Môn này đã có điểm, không xóa được!");
                        return;
                    }

                    context.MonHoc.Remove(mon);
                    context.SaveChanges();
                }

                frmMonHoc_Load(sender, e);
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmMonHoc_Load(sender, e);
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close(); 
        }
    }
}
