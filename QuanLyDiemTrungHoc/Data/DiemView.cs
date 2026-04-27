using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace QuanLyDiemTrungHoc.Data
{
    public class DiemView
    {
        public int STT { get; set; }
        public int HocSinhID { get; set; }
        public string HoTen { get; set; }

        // ĐỔI SANG KIỂU object để Grid không tự xóa chữ "Đ" khi đang gõ
        public object Mieng { get; set; }
        public object Diem15p { get; set; }
        public object GiuaKy { get; set; }
        public object CuoiKy { get; set; }

        public DateTime? NgayNhap { get; set; }

        // Cột này để hiển thị trên Grid (DataPropertyName = "DiemTB")
        // Trong file DiemView.cs
        public object DiemTB
        {
            get
            {
                double GetVal(object obj)
                {
                    if (obj == null) return -1;
                    if (double.TryParse(obj.ToString(), out double d)) return d;

                    string s = obj.ToString().Trim().ToUpper();
                    if (s == "Đ" || s == "D") return 10; // Coi "Đạt" là 10 để tính toán
                    if (s == "CĐ" || s == "CD") return 0;
                    return -1;
                }

                double m = GetVal(Mieng);
                double d15 = GetVal(Diem15p);
                double gk = GetVal(GiuaKy);
                double ck = GetVal(CuoiKy);

                // Chỉ tính trung bình khi đã có điểm cuối kỳ
                if (ck >= 0)
                {
                    double tong = Math.Max(0, m) + Math.Max(0, d15) + (Math.Max(0, gk) * 2) + (ck * 3);
                    return Math.Round(tong / 7, 1); // Trả về con số 
                }
                return null;
            }
        }
    }
}
