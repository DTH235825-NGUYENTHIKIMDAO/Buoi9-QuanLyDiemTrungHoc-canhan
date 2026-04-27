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
                    var gk = g.FirstOrDefault(x => x.LoaiDiemID == 4)?.DiemSo;  // Kiểm tra số 3 này
                    var ck = g.FirstOrDefault(x => x.LoaiDiemID == 5)?.DiemSo;  // Kiểm tra số 4 này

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
            // 1. Khởi tạo đường dẫn lưu file tạm
            string path = Path.Combine(Path.GetTempPath(), "PhieuKetQuaHocTap.xlsx");

            using (var workbook = new XLWorkbook())
            {
                var ws = workbook.Worksheets.Add("KetQua");

                // --- PHẦN HEADER (Tên trường & Tiêu đề) ---
                ws.Cell("A1").Value = "SỞ GIÁO DỤC VÀ ĐÀO TẠO ...........";
                ws.Cell("A2").Value = "TRƯỜNG THPT ...................................";
                ws.Range("A1:A2").Style.Font.FontSize = 10;

                var title = ws.Cell("A4");
                title.Value = "PHIẾU KẾT QUẢ HỌC TẬP";
                title.Style.Font.Bold = true;
                title.Style.Font.FontSize = 16;
                title.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                // Merge tiêu đề theo số lượng cột của Grid (ví dụ 8 cột)
                ws.Range(4, 1, 4, 8).Merge();

                // --- PHẦN THÔNG TIN HỌC SINH (Lấy từ các ComboBox trên Form) ---
                ws.Cell("A6").Value = "Họ và tên học sinh:";
                ws.Cell("B6").Value = cboHocSinh.Text; // Tên học sinh
                ws.Cell("B6").Style.Font.Bold = true;

                ws.Cell("E6").Value = "Lớp:";
                ws.Cell("F6").Value = cboLop.Text;

                ws.Cell("A7").Value = "Năm học:";
                ws.Cell("B7").Value = cboNamHoc.Text;

                ws.Cell("E7").Value = "Học kỳ:";
                ws.Cell("F7").Value = cboHocKy.Text;

                // --- PHẦN BẢNG ĐIỂM (Header bảng) ---
                int startRow = 9;
                // Tạo tiêu đề cột từ DataGridView
                for (int i = 0; i < dgvKetQua.Columns.Count; i++)
                {
                    var cell = ws.Cell(startRow, i + 1);
                    cell.Value = dgvKetQua.Columns[i].HeaderText;
                    cell.Style.Font.Bold = true;
                    cell.Style.Fill.BackgroundColor = XLColor.LightGray;
                    cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                }

                // --- ĐỔ DỮ LIỆU ĐIỂM ---
                for (int i = 0; i < dgvKetQua.Rows.Count; i++)
                {
                    for (int j = 0; j < dgvKetQua.Columns.Count; j++)
                    {
                        var cell = ws.Cell(i + startRow + 1, j + 1);
                        cell.Value = dgvKetQua.Rows[i].Cells[j].Value?.ToString();
                        cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                        // Căn giữa cho các cột điểm số
                        if (j >= 2) cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    }
                }

                // --- PHẦN TỔNG KẾT (Dưới bảng) ---
                int lastRow = dgvKetQua.Rows.Count + startRow + 2;
                ws.Cell(lastRow, 1).Value = "Điểm trung bình học kỳ:";
                ws.Cell(lastRow, 3).Value = lblDiemTBHK.Text; // Label hiện ĐTB của bạn
                ws.Cell(lastRow, 3).Style.Font.Bold = true;

                ws.Cell(lastRow + 1, 1).Value = "Hạnh kiểm:";
                ws.Cell(lastRow + 1, 3).Value = lblHanhKiem.Text;

                // --- PHẦN CHỮ KÝ ---
                int signRow = lastRow + 3;
                ws.Cell(signRow, 6).Value = "........, Ngày.... tháng.... năm 20...";
                ws.Cell(signRow, 6).Style.Font.Italic = true;

                ws.Cell(signRow + 1, 2).Value = "PHỤ HUYNH HỌC SINH";
                ws.Cell(signRow + 1, 6).Value = "GIÁO VIÊN CHỦ NHIỆM";
                ws.Range(signRow + 1, 2, signRow + 1, 3).Merge();
                ws.Range(signRow + 1, 6, signRow + 1, 8).Merge();
                ws.Range(signRow + 1, 2, signRow + 1, 8).Style.Font.Bold = true;
                ws.Range(signRow + 1, 2, signRow + 1, 8).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                // Tự động căn chỉnh độ rộng cột
                ws.Columns().AdjustToContents();

                // 2. Lưu và mở file
                workbook.SaveAs(path);
                Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvKetQua_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null) return;

            // Kiểm tra tên môn học ở dòng hiện tại
            var tenMon = dgvKetQua.Rows[e.RowIndex].Cells["TenMon"].Value?.ToString();

            // Danh sách các môn tính bằng nhận xét
            string[] monNhanXet = { "Giáo dục thể chất", "Giáo dục quốc phòng và an ninh", "Hoạt động trải nghiệm" };

            if (monNhanXet.Contains(tenMon))
            {
                // Các cột cần chuyển đổi (TX1, TX2, GK, CK, Tbm)
                string[] columnsToFormat = { "TX1", "TX2", "GK", "CK", "Tbm" };

                if (columnsToFormat.Contains(dgvKetQua.Columns[e.ColumnIndex].Name))
                {
                    if (double.TryParse(e.Value.ToString(), out double diem))
                    {
                        e.Value = (diem >= 5) ? "Đạt" : "Chưa đạt";
                        e.FormattingApplied = true;
                    }
                }
            }
        }
    }

}
