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
    public partial class frmMain : Form
    {
        // --- 1. KHAI BÁO BIẾN TOÀN CỤC (Theo bài mẫu) ---
        // Thay 'QuanLyDiemDbContext' bằng tên class Context thật trong máy bạn
        // QuanLyDiemDbContext context = new QuanLyDiemDbContext(); 
        // Thêm dòng này để lưu tên đăng nhập hiện tại
        public string TenDangNhap = "";

        frmDangNhap dangNhap = null;
        string hoVaTenNguoiDung = "";
        public frmMain()
        {
            InitializeComponent();
        }

        private void OpenChildForm(Form childForm)
        {
            // 1. Xóa sạch mọi thứ đang có trong Panel
            pnlContent.Controls.Clear();

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            // 2. Thêm Form mới vào
            pnlContent.Controls.Add(childForm);
            pnlContent.Tag = childForm;

            childForm.BringToFront();
            childForm.Show();

            // 3. Ép Panel vẽ lại giao diện để không bị lặp hình
            pnlContent.Refresh();
        }

        // --- SỰ KIỆN LOAD FORM CHÍNH ---
        private void frmMain_Load(object sender, EventArgs e)
        {
            timer1.Start();
            lblNamHoc.Text = "Năm học: 2025-2026";


            this.Show();
            ChuaDangNhap(); // Mờ hết menu đi
            ThucHienDangNhap(); // Gọi bảng đăng nhập
        }

        // --- 2. HÀM ĐĂNG NHẬP (Logic giống bài mẫu bạn muốn) ---
        private void ThucHienDangNhap()
        {
        LamLai:
            if (dangNhap == null || dangNhap.IsDisposed)
                dangNhap = new frmDangNhap();

            if (dangNhap.ShowDialog() == DialogResult.OK)
            {
                string tenDN = dangNhap.txtTenDangNhap.Text.Trim();
                string mk = dangNhap.txtMatKhau.Text.Trim();

                if (string.IsNullOrEmpty(tenDN))
                {
                    MessageBox.Show("Tên đăng nhập không được để trống!", "Lỗi");
                    goto LamLai;
                }

                // Tạm thời gán cứng để bạn test giao diện, 
                // sau này bạn mở đoạn code 'context' để check DB thật
                if (tenDN == "admin" && mk == "123")
                {
                    hoVaTenNguoiDung = "Quản trị viên";
                    QuyenAdmin();
                }
                else if (tenDN == "gv" && mk == "123")
                {
                    hoVaTenNguoiDung = "Giáo viên A";
                    QuyenGiaoVien();
                }
                else if (tenDN == "hs" && mk == "123")
                {
                    hoVaTenNguoiDung = "Học sinh B";
                    QuyenHocSinh();
                }
                else
                {
                    MessageBox.Show("Tài khoản hoặc mật khẩu sai!", "Lỗi");
                    goto LamLai;
                }
            }
            else
            {
                // Nếu bấm Hủy ở form Đăng nhập thì thoát luôn ứng dụng
                Application.Exit();
            }
        }

        // --- 3. CÁC HÀM PHÂN QUYỀN (Bật/Tắt Menu) ---
        public void ChuaDangNhap()
        {
            mnuQuanLy.Enabled = false;
            mnuBaoCao.Enabled = false;
            mnuBaoCao.Enabled = false;
            lblNguoiDung.Text = "Chưa đăng nhập";
        }

        public void QuyenAdmin()
        {
            mnuQuanLy.Enabled = true;
            mnuBaoCao.Enabled = true;
            mnuBaoCao.Enabled = true;
            lblNguoiDung.Text = "Chào: " + hoVaTenNguoiDung;
            lblQuyen.Text = "Vai trò: Quản trị";
        }

        public void QuyenGiaoVien()
        {
            // 1. Menu Quản lý: Chỉ cho xem Phân công
            mnuQuanLy.Enabled = true;
            mnuToChucTruongHoc.Visible = false; // Ẩn
            mnuHoSoNhanSu.Visible = false;      // Ẩn
            mnuPhanCongCongTac.Visible = true;  // Hiện để xem lịch dạy

            // 2. Menu Nghiệp vụ: Cho phép vào nhập điểm/xem kết quả
            mnuBaoCao.Enabled = true;

            lblQuyen.Text = "Vai trò: Giáo viên";
        }

        public void QuyenHocSinh()
        {
            // 1. Khóa sạch Quản lý
            mnuQuanLy.Enabled = false;

            // 2. Menu Nghiệp vụ: Chỉ để lại Kết quả học tập
            mnuBaoCao.Enabled = true;
            // Giả sử trong Nghiệp vụ có: Nhập điểm, Kết quả học tập...
            mnuSoDiem.Visible = false;       // Học sinh không được nhập điểm
            mnuKetQuaHocTap.Visible = true;    // Hiện để học sinh xem điểm mình

            lblQuyen.Text = "Vai trò: Học sinh";
        }

        // --- 4. SỰ KIỆN LOAD ---


        private void timer1_Tick(object sender, EventArgs e)
        {
            lblThoiGian.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        private void mnuHocSinh_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmHocSinh()); // Nhớ tạo form frmHocSinh nhé
            this.Text = "Quản lý điểm - [Học sinh]"; // Đổi tiêu đề thanh hệ thống
        }

        private void mnuGiaoVien_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmGiaoVien());
            this.Text = "Quản lý điểm - [Giáo viên]";
        }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Bạn có muốn đăng xuất tài khoản này?", "Xác nhận",
                                         MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                // 1. Đóng form con đang mở (ví dụ form sổ điểm bạn đang mở trong ảnh)
                if (pnlContent.Controls.Count > 0)
                {
                    pnlContent.Controls[0].Dispose();
                }

                // 2. Gọi hàm khóa hết menu lại
                ChuaDangNhap();

                // 3. Reset thông tin hiển thị bên dưới thanh trạng thái
                lblNguoiDung.Text = "Chưa đăng nhập";
                lblQuyen.Text = "---";

                // 4. Bật lại bảng đăng nhập để người khác vào
                ThucHienDangNhap();
            }
            this.Text = "Quản lý điểm"; // Trả lại tên gốc
        }
        private void mnuLop_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmLop());
            this.Text = "Quản lý điểm - [Lớp học]";
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn thoát hệ thống?", "Xác nhận",
                                            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void menuDangNhap_Click(object sender, EventArgs e)
        {
            ThucHienDangNhap();
        }
        // Biến này dùng để hứng tên đăng nhập từ Form chính truyền sang
        // public string TenDangNhapDangDung = "";
        private void menuDoiMatKhau_Click(object sender, EventArgs e)
        {
            frmDoiMatKhau frm = new frmDoiMatKhau();
            // Giả sử ở Form Main bạn lưu tên người dùng trong biến 'tenUser'
            frm.TenDangNhapDangDung = this.TenDangNhap;
            frm.ShowDialog();
        }

        private void mnuSoDiem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmSoDiem());
            // 2.Dòng này sẽ đổi chữ trên thanh tiêu đề phía trên cùng
            this.Text = "Quản lý điểm - [Sổ điểm]";
        }

        private void mnuPhanCong_Click(object sender, EventArgs e)
        {

            OpenChildForm(new frmPhanCongGiangDay());
            this.Text = "Quản lý điểm - [PhanCongGiangDay]";
        }

        private void mnuKetQuaHocTap_Click(object sender, EventArgs e)
        {
            frmKetQuaHocTap f = new frmKetQuaHocTap();

            // 1. Gán các giá trị phân quyền
            if (UserSession.VaiTro == "HocSinh")
            {
                f.VaiTro = "HocSinh";
                f.MaHS_HienTai = UserSession.HocSinhID;
            }
            else
            {
                f.VaiTro = "Admin";
            }

            // 2. Lệnh để Form hiện vào vùng trống giữa màn hình
            f.TopLevel = false;
            f.FormBorderStyle = FormBorderStyle.None;
            f.Dock = DockStyle.Fill;

            // Thêm Form vào Panel chính (thường đặt tên là pnContent hoặc tương tự)
            // Nếu bạn chưa có Panel, hãy kéo 1 Panel vào vùng trống của Form chính
            this.Controls.Add(f);
            f.BringToFront();
            f.Show();

            // 3. Đổi chữ trên thanh tiêu đề
            this.Text = "Quản lý điểm - [Kết quả học tập]";
        }

        private void mnuMonHoc_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmMonHoc());
            this.Text = "Quản lý điểm - [Môn học]";
        }

        private void mnuKhoi_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmKhoi());
            this.Text = "Quản lý điểm - [Khối]";
        }
    }
}
