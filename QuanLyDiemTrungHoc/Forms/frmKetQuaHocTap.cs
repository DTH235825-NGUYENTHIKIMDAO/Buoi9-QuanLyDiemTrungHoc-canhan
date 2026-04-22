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
using Microsoft.EntityFrameworkCore;
using ClosedXML.Excel;
using System.IO;

namespace QuanLyDiemTrungHoc.Forms
{
    public partial class frmKetQuaHocTap : Form
    {
        // Khởi tạo Context để dùng xuyên suốt Form
        QLDTHDbContext context = new QLDTHDbContext();

        // Biến nhận dữ liệu từ Form Main
        public string VaiTro { get; set; } // "Admin" hoặc "HocSinh"
        public int MaHS_HienTai { get; set; } // Lấy ID khi đăng nhập
        public frmKetQuaHocTap()
        {
            InitializeComponent();
        }

        private void frmKetQuaHocTap_Load(object sender, EventArgs e)
        {
            dgvKetQua.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKetQua.ReadOnly = true;

            LoadComboBoxData();
            // Đảm bảo tiêu đề luôn hiện
            lblTieuDeChinh.Visible = true;
            lblTieuDeChinh.Text = "KẾT QUẢ HỌC TẬP";

            if (VaiTro == "HocSinh")
            {
                pnlFilterAdmin.Visible = false;

                btnXuatExcel.Visible = false; // Tên nút Xuất của bạn
                btnInPhieu.Visible = false;   // Tên nút In phiếu của bạn
                // 1. Tìm thông tin học sinh dựa vào ID đã truyền sang
                var hs = context.HocSinh
                 .Include(x => x.Lop)          // Lấy thông tin Lớp
                 .ThenInclude(l => l.Khoi)     // Lấy tiếp thông tin Khối của Lớp đó
                 .FirstOrDefault(x => x.HocSinhID == MaHS_HienTai);
                if (hs != null && hs.Lop != null && hs.Lop.Khoi != null)
                {
                    lblHoTen.Text = "Họ tên: " + hs.HoTen;
                    lblLop.Text = "Lớp: " + hs.Lop.TenLop;

                    // PHẢI SỬA CHÍNH XÁC NHƯ THẾ NÀY:
                    lblKhoi.Text = "Khối: " + hs.Lop.Khoi.TenKhoi;
                }
                LoadDiemVaHanhKiem(MaHS_HienTai, 1);
            }
            else
            {
                // Nếu là Admin: Ẩn các label thông tin cá nhân đi để hiện bộ lọc ComboBox
                lblHoTen.Visible = lblLop.Visible = lblKhoi.Visible = lblHocKy.Visible = false;
                pnlFilterAdmin.Visible = true;
            }
        }

        // 2. Hàm Load dữ liệu bằng LINQ + Context
        private void LoadDiemVaHanhKiem(int hocSinhId, int hocKyId)
        {
            // Phải thêm .Include(d => d.MonHoc) để lấy được tên môn học
            var bangDiemRaw = context.Diem
                .Include(d => d.MonHoc)
                .Where(d => d.HocSinhID == hocSinhId && d.HocKyID == hocKyId)
                .ToList();

            if (bangDiemRaw.Count == 0) return; // Nếu không có điểm thì thoát để tránh lỗi GroupBy

            var bangDiemHienThi = bangDiemRaw
                .GroupBy(d => d.MonHoc.TenMon) // Nhóm theo tên môn
                .Select((g, index) =>
                {
                    // Lấy ra các giá trị điểm dựa vào LoaiDiemID (Ví dụ: 1=Miệng, 2=15p, 3=GK, 4=CK)
                    // Giả sử trong DB của bạn: 1=Miệng, 2=15p, 3=Giữa Kỳ, 4=Cuối Kỳ
                    var m = g.FirstOrDefault(x => x.LoaiDiemID == 1)?.DiemSo; // Kiểm tra số 1 này
                    var d15 = g.FirstOrDefault(x => x.LoaiDiemID == 2)?.DiemSo; // Kiểm tra số 2 này
                    var gk = g.FirstOrDefault(x => x.LoaiDiemID == 3)?.DiemSo;  // Kiểm tra số 3 này
                    var ck = g.FirstOrDefault(x => x.LoaiDiemID == 4)?.DiemSo;  // Kiểm tra số 4 này

                    // Tính trung bình môn (Tbm)
                    double tbm = 0;
                    if (ck != null)
                    {
                        tbm = Math.Round(((m ?? 0) + (d15 ?? 0) + (gk ?? 0) * 2 + (ck.Value) * 3) / 7, 1);
                    }

                    return new
                    {
                        STT = index + 1,
                        TenMon = g.Key,
                        TX1 = m,
                        TX2 = d15,
                        GK = gk,
                        CK = ck,
                        Tbm = ck != null ? tbm.ToString() : ""
                    };
                }).ToList();

            dgvKetQua.DataSource = bangDiemHienThi;

            // --- Phần 2: Load Hạnh kiểm & Nhận xét (Dữ liệu bạn đã INSERT) ---
            // Tìm dữ liệu trong bảng kết quả rèn luyện
            var renLuyen = context.KetQuaRenLuyen
                .FirstOrDefault(r => r.HocSinhID == hocSinhId && r.HocKyID == hocKyId);
            if (renLuyen != null)
            {
                lblHanhKiem.Text = renLuyen.LoaiHanhKiem;
                txtNhanXet.Text = renLuyen.NhanXet;

                // BƯỚC SỬA: Tính trung bình cộng từ danh sách điểm các môn đã load
                // Lấy tất cả giá trị Tbm, chuyển về kiểu double và tính Average
                // 1. Đếm xem có bao nhiêu môn đã có điểm Trung bình môn (Tbm)
                var soMonDaCoDiem = bangDiemHienThi
                    .Count(x => !string.IsNullOrEmpty(x.Tbm));

                // 2. Lấy tổng số môn học hiện có trong hệ thống (hoặc một con số bạn quy định)
                var tongSoMonHoc = context.MonHoc.Count();

                // 3. Chỉ hiển thị điểm trung bình khi số môn đã nạp đủ
                if (soMonDaCoDiem >= tongSoMonHoc && tongSoMonHoc > 0)
                {
                    var avg = bangDiemHienThi
                        .Select(x => double.Parse(x.Tbm))
                        .Average();
                    lblDiemTBHK.Text = Math.Round(avg, 1).ToString();
                }
                else
                {
                    // Nếu chưa đủ môn, hiển thị thông báo hoặc để trống
                    lblDiemTBHK.Text = "Chưa đủ môn";
                    lblHanhKiem.Text = "Chờ tổng kết";
                    txtNhanXet.Text = "Chưa có nhận xét (do chưa đủ điểm môn học)";
                }
            }
            
        }



