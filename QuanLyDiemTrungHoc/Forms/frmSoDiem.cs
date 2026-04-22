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
using Microsoft.EntityFrameworkCore;
using QuanLyDiemTrungHoc.Data;
namespace QuanLyDiemTrungHoc.Forms;
using ClosedXML.Excel;
using System.IO;
using System.Diagnostics; // Để mở file sau khi tạo


public partial class frmSoDiem : Form
{
    QLDTHDbContext context = new QLDTHDbContext();
    bool isLoaded = false; // Biến cờ để ngăn lỗi khi form đang khởi tạo
    public frmSoDiem()
    {
        InitializeComponent();
        this.DoubleBuffered = true; // Giúp vẽ giao diện mượt hơn, không bị lặp hình
    }

    private void frmSoDiem_Load(object sender, EventArgs e)
    {
        LoadCombo();
        isLoaded = true; // Chỉ cho phép chạy LoadDiem sau khi combo đã nạp xong
        LoadDiem();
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
        if (!isLoaded) return; // Chặn lỗi Null khi form mới hiện
        if (cboLop.SelectedValue == null || cboMonHoc.SelectedValue == null || cboHocKy.SelectedValue == null) return;
        // Tắt chế độ tự sinh cột để dùng các cột bạn đã tạo sẵn trong Designer
        dgvNhapDiem.AutoGenerateColumns = false;

        try
        {
            int lopID = Convert.ToInt32(cboLop.SelectedValue);
            int monID = Convert.ToInt32(cboMonHoc.SelectedValue);
            int hkID = Convert.ToInt32(cboHocKy.SelectedValue);
            // BƯỚC 1: Lấy danh sách học sinh của lớp đó về RAM (.ToList)
            var dsHocSinhRaw = context.HocSinh
                .Where(h => h.LopID == lopID)
                .ToList();

            // BƯỚC 2: Lấy TOÀN BỘ điểm của môn/học kỳ đó về RAM (.ToList)
            var dsDiemRaw = context.Diem
                .Where(d => d.MonHocID == monID && d.HocKyID == hkID)
                .ToList();

            // BƯỚC 3: Kết hợp dữ liệu và tính toán Tbm
            var result = dsHocSinhRaw.Select((h, index) =>
            {
                // Lấy điểm thô (giữ nguyên kiểu double?, không ép về 0 ở đây để dễ nhập liệu)
                double? m = dsDiemRaw.FirstOrDefault(d => d.HocSinhID == h.HocSinhID && d.LoaiDiemID == 1)?.DiemSo;
                double? d15 = dsDiemRaw.FirstOrDefault(d => d.HocSinhID == h.HocSinhID && d.LoaiDiemID == 2)?.DiemSo;
                double? gk = dsDiemRaw.FirstOrDefault(d => d.HocSinhID == h.HocSinhID && d.LoaiDiemID == 4)?.DiemSo;
                double? ck = dsDiemRaw.FirstOrDefault(d => d.HocSinhID == h.HocSinhID && d.LoaiDiemID == 5)?.DiemSo;

                string tbmDisplay = "";
                // Chỉ tính trung bình khi điểm Cuối kỳ có giá trị (ck != null)
                if (ck.HasValue && ck.Value > 0)
                {
                    double tong = (m ?? 0) + (d15 ?? 0) + (gk ?? 0) * 2 + (ck.Value * 3);
                    tbmDisplay = Math.Round(tong / 7, 1).ToString();
                }
                var ngayCapNhat = dsDiemRaw
                    .Where(d => d.HocSinhID == h.HocSinhID)
                    .Max(d => (DateTime?)d.NgayNhap); // Lấy ngày lớn nhất
                return new DiemView
                {
                    STT = index + 1,
                    HocSinhID = h.HocSinhID,
                    HoTen = h.HoTen,
                    // TRẢ VỀ KIỂU SỐ ĐỂ ĐƯỢC NHẬP LẠI (Không dùng .ToString() ở đây)
                    Mieng = m,
                    Diem15p = d15,
                    GiuaKy = gk,
                    CuoiKy = ck,
                    NgayNhap = ngayCapNhat

                };
            }).ToList();

            dgvNhapDiem.DataSource = result;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi load điểm: " + ex.Message);
        }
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

            // Phải dùng đúng tên thuộc tính trong Class DiemView hoặc Name trong Designer
            int hsID = Convert.ToInt32(row.Cells["HocSinhID"].Value);

            // Thay "TX1", "TX2" thành tên cột thực tế bạn đã đặt
            SaveDiem(hsID, monID, hkID, 1, row.Cells["Mieng"].Value);   // Cột Miệng
            SaveDiem(hsID, monID, hkID, 2, row.Cells["Diem15p"].Value); // Cột 15 Phút
            SaveDiem(hsID, monID, hkID, 4, row.Cells["GiuaKy"].Value); // Cột Giữa Kỳ
            SaveDiem(hsID, monID, hkID, 5, row.Cells["CuoiKy"].Value); // Cột Cuối Kỳ
        }
        context.SaveChanges();
        chkChoPhepSua.Checked = false; // Tự động khóa sổ điểm lại
        MessageBox.Show("Lưu điểm thành công!");
        LoadDiem(); // Làm mới lại dữ liệu sau khi lưu để cập nhật Tbm và ngày nhập mới nhất    
    }

    void SaveDiem(int hsID, int monID, int hkID, int loaiID, object value)
    {
        if (value == null || string.IsNullOrWhiteSpace(value.ToString())) return;

        double diemSo = Convert.ToDouble(value);

        var diemDb = context.Diem.FirstOrDefault(d => d.HocSinhID == hsID && d.MonHocID == monID
                                                 && d.HocKyID == hkID && d.LoaiDiemID == loaiID);

        if (diemDb != null)
        {
            // Nếu đã có điểm: Cập nhật điểm và cập nhật NGÀY MỚI
            diemDb.DiemSo = diemSo;
            diemDb.NgayNhap = DateTime.Now; // <--- THÊM Ở ĐÂY
        }
        else
        {
            // Nếu chưa có điểm: Thêm mới và gán NGÀY HIỆN TẠI
            context.Diem.Add(new Diem
            {
                HocSinhID = hsID,
                MonHocID = monID,
                HocKyID = hkID,
                LoaiDiemID = loaiID,
                DiemSo = diemSo,
                NgayNhap = DateTime.Now // <--- THÊM Ở ĐÂY
            });
        }
    }
    private void btnLoad_Click(object sender, EventArgs e)
    {
        LoadDiem();
        HienThiGiaoVien();
    }

    private void dgvNhapDiem_CellValueChanged(object sender, DataGridViewCellEventArgs e)
    {
        // Nếu bạn vừa nhập vào cột điểm bất kỳ, hãy làm mới Grid để hiện Tbm mới
        if (e.RowIndex >= 0)
        {
            dgvNhapDiem.Refresh();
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
        using (OpenFileDialog ofd = new OpenFileDialog() { Filter = "Excel Workbook|*.xlsx" })
        {
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                using (var workbook = new XLWorkbook(ofd.FileName))
                {
                    var ws = workbook.Worksheet(1);
                    var rows = ws.RangeUsed().RowsUsed().Skip(1); // Bỏ qua dòng tiêu đề

                    foreach (var row in rows)
                    {
                        // Giả sử cột 2 trong file Excel là Mã HS
                        string maHSExcel = row.Cell(2).Value.ToString();

                        foreach (DataGridViewRow dgvRow in dgvNhapDiem.Rows)
                        {
                            if (dgvRow.Cells["MaHS"].Value?.ToString() == maHSExcel)
                            {
                                // Điền điểm vào các cột tương ứng (TX1 là cột 3, TX2 là 4...)
                                dgvRow.Cells["TX1"].Value = row.Cell(3).Value;
                                dgvRow.Cells["TX2"].Value = row.Cell(4).Value;
                                dgvRow.Cells["GK"].Value = row.Cell(5).Value;
                                dgvRow.Cells["CK"].Value = row.Cell(6).Value;
                                break;
                            }
                        }
                    }
                    MessageBox.Show("Đã nạp dữ liệu từ Excel vào bảng. Nhớ nhấn 'Lưu' để cập nhật Database!");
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
}

