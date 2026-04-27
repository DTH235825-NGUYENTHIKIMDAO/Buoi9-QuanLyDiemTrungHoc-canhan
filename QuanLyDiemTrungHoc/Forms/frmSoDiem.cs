using Microsoft.EntityFrameworkCore;
using QuanLyDiemTrungHoc.Data;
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
using static Azure.Core.HttpHeader;
namespace QuanLyDiemTrungHoc.Forms;
using ClosedXML.Excel;
using QuanLyDiemTrungHoc.Reports;
using System.Diagnostics; // Để mở file sau khi tạo
using System.IO;


public partial class frmSoDiem : Form
{
    QLDTHDbContext context = new QLDTHDbContext();
    bool isLoaded = false; // Biến cờ để ngăn lỗi khi form đang khởi tạo
    public frmSoDiem()
    {
        InitializeComponent();
        this.DoubleBuffered = true; // Giúp vẽ giao diện mượt hơn, không bị lặp hình
                                    // Đăng ký sự kiện định dạng hiển thị để đổi số 10 -> "Đạt"
        dgvNhapDiem.CellFormatting += dgvNhapDiem_CellFormatting;
    }

    private void frmSoDiem_Load(object sender, EventArgs e)
    {
        LoadCombo();
        isLoaded = true; // Chỉ cho phép chạy LoadDiem sau khi combo đã nạp xong
        LoadDiem();
    }

    // Kiểm tra xem môn đang chọn có phải môn nhận xét không
    private bool IsMonNhanXet()
    {
        // Lấy tên môn từ ComboBox và chuyển về chữ thường để so sánh chính xác
        string tenMon = cboMonHoc.Text.ToLower();

        // Chỉ giữ lại 3 nhóm môn bạn yêu cầu
        if (tenMon.Contains("thể chất") ||
            tenMon.Contains("trải nghiệm") ||
            tenMon.Contains("địa phương"))
        {
            return true;
        }
        return false;
    }
    

    // Đặt hàm này nằm ngoài các sự kiện khác, bên trong class Form
    private void HienThiGiaoVien()
    {
        // 1. Kiểm tra điều kiện đầu vào
        if (cboLop.SelectedValue == null || cboMonHoc.SelectedValue == null)
        {
            lblGiaoVien.Text = "";
            return;
        }

        try
        {
            // 2. Lấy ID từ ComboBox (Dùng Convert cho an toàn)
            int lopID = Convert.ToInt32(cboLop.SelectedValue);
            int monID = Convert.ToInt32(cboMonHoc.SelectedValue);

            // 3. Truy vấn Database
            using (var db = new QLDTHDbContext())
            {
                var tenGiaoVien = db.PhanCongGiangDay
                    .Where(pc => pc.LopID == lopID && pc.MonHocID == monID)
                    .Select(pc => pc.GiaoVien.HoTen)
                    .FirstOrDefault();

                // 4. Hiển thị kết quả lên Label
                if (tenGiaoVien != null)
                {
                    lblGiaoVien.Text = tenGiaoVien;
                    lblGiaoVien.ForeColor = Color.Black; // Hiện tên màu đen in đậm
                }
                else
                {
                    lblGiaoVien.Text = "(Chưa có phân công)";
                    lblGiaoVien.ForeColor = Color.Red; // Hiện cảnh báo màu đỏ
                }
            }
        }
        catch
        {
            // Tránh lỗi khi dữ liệu ComboBox chưa load kịp
        }
    }
    void LoadCombo()
    {
        // Nạp Năm học
        cboNamHoc.DataSource = context.NamHoc.AsNoTracking().ToList();
        cboNamHoc.DisplayMember = "TenNamHoc";
        cboNamHoc.ValueMember = "NamHocID";

        // Nạp Học kỳ (Nạp 1 lần ở đây, không nạp trong SelectedIndexChanged)
        cboHocKy.DataSource = context.HocKy.AsNoTracking().ToList();
        cboHocKy.DisplayMember = "TenHocKy";
        cboHocKy.ValueMember = "HocKyID";

        // Nạp Môn học
        cboMonHoc.DataSource = context.MonHoc.AsNoTracking().ToList();
        cboMonHoc.DisplayMember = "TenMon";
        cboMonHoc.ValueMember = "MonHocID";

        LoadLopTheoNam();
    }