        // 3. Hàm hiển thị thông tin tĩnh lên các Label (label7-10)
        private void HienThiThongTinHocSinh(int hsID)
        {
            // Phải nạp kèm bảng Lop và Khoi thì mới có dữ liệu để hiển thị
            var hs = context.HocSinh
                            .Include(x => x.Lop)
                            .ThenInclude(l => l.Khoi)
                            .FirstOrDefault(x => x.HocSinhID == hsID);

            if (hs != null && hs.Lop != null && hs.Lop.Khoi != null)
            {
                lblHoTen.Text = "Họ tên: " + hs.HoTen;
                lblLop.Text = "Lớp: " + hs.Lop.TenLop;

                // SỬA THÀNH: .TenKhoi
                lblKhoi.Text = "Khối: " + hs.Lop.Khoi.TenKhoi;

                lblHocKy.Text = "Học kỳ: " + (cboHocKy.Text != "" ? cboHocKy.Text : "1");
            }
        }
        private void LoadComboBoxData()
        {
            try
            {
                // 1. Nạp dữ liệu Học kỳ
                cboHocKy.DataSource = context.HocKy.ToList();
                cboHocKy.DisplayMember = "TenHocKy";
                cboHocKy.ValueMember = "HocKyID";

                // 2. Nạp dữ liệu Năm học (Giả sử bạn có bảng NamHoc)
                cboNamHoc.DataSource = context.NamHoc.ToList();
                cboNamHoc.DisplayMember = "TenNamHoc";
                cboNamHoc.ValueMember = "NamHocID";

                // 3. Nạp dữ liệu Khối (Bạn có thể nạp từ bảng Lop hoặc bảng Khoi riêng)
                // Lấy danh sách Khối không trùng lặp từ bảng Lop
                //var danhSachKhoi = context.Lop.Select(l => l.Khoi).Distinct().ToList();
                //cboKhoi.DataSource = danhSachKhoi;

                // 4. Nạp dữ liệu Lớp (Nạp toàn bộ lúc đầu hoặc nạp theo Khối)
                cboLop.DataSource = context.Lop.ToList();
                cboLop.DisplayMember = "TenLop";
                cboLop.ValueMember = "LopID";

                // 5. Nạp dữ liệu Học sinh (Nạp mẫu hoặc để trống chờ chọn lớp)
                cboHocSinh.DataSource = context.HocSinh.ToList();
                cboHocSinh.DisplayMember = "HoTen";
                cboHocSinh.ValueMember = "HocSinhID";

                // 3. Nạp dữ liệu Khối từ bảng Khoi (nếu bạn có bảng Khoi riêng)
                cboKhoi.DataSource = context.Khoi.ToList();
                cboKhoi.DisplayMember = "TenKhoi";
                cboKhoi.ValueMember = "KhoiID";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp dữ liệu: " + ex.Message);
            }
        }

