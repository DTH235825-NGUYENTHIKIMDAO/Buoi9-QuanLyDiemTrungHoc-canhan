using DocumentFormat.OpenXml.InkML;
using Microsoft.EntityFrameworkCore;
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
   
    public partial class frmDangNhap : Form
    {
        QLDTHDbContext context = new QLDTHDbContext();
        public frmDangNhap()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen; // Luôn hiện giữa màn hình
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string tenDN = txtTenDangNhap.Text.Trim();
            string mk = txtMatKhau.Text.Trim();

            // 1. Kiểm tra tính hợp lệ của dữ liệu đầu vào
            if (string.IsNullOrEmpty(tenDN))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenDangNhap.Focus();
                return;
            }

            if (string.IsNullOrEmpty(mk))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatKhau.Focus();
                return;
            }

            // 2. Xử lý logic đăng nhập và phân quyền
            // Trường hợp: ADMIN/GIÁO VIÊN
            if (tenDN == "admin" && mk == "123")
            {
                // Lưu thông tin vào Session toàn cục
                UserSession.Username = "admin";
                UserSession.VaiTro = "Admin";
                UserSession.QuyenID = 1;
                this.DialogResult = DialogResult.OK; // Đánh dấu thành công
                this.Close(); // Đóng form đăng nhập lại

            }
            else if (tenDN == "gv" && mk == "123")
            {
                UserSession.Username = "gv";
                UserSession.VaiTro = "GiaoVien"; // Hoặc "Admin" tùy bạn phân quyền
                UserSession.QuyenID = 1; // Quyền tương đương Admin để xem được bộ lọc
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            // Trường hợp: HỌC SINH
            else if (tenDN == "hs" && mk == "123")
            {
                UserSession.Username = "hs";
                UserSession.VaiTro = "HocSinh";
                UserSession.QuyenID = 2;

                // Tìm ID học sinh thực tế để nạp điểm sau này
                // Ở đây mình ví dụ em HS001, bạn có thể thay bằng mã thực tế trong DB của bạn
                // Tìm học sinh có ID là 1
                //var hocSinh = context.HocSinh.FirstOrDefault(x => x.HocSinhID == 1);
                // Tìm học sinh theo tên chính xác
                var hocSinh = context.HocSinh.FirstOrDefault(x => x.HoTen == "Nguyễn Văn A");
                if (hocSinh != null)
                {
                    UserSession.HocSinhID = hocSinh.HocSinhID;
                }

                this.DialogResult = DialogResult.OK; // Đánh dấu thành công
                this.Close(); // Đóng form đăng nhập lại
            }
        }

        // Hàm bổ trợ để mở Form Main và ẩn Form đăng nhập
      
        //  private void btnHuyBo_Click(object sender, EventArgs e)

        //{
        //    Application.Exit();
        //  }


        private void frmDangNhap_Load(object sender, EventArgs e)
        {
            // 1. Đặt tiêu chuẩn ẩn mật khẩu của hệ thống (hiện dấu chấm tròn đen)
            txtMatKhau.UseSystemPasswordChar = true;

            // Hoặc nếu muốn hiện dấu sao '*' thì dùng dòng này thay thế:
            // txtMatKhau.PasswordChar = '*';

           
            txtTenDangNhap.Focus();
        }


        private void btnHuyBo_Click_1(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void txtMatKhau_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnDangNhap_Click(sender, e);
            }
        }
    }
}