    void LoadLopTheoNam()
    {
        if (cboNamHoc.SelectedValue != null && int.TryParse(cboNamHoc.SelectedValue.ToString(), out int namID))
        {
            cboLop.DataSource = context.Lop.Where(l => l.NamHocID == namID).AsNoTracking().ToList();
            cboLop.DisplayMember = "TenLop";
            cboLop.ValueMember = "LopID";
        }
    }

    private void LoadDiem()
    {
        if (!isLoaded) return;
        if (cboLop.SelectedValue == null || cboMonHoc.SelectedValue == null || cboHocKy.SelectedValue == null) return;

        dgvNhapDiem.AutoGenerateColumns = false;

        try
        {
            int lopID = Convert.ToInt32(cboLop.SelectedValue);
            int monID = Convert.ToInt32(cboMonHoc.SelectedValue);
            int hkID = Convert.ToInt32(cboHocKy.SelectedValue);

            var dsHocSinhRaw = context.HocSinh.Where(h => h.LopID == lopID).ToList();
            var dsDiemRaw = context.Diem.Where(d => d.MonHocID == monID && d.HocKyID == hkID).ToList();

            var result = dsHocSinhRaw.Select((h, index) =>
            {
                var diemHS = dsDiemRaw.Where(d => d.HocSinhID == h.HocSinhID).ToList();

                return new DiemView
                {
                    STT = index + 1,
                    HocSinhID = h.HocSinhID,
                    HoTen = h.HoTen,
                    Mieng = diemHS.FirstOrDefault(d => d.LoaiDiemID == 1)?.DiemSo,
                    Diem15p = diemHS.FirstOrDefault(d => d.LoaiDiemID == 2)?.DiemSo,
                    GiuaKy = diemHS.FirstOrDefault(d => d.LoaiDiemID == 4)?.DiemSo,
                    CuoiKy = diemHS.FirstOrDefault(d => d.LoaiDiemID == 5)?.DiemSo,
                    NgayNhap = diemHS.Max(d => (DateTime?)d.NgayNhap)
                };
            }).ToList();

            dgvNhapDiem.DataSource = new BindingList<DiemView>(result); // Dùng BindingList để cập nhật mượt hơn
        }
        catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
    }
    private void cboNamHoc_SelectedIndexChanged(object sender, EventArgs e)
    {
        LoadLopTheoNam();
        LoadDiem();
    }

    private void cboHocKy_SelectedIndexChanged(object sender, EventArgs e)
    {
        LoadDiem();
    }

    private void cboLop_SelectedIndexChanged(object sender, EventArgs e)
    {

        LoadDiem();
        HienThiGiaoVien();
    }

    private void cboMonHoc_SelectedIndexChanged(object sender, EventArgs e)
    {

        LoadDiem();
        HienThiGiaoVien();
    }

    private void btnLuu_Click(object sender, EventArgs e)
    {
        if (cboMonHoc.SelectedValue == null || cboHocKy.SelectedValue == null) return;

        int monID = Convert.ToInt32(cboMonHoc.SelectedValue);
        int hkID = Convert.ToInt32(cboHocKy.SelectedValue);

        foreach (DataGridViewRow row in dgvNhapDiem.Rows)
        {
            if (row.IsNewRow) continue;

            int hsID = Convert.ToInt32(row.Cells["HocSinhID"].Value);

            // Cập nhật lại ID loại điểm cho chính xác với Database của bạn
            SaveDiem(hsID, monID, hkID, 1, row.Cells["Mieng"].Value);
            SaveDiem(hsID, monID, hkID, 2, row.Cells["Diem15p"].Value);
            SaveDiem(hsID, monID, hkID, 4, row.Cells["GiuaKy"].Value); // SỬA: 3 thành 4
            SaveDiem(hsID, monID, hkID, 5, row.Cells["CuoiKy"].Value);
        }
        context.SaveChanges();
        chkChoPhepSua.Checked = false;
        MessageBox.Show("Lưu điểm thành công!");
        LoadDiem();
    }

