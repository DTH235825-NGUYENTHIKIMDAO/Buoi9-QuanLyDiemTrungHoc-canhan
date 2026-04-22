using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyDiemTrungHoc.Data
{
   
    public class Diem
    {
       
            public int DiemID { get; set; }

            public int HocSinhID { get; set; }
            public int MonHocID { get; set; }
            public int LoaiDiemID { get; set; }
            public int HocKyID { get; set; }

            public double DiemSo { get; set; }
            public DateTime NgayNhap { get; set; }

            
        public virtual HocSinh HocSinh { get; set; }
        public virtual MonHoc MonHoc { get; set; }
        public virtual HocKy HocKy { get; set; }
    }
}
