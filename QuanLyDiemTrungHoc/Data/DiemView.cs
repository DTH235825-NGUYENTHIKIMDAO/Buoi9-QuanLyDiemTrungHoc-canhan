using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyDiemTrungHoc.Data
{
   public class DiemView
    {
        public int STT { get; set; } // Thêm STT
       
        public int HocSinhID { get; set; }
        public string HoTen { get; set; }

        public double? Mieng { get; set; }
        public double? Diem15p { get; set; }
        public double? GiuaKy { get; set; }
        public double? CuoiKy { get; set; }

       // ngày nhập
        public DateTime? NgayNhap { get; set; }
        // Tbm sẽ tự tính toán dựa trên các giá trị trên
        public string DiemTB
        {
            get
            {
                // Chỉ tính khi có điểm Cuối kỳ và điểm này > 0
                if (CuoiKy.HasValue && CuoiKy.Value > 0)
                {
                    double tong = (Mieng ?? 0) + (Diem15p ?? 0) + (GiuaKy ?? 0) * 2 + (CuoiKy.Value * 3);
                    return Math.Round(tong / 7, 1).ToString();
                }
                return "";
            }
        }
    }
}