    // 3. HÀM LƯU ĐIỂM QUAN TRỌNG: XỬ LÝ CHỮ -> SỐ
    void SaveDiem(int hsID, int monID, int hkID, int loaiID, object value)
    {
        if (value == null || string.IsNullOrWhiteSpace(value.ToString())) return;

        double diemSo = 0;
        string input = value.ToString().Trim().ToUpper();

        if (IsMonNhanXet())
        {
            // Xử lý thông minh: Đ, Đạt, D -> 10 | CĐ, Chưa đạt, CD -> 0
            if (input == "Đ" || input == "ĐẠT" || input == "D" || input == "DAT")
                diemSo = 10;
            else if (input == "CĐ" || input == "CHƯA ĐẠT" || input == "CD" || input == "CHUA DAT")
                diemSo = 0;
            else
                double.TryParse(input, out diemSo);
        }
        else
        {
            // Các môn khác (Toán, Văn...) chỉ nhận số, không bị ảnh hưởng bởi logic trên
            if (!double.TryParse(input, out diemSo)) return;
        }

        var diemDb = context.Diem.FirstOrDefault(d => d.HocSinhID == hsID && d.MonHocID == monID
                                                     && d.HocKyID == hkID && d.LoaiDiemID == loaiID);
        if (diemDb != null)
        {
            diemDb.DiemSo = diemSo;
            diemDb.NgayNhap = DateTime.Now;
        }
        else
        {
            context.Diem.Add(new Diem
            {
                HocSinhID = hsID,
                MonHocID = monID,
                HocKyID = hkID,
                LoaiDiemID = loaiID,
                DiemSo = diemSo,
                NgayNhap = DateTime.Now
            });
        }
    }

    private void btnLoad_Click(object sender, EventArgs e)
    {
        LoadDiem(); // Gọi hàm tải lại điểm
    }
    private void dgvNhapDiem_CellValueChanged(object sender, DataGridViewCellEventArgs e)
    {
        if (!isLoaded || e.RowIndex < 0) return;

        string colName = dgvNhapDiem.Columns[e.ColumnIndex].Name;
        // Danh sách các cột điểm thành phần
        string[] diemCols = { "Mieng", "Diem15p", "GiuaKy", "CuoiKy" };

        if (diemCols.Contains(colName))
        {
            // Lệnh thần thánh để cập nhật TBM mà không bị treo máy
            dgvNhapDiem.InvalidateRow(e.RowIndex);
        }
    }

    private void panel1_Paint(object sender, PaintEventArgs e)
    {

    }