        private void cboNamHoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboNamHoc.SelectedValue is int maNamHoc)
            {
                // Lọc lại danh sách lớp thuộc năm học này (nếu bảng Lop có khoa ngoại NamHocID)
                // cboLop.DataSource = context.Lop.Where(l => l.NamHocID == maNamHoc).ToList();

                // Sau đó gọi load lại điểm nếu đã chọn học sinh
                CapNhatDuLieu();
            }
        }

        private void cboHocKy_SelectedIndexChanged(object sender, EventArgs e)
        {
            int maHS = (VaiTro == "HocSinh") ? MaHS_HienTai : (int)(cboHocSinh.SelectedValue ?? 0);
            if (maHS > 0 && cboHocKy.SelectedValue is int maHK)
            {
                LoadDiemVaHanhKiem(maHS, maHK);
            }
        }

        private void cboKhoi_SelectedIndexChanged(object sender, EventArgs e)
        {
            string? khoiChon = cboKhoi.Text;
            if (!string.IsNullOrEmpty(khoiChon))
            {
                var danhSachLop = context.Lop
                    .Include(l => l.Khoi) // Phải Include bảng Khoi vào
                    .Where(l => l.Khoi.TenKhoi == khoiChon)
                    .ToList();

                cboLop.DataSource = danhSachLop;
                cboLop.DisplayMember = "TenLop";
                cboLop.ValueMember = "LopID";
            }
        }


        private void cboLop_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboLop.SelectedValue is int maLop)
            {
                cboHocSinh.DataSource = context.HocSinh.Where(hs => hs.LopID == maLop).ToList();
            }
        }

        private void cboHocSinh_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Kiểm tra xem đã chọn được ID học sinh chưa
            if (cboHocSinh.SelectedValue is int maHS)
            {
                // Lấy mã học kỳ đang chọn (mặc định là 1 nếu chưa chọn)
                int maHK = (cboHocKy.SelectedValue is int hkID) ? hkID : 1;

                // Cập nhật thông tin cá nhân và bảng điểm
                HienThiThongTinHocSinh(maHS);
                LoadDiemVaHanhKiem(maHS, maHK);
            }
        }
        private void CapNhatDuLieu()
        {
            // Kiểm tra xem đã chọn đủ năm học và học sinh chưa rồi mới load
            if (cboHocSinh.SelectedValue is int maHS && cboHocKy.SelectedValue is int maHK)
            {
                LoadDiemVaHanhKiem(maHS, maHK);
                HienThiThongTinHocSinh(maHS);
            }
        }

        private void XuatKetQuaHocTap()
        {
            // 1. Kiểm tra xem bảng có dữ liệu không
            if (dgvKetQua.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo");
                return;
            }

            // 2. Thiết lập lưu file
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel Workbook|*.xlsx";
            sfd.FileName = "KetQua_" + lblHoTen.Text.Replace("Họ tên: ", "") + ".xlsx";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (var workbook = new XLWorkbook())
                    {
                        var worksheet = workbook.Worksheets.Add("Bảng Điểm");

                        // 3. Tiêu đề chính
                        worksheet.Cell("A1").Value = "KẾT QUẢ HỌC TẬP";
                        worksheet.Range("A1:G1").Merge().Style.Font.SetBold().Font.SetFontSize(16).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

                        // 4. Thông tin học sinh
                        worksheet.Cell("A2").Value = lblHoTen.Text;
                        worksheet.Cell("A3").Value = lblLop.Text;
                        worksheet.Cell("D2").Value = "Học kỳ: " + cboHocKy.Text;
                        worksheet.Cell("D3").Value = "Năm học: " + cboNamHoc.Text;

                        // 5. Tạo Header cho bảng
                        for (int col = 0; col < dgvKetQua.Columns.Count; col++)
                        {
                            var cell = worksheet.Cell(5, col + 1);
                            cell.Value = dgvKetQua.Columns[col].HeaderText;
                            cell.Style.Fill.BackgroundColor = XLColor.LightGray;
                            cell.Style.Font.SetBold();
                            cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        }

                        // 6. Đổ dữ liệu từ DataGridView vào
                        for (int row = 0; row < dgvKetQua.Rows.Count; row++)
                        {
                            for (int col = 0; col < dgvKetQua.Columns.Count; col++)
                            {
                                var cell = worksheet.Cell(row + 6, col + 1);
                                cell.Value = dgvKetQua.Rows[row].Cells[col].Value?.ToString();
                                cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                            }
                        }

                        // 7. Thông tin tổng kết ở cuối
                        int lastRow = dgvKetQua.Rows.Count + 7;
                        worksheet.Cell(lastRow, 1).Value = "Điểm trung bình học kỳ: " + lblDiemTBHK.Text;
                        worksheet.Cell(lastRow + 1, 1).Value = "Hạnh kiểm: " + lblHanhKiem.Text;
                        worksheet.Cell(lastRow + 2, 1).Value = "Nhận xét: " + txtNhanXet.Text;

                        // Tự động căn chỉnh độ rộng cột
                        worksheet.Columns().AdjustToContents();

                        // 8. Lưu file
                        workbook.SaveAs(sfd.FileName);
                        MessageBox.Show("Xuất file thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            XuatKetQuaHocTap();
        }
    }

}
