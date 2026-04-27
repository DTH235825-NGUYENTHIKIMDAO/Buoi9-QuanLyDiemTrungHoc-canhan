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
    public partial class frmLoaiDiem : Form
    {
        QLDTHDbContext context = new QLDTHDbContext();
        bool xuLyThem = false;
        int id;
        public frmLoaiDiem()
        {
            InitializeComponent();
        }
        private void BatTatChucNang(bool value)
        {
            cboTenLoaiDiem.Enabled = value;
            cboHeSo.Enabled = value;

            btnLuu.Enabled = value;
            btnHuyBo.Enabled = value;

            btnThem.Enabled = !value;
            btnSua.Enabled = !value;
            btnXoa.Enabled = !value;
        }
        private void frmLoaiDiem_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            dataGridView.AutoGenerateColumns = false;

            var list = context.LoaiDiem
                .Select(ld => new
                {
                    ld.LoaiDiemID,
                    ld.TenLoaiDiem,
                    ld.HeSo
                })
                .ToList();

            BindingSource bs = new BindingSource();
            bs.DataSource = list;

            cboTenLoaiDiem.DataBindings.Clear();
            cboTenLoaiDiem.DataBindings.Add("Text", bs, "TenLoaiDiem");

            cboHeSo.DataBindings.Clear();
            cboHeSo.DataBindings.Add("Text", bs, "HeSo");

            dataGridView.DataSource = bs;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);

            cboTenLoaiDiem.SelectedIndex=0;
            cboHeSo.SelectedIndex = 0;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow != null)
            {
                xuLyThem = false;
                BatTatChucNang(true);

                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["LoaiDiemID"].Value);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null) return;

            string ten = dataGridView.CurrentRow.Cells["TenLoaiDiem"].Value.ToString();

            DialogResult result = MessageBox.Show(
                "Bạn có chắc muốn xóa loại điểm: " + ten + " ?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.No)
            {
                return;
            }

            int id = Convert.ToInt32(dataGridView.CurrentRow.Cells["LoaiDiemID"].Value);

            var ld = context.LoaiDiem.Find(id);
            if (ld != null)
            {
                context.LoaiDiem.Remove(ld);
                context.SaveChanges();
            }

            frmLoaiDiem_Load(sender, e);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cboTenLoaiDiem.Text) || cboHeSo.SelectedItem == null)
            {
                MessageBox.Show("Không được để trống!");
                return;
            }

            int heSo = (int)cboHeSo.SelectedItem;

            if (xuLyThem)
            {
                LoaiDiem ld = new LoaiDiem
                {
                    TenLoaiDiem = cboTenLoaiDiem.Text,
                    HeSo = heSo
                };

                context.LoaiDiem.Add(ld);
            }
            else
            {
                var ld = context.LoaiDiem.Find(id);
                if (ld != null)
                {
                    ld.TenLoaiDiem = cboTenLoaiDiem.Text;
                    ld.HeSo = heSo;
                }
            }

            context.SaveChanges();
            frmLoaiDiem_Load(sender, e);
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmLoaiDiem_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }   
    }
}
