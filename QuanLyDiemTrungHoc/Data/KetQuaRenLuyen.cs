using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyDiemTrungHoc.Data
{
    [Table("Ketquarenluyen")]
    public class KetQuaRenLuyen
    {
        [Key]
        public int KQRLID { get; set; }

        public int HocSinhID { get; set; }

        public int HocKyID { get; set; }

        [StringLength(50)]
        public string LoaiHanhKiem { get; set; }

        [StringLength(255)]
        public string NhanXet { get; set; }

        // Liên kết (Navigation Properties) để LINQ có thể truy cập dữ liệu liên quan
        [ForeignKey("HocSinhID")]
        public virtual HocSinh HocSinh { get; set; }

        [ForeignKey("HocKyID")]
        public virtual HocKy HocKy { get; set; }
    }
}
