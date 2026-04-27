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
using System.Diagnostics;
using Microsoft.Reporting.WinForms;
namespace QuanLyDiemTrungHoc.Forms
{
    public partial class frmKetQuaHocTap : Form
    {
        // Khởi tạo Context để dùng xuyên suốt Form
        QLDTHDbContext context = new QLDTHDbContext();

        //khai báo biến toàn cục
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;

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
                btnXuatExcel.Visible = false;
                btnInPhieu.Visible = false;

                // Chỉ tìm học sinh khi thực sự là vai trò Học sinh
                var hs = context.HocSinh
                         .Include(x => x.Lop)
                         .ThenInclude(l => l.Khoi)
                         .FirstOrDefault(x => x.HocSinhID == MaHS_HienTai);

                if (hs != null)
                {
                    lblHoTen.Text = "Họ tên: " + hs.HoTen;
                    lblLop.Text = "Lớp: " + hs.Lop?.TenLop;
                    lblKhoi.Text = "Khối: " + hs.Lop?.Khoi?.TenKhoi;

                    lblHoTen.Visible = lblLop.Visible = lblKhoi.Visible = true;
                }
                LoadDiemVaHanhKiem(MaHS_HienTai, 1);
            }
            else // Dành cho Admin và Giáo viên
            {
                pnlFilterAdmin.Visible = true;
                btnXuatExcel.Visible = true; // Hiện lại nút cho Admin
                btnInPhieu.Visible = true;

                // Ẩn các nhãn thông tin cá nhân vì Admin sẽ chọn qua ComboBox
                lblHoTen.Visible = lblLop.Visible = lblKhoi.Visible = lblHocKy.Visible = false;

                // TUYỆT ĐỐI KHÔNG viết code liên quan đến biến 'hs' ở đây 
                // vì lúc này không có học sinh nào được chọn mặc định.
            }

        }




        private void LoadDiemVaHanhKiem(int hocSinhId, int hocKyId)
        {
            // 1. Lấy dữ liệu điểm từ Database
            var bangDiemRaw = context.Diem
                .Include(d => d.MonHoc)
                .Where(d => d.HocSinhID == hocSinhId && d.HocKyID == hocKyId)
                .ToList();

            if (bangDiemRaw.Count == 0) return;

            // 2. Nhóm và tính Trung bình môn (Tbm) cho từng môn học
            var bangDiemHienThi = bangDiemRaw
                .GroupBy(d => d.MonHoc.TenMon)
                .Select((g, index) =>
                {
                    var tx1 = g.FirstOrDefault(x => x.LoaiDiemID == 1)?.DiemSo;
                    var tx2 = g.FirstOrDefault(x => x.LoaiDiemID == 2)?.DiemSo;
                    var gk = g.FirstOrDefault(x => x.LoaiDiemID == 4)?.DiemSo;
                    var ck = g.FirstOrDefault(x => x.LoaiDiemID == 5)?.DiemSo;

                    double tbmValue = 0;
                    string tbmDisplay = "";
                    string tenMon = g.Key.ToLower();

                    // KIỂM TRA: Nếu là môn nhận xét (Thể chất, Trải nghiệm, Địa phương)
                    if (tenMon.Contains("thể chất") || tenMon.Contains("trải nghiệm") || tenMon.Contains("địa phương"))
                    {
                        tbmDisplay = ck != null ? "Đạt" : ""; // Hiển thị chữ "Đạt"
                    }
                    else // Nếu là môn tính điểm (Toán, Văn, Anh...)
                    {
                        if (ck != null)
                        {
                            tbmValue = Math.Round(((tx1 ?? 0) + (tx2 ?? 0) + (gk ?? 0) * 2 + (ck.Value) * 3) / 7, 1);
                            tbmDisplay = tbmValue.ToString("N1"); // Hiển thị số (ví dụ: 7.7)
                        }
                    }

                    return new
                    {
                        STT = index + 1,
                        TenMon = g.Key,
                        TX1 = tx1, // Bạn có thể thêm logic hiện "Đạt" ở đây nếu muốn giống hình
                        TX2 = tx2,
                        GK = gk,
                        CK = ck,
                        Tbm = tbmDisplay
                    };
                }).ToList();

            dgvKetQua.DataSource = bangDiemHienThi;

            // 3. Tính Điểm trung bình học kỳ (TbmHK) của 9 môn số
            var renLuyen = context.KetQuaRenLuyen
                .FirstOrDefault(r => r.HocSinhID == hocSinhId && r.HocKyID == hocKyId);

            if (renLuyen != null)
            {
                lblHanhKiem.Text = renLuyen.LoaiHanhKiem;
                txtNhanXet.Text = renLuyen.NhanXet;

                // LỌC CHUẨN: Chỉ lấy những môn có Tbm là con số (ví dụ 7.7, 6.9...)
                var danhSachCacConSo = bangDiemHienThi
                    .Where(x => double.TryParse(x.Tbm, out _))
                    .Select(x => double.Parse(x.Tbm))
                    .ToList();

                // 4. Hiển thị kết quả
                if (danhSachCacConSo.Count > 0)
                {
                    // Tính trung bình cộng của đúng 9 môn có số
                    // Tổng (69.7) / 9 môn = 7.7
                    double avg = danhSachCacConSo.Average();
                    lblDiemTBHK.Text = Math.Round(avg, 1).ToString("N1");
                }
                else
                {
                    lblDiemTBHK.Text = "---";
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
            // Sử dụng 'as' hoặc ép kiểu an toàn
            if (cboHocSinh.SelectedValue != null && int.TryParse(cboHocSinh.SelectedValue.ToString(), out int maHS))
            {
                if (maHS > 0)
                {
                    int maHK = (cboHocKy.SelectedValue is int hkID) ? hkID : 1;
                    HienThiThongTinHocSinh(maHS);
                    LoadDiemVaHanhKiem(maHS, maHK);
                }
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

        private void btnInPhieu_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Kiểm tra nếu chưa có ReportViewer thì tạo mới (hoặc dùng cái có sẵn)
                if (reportViewer1 == null)
                {
                    reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
                    reportViewer1.Dock = DockStyle.Fill;
                    pnlReportHost.Controls.Add(reportViewer1);
                }

                // 2. Đường dẫn đến file .rdlc bạn vừa thiết kế
                reportViewer1.LocalReport.ReportPath = Path.Combine(Application.StartupPath, "Reports", "rptPhieuLienLac.rdlc");

                // Trước khi add dữ liệu mới, hãy Clear sạch cũ
                reportViewer1.LocalReport.DataSources.Clear();

                // Nạp lại
                var rds = new Microsoft.Reporting.WinForms.ReportDataSource("DataSet1", dgvKetQua.DataSource);
                reportViewer1.LocalReport.DataSources.Add(rds);

                // 4. TRUYỀN THAM SỐ (Đây là phần giúp hiện Tên, Lớp...)
                // Đảm bảo dùng Microsoft.Reporting.WinForms để không bị gạch đỏ
                ReportParameter[] rptParams = new ReportParameter[]
               {// Đảm bảo các tên này khớp với tên ComboBox trên Form của bạn
                    new ReportParameter("pHoTen", lblHoTen.Text.Replace("Họ tên: ", "")),
                    new ReportParameter("pLop", cboLop.Text),
                    new ReportParameter("pHocKy", cboHocKy.Text),
                    new ReportParameter("pNamHoc", cboNamHoc.Text)
                };
                reportViewer1.LocalReport.SetParameters(rptParams);
                reportViewer1.RefreshReport();
                // 5. Chỉnh chế độ hiển thị cho đẹp giống hình mẫu
                reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
                reportViewer1.ZoomMode = ZoomMode.Percent;
                reportViewer1.ZoomPercent = 100;

                // 6. Làm mới và hiển thị
                reportViewer1.RefreshReport();
                pnlReportHost.Visible = true;
                pnlReportHost.BringToFront();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvKetQua_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null) return;

            // 1. Lấy tên môn học ở dòng hiện tại và chuyển về chữ thường để so sánh
            var cellTenMon = dgvKetQua.Rows[e.RowIndex].Cells["TenMon"].Value;
            if (cellTenMon == null) return;
            string tenMon = cellTenMon.ToString().ToLower();

            // 2. Danh sách các cột điểm cần xử lý
            string[] columnsToFormat = { "TX1", "TX2", "GK", "CK", "Tbm" };

            // Kiểm tra nếu cột hiện tại là cột điểm
            if (columnsToFormat.Contains(dgvKetQua.Columns[e.ColumnIndex].Name))
            {
                // 3. ĐIỀU KIỆN: Chỉ 3 môn này mới hiện chữ "Đạt/Chưa đạt"
                // Mình dùng .Contains để tránh lỗi sai lệch vài ký tự hoặc dấu phẩy
                if (tenMon.Contains("thể chất") ||
                    tenMon.Contains("trải nghiệm") ||
                    tenMon.Contains("địa phương"))
                {
                    if (double.TryParse(e.Value.ToString(), out double diem))
                    {
                        e.Value = (diem >= 5) ? "Đạt" : "Chưa đạt";
                        e.FormattingApplied = true;
                    }
                }
                // 4. MÔN QUỐC PHÒNG VÀ CÁC MÔN CÒN LẠI: Hiện số
                else
                {
                    if (double.TryParse(e.Value.ToString(), out double diem))
                    {
                        // Làm tròn 1 chữ số thập phân cho các môn tính điểm
                        e.Value = diem.ToString("N1");
                        e.FormattingApplied = true;
                    }
                }
            }
        }
    }
}
