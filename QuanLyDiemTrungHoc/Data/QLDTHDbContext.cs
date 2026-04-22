using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;



namespace QuanLyDiemTrungHoc.Data
{
    public class QLDTHDbContext : DbContext
    {
        public QLDTHDbContext() { }
        public DbSet<Lop> Lop { get; set; }
        public DbSet<HocSinh> HocSinh { get; set; }
        public DbSet<MonHoc> MonHoc { get; set; }
        public DbSet<HocKy> HocKy { get; set; }
        public DbSet<Diem> Diem { get; set; }

        public DbSet<Khoi> Khoi { get; set; }
        public DbSet<NamHoc> NamHoc { get; set; }

        public DbSet<GiaoVien> GiaoVien { get; set; }

        public DbSet<LoaiDiem> LoaiDiem { get; set; }

        public DbSet<PhanCongGiangDay> PhanCongGiangDay { get; set; }

        public virtual DbSet<DangNhap> DangNhaps { get; set; }
        public virtual DbSet<KetQuaRenLuyen> KetQuaRenLuyen { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Diem>(entity =>
            {
                entity.ToTable("Diem");
                entity.HasKey(d => d.DiemID);

                // Kết nối danh sách Diem trong HocSinh với cột HocSinhID
                entity.HasOne(d => d.HocSinh)
                      .WithMany(h => h.Diem) // Phải có (h => h.Diem) ở đây
                      .HasForeignKey(d => d.HocSinhID);

                // Kết nối danh sách Diem trong MonHoc với cột MonHocID
                entity.HasOne(d => d.MonHoc)
                      .WithMany(m => m.Diem) // Phải có (m => m.Diem) ở đây
                      .HasForeignKey(d => d.MonHocID);

                // Kết nối danh sách Diem trong HocKy với cột HocKyID
                entity.HasOne(d => d.HocKy)
                      .WithMany(hk => hk.Diem) // Phải có (hk => hk.Diem) ở đây
                      .HasForeignKey(d => d.HocKyID);
            });

            modelBuilder.Entity<PhanCongGiangDay>().HasKey(x => x.PCGDID);
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                ConfigurationManager.ConnectionStrings["QLDTHConnection"].ConnectionString
            );
        }
    }
}