    private void dgvNhapDiem_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
    {
        //1.Chỉ kiểm tra các cột điểm(TX1, TX2, GK, CK)
        string[] diemCols = { "Mieng", "Diem15p", "GiuaKy", "CuoiKy" }; // Nhớ đổi tên đúng cột của bạn
        string columnName = dgvNhapDiem.Columns[e.ColumnIndex].Name;

        if (diemCols.Contains(columnName))
        {
            // 2. Lấy giá trị hiện tại của ô
            var value = dgvNhapDiem.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;

            // 3. LOGIC: Nếu ô đã có điểm (đã lưu) VÀ CheckBox chưa được tích
            if (value != null && value.ToString() != "" && !chkChoPhepSua.Checked)
            {
                e.Cancel = true; // Chặn sửa
                MessageBox.Show("Điểm này đã được lưu và khóa. Hãy tích vào 'Cho phép chỉnh sửa' nếu bạn nhập nhầm!",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }

    private void chkChoPhepSua_CheckedChanged(object sender, EventArgs e)
    {
        // Chỉ xử lý khi người dùng tích chọn (Checked = true)
        if (chkChoPhepSua.Checked)
        {
            // 1. Hiện câu hỏi xác nhận đơn giản trước
            DialogResult dr = MessageBox.Show("Hệ thống đang khóa điểm để bảo mật. Bạn có chắc chắn muốn mở khóa để chỉnh sửa không?",
                                              "Xác nhận quyền Giáo viên",
                                              MessageBoxButtons.YesNo,
                                              MessageBoxIcon.Question);

            if (dr == DialogResult.Yes)
            {
                // 2. Yêu cầu nhập mã xác nhận (Ví dụ mã là: gv123)
                // Lưu ý: Để dùng InputBox, bạn cần add Reference 'Microsoft.VisualBasic'
                string checkCode = Microsoft.VisualBasic.Interaction.InputBox("Vui lòng nhập mã xác nhận của Giáo viên để mở khóa:", "Xác minh danh tính");

                if (checkCode != "gv123") // Bạn có thể đổi mã này tùy ý
                {
                    MessageBox.Show("Mã xác nhận không đúng! Bạn không có quyền sửa điểm.", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    chkChoPhepSua.Checked = false; // Tắt tích đi
                }
                else
                {
                    MessageBox.Show("Đã mở khóa. Bạn có thể chỉnh sửa các con điểm đã lưu.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                chkChoPhepSua.Checked = false; // Người dùng chọn No thì tắt tích
            }
        }
    }

    private void btnXuat_Click(object sender, EventArgs e)
    {
        using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Excel Workbook|*.xlsx", FileName = "SoDiemChiTiet.xlsx" })
        {
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                using (var workbook = new XLWorkbook())
                {
                    var ws = workbook.Worksheets.Add("Diem");
                    // 1. Xuất tiêu đề cột
                    for (int i = 0; i < dgvNhapDiem.Columns.Count; i++)
                    {
                        ws.Cell(1, i + 1).Value = dgvNhapDiem.Columns[i].HeaderText;
                    }
                    // 2. Xuất dữ liệu
                    for (int i = 0; i < dgvNhapDiem.Rows.Count; i++)
                    {
                        for (int j = 0; j < dgvNhapDiem.Columns.Count; j++)
                        {
                            ws.Cell(i + 2, j + 1).Value = dgvNhapDiem.Rows[i].Cells[j].Value?.ToString();
                        }
                    }
                    workbook.SaveAs(sfd.FileName);
                    MessageBox.Show("Xuất file thành công!", "Thông báo");
                }
            }
        }
    }

    private void btnNhap_Click(object sender, EventArgs e)
    {
        using (OpenFileDialog ofd = new OpenFileDialog() { Filter = "Excel Workbook|*.xlsx", Title = "Chọn file bảng điểm Excel" })
        {
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (var workbook = new XLWorkbook(ofd.FileName))
                    {
                        var ws = workbook.Worksheet(1);
                        // Bỏ qua dòng tiêu đề (dòng 1), lấy từ dòng 2 trở đi
                        var rows = ws.RangeUsed().RowsUsed().Skip(1);

                        foreach (var row in rows)
                        {
                            // Giả sử cột 2 trong Excel là ID Học sinh để khớp dữ liệu
                            string idHSExcel = row.Cell(2).Value.ToString().Trim();

                            foreach (DataGridViewRow dgvRow in dgvNhapDiem.Rows)
                            {
                                if (dgvRow.IsNewRow) continue;

                                // So sánh ID trong Grid (Cột HocSinhID) với ID trong Excel
                                if (dgvRow.Cells["HocSinhID"].Value?.ToString() == idHSExcel)
                                {
                                    // Điền điểm vào các cột tương ứng theo đúng tên bạn đặt trong Design
                                    // Excel: Cột 3=TX1, 4=TX2, 5=GK, 6=CK
                                    dgvRow.Cells["TX1"].Value = row.Cell(3).Value;
                                    dgvRow.Cells["TX2"].Value = row.Cell(4).Value;
                                    dgvRow.Cells["GK"].Value = row.Cell(5).Value;
                                    dgvRow.Cells["CK"].Value = row.Cell(6).Value;

                                    // Sau khi gán giá trị, cột Tbm sẽ tự tính nếu bạn đã viết sự kiện CellValueChanged
                                    break;
                                }
                            }
                        }

                        // Quan trọng: Làm mới lại lưới để cập nhật hiển thị "Đạt/Chưa đạt" ngay lập tức
                        dgvNhapDiem.Refresh();

                        MessageBox.Show("Đã nạp dữ liệu từ Excel vào bảng thành công!\nBạn hãy kiểm tra lại và nhấn nút 'Lưu' để cập nhật vào Database.",
                                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Có lỗi xảy ra khi đọc file Excel: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }

    private void btnIn_Click(object sender, EventArgs e)
    {
        string path = Path.Combine(Path.GetTempPath(), "BanIn.xlsx");
        using (var workbook = new XLWorkbook())
        {
            var ws = workbook.Worksheets.Add("InSoDiem");
            // Ghi tiêu đề to
            var head = ws.Cell("A1");
            head.Value = "BẢNG ĐIỂM CHI TIẾT - LỚP " + cboLop.Text;
            head.Style.Font.Bold = true; head.Style.Font.FontSize = 14;
            ws.Range("A1:H1").Merge();

            // Copy dữ liệu từ Grid sang (giống hàm Xuất nhưng căn chỉnh đẹp hơn)
            for (int i = 0; i < dgvNhapDiem.Columns.Count; i++)
            {
                ws.Cell(3, i + 1).Value = dgvNhapDiem.Columns[i].HeaderText;
                ws.Cell(3, i + 1).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            }
            for (int i = 0; i < dgvNhapDiem.Rows.Count; i++)
            {
                for (int j = 0; j < dgvNhapDiem.Columns.Count; j++)
                {
                    ws.Cell(i + 4, j + 1).Value = dgvNhapDiem.Rows[i].Cells[j].Value?.ToString();
                    ws.Cell(i + 4, j + 1).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                }
            }
            ws.Columns().AdjustToContents();
            workbook.SaveAs(path);
            Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
        }

    }

    private void btnThoat_Click(object sender, EventArgs e)
    {
        this.Close();
    }

    private void dgvNhapDiem_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.Value == null) return;

        // 1. Lấy tên môn học đang chọn từ ComboBox phía trên
        string tenMon = cboMonHoc.Text.ToLower();

        // 2. Danh sách tên cột PHẢI khớp chính xác với thuộc tính "Name" trong thiết kế Grid của bạn
        // Dựa trên hình ảnh, các cột của bạn là: TX1, TX2, GK, CK, Tbm
        // Thay dòng cũ bằng dòng này:
        string[] tatCaCotDiem = { "TX1", "TX2", "GK", "CK", "Tbm", "Mieng", "Diem15p", "GiuaKy", "CuoiKy", "DiemTB" };

        var column = dgvNhapDiem.Columns[e.ColumnIndex];

        // 3. Nếu là cột điểm và thuộc 3 môn nhận xét
        if (tatCaCotDiem.Contains(column.Name))
        {
            if (tenMon.Contains("thể chất") ||
                tenMon.Contains("trải nghiệm") ||
                tenMon.Contains("địa phương"))
            {
                if (double.TryParse(e.Value.ToString(), out double diem))
                {
                    // Ép kiểu hiển thị sang Chữ
                    e.Value = (diem >= 5) ? "Đạt" : "Chưa đạt";
                    e.FormattingApplied = true;
                }
            }
            // 4. Các môn tính điểm (Toán, Văn, Lý, Hóa, Quốc phòng...) -> Giữ nguyên số
            else
            {
                if (double.TryParse(e.Value.ToString(), out double diem))
                {
                    e.Value = diem.ToString("N1"); // Định dạng 1 chữ số thập phân (ví dụ: 7.7)
                    e.FormattingApplied = true;
                }
            }
        }
    }
    
    

    private void dgvNhapDiem_DataError(object sender, DataGridViewDataErrorEventArgs e)
    {
        // Chỉ cần để trống hoặc ghi log, hộp thoại lỗi sẽ không hiện lên nữa
        e.ThrowException = false;
        e.Cancel = false;
    }

    private void dgvNhapDiem_CellParsing(object sender, DataGridViewCellParsingEventArgs e)
    {
        string[] diemCols = { "TX1", "TX2", "GK", "CK" };
        if (diemCols.Contains(dgvNhapDiem.Columns[e.ColumnIndex].Name))
        {
            if (e.Value != null)
            {
                string input = e.Value.ToString().Trim().ToUpper();
                if (input == "Đ" || input == "D")
                {
                    e.Value = 10.0; // Gán giá trị số 10 vào ô
                    e.ParsingApplied = true;
                }
                else if (input == "CD" || input == "CĐ")
                {
                    e.Value = 0.0;
                    e.ParsingApplied = true;
                }
            }
        }
    }
}

