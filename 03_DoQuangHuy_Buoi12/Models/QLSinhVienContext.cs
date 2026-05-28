using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;

namespace _03_DoQuangHuy_Buoi12.Models
{
    public class QLSinhVienContext : DbContext
    {
        public QLSinhVienContext() : base("name=QLSinhVien")
        {
        }

        public DbSet<Khoa> Khoas { get; set; }
        public DbSet<Lop> Lops { get; set; }
        public DbSet<SinhVien> SinhViens { get; set; }
        public DbSet<MonHoc> MonHocs { get; set; }
        public DbSet<KetQua> KetQuas { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Khoa>()
                .HasKey(k => k.MaKhoa)
                .ToTable("Khoa");
            modelBuilder.Entity<Khoa>()
                .Property(k => k.MaKhoa).HasMaxLength(50);
            modelBuilder.Entity<Khoa>()
                .Property(k => k.TenKhoa).HasMaxLength(100);

            modelBuilder.Entity<Lop>()
                .HasKey(l => l.MaLop)
                .ToTable("Lop");
            modelBuilder.Entity<Lop>()
                .HasOptional(l => l.Khoa)
                .WithMany(k => k.Lops)
                .HasForeignKey(l => l.MaKhoa);

            modelBuilder.Entity<SinhVien>()
                .HasKey(sv => sv.MaSinhVien)
                .ToTable("SinhVien");
            modelBuilder.Entity<SinhVien>()
                .Property(sv => sv.HoTen).HasMaxLength(100);
            modelBuilder.Entity<SinhVien>()
                .Property(sv => sv.GioiTinh).HasMaxLength(10);
            modelBuilder.Entity<SinhVien>()
                .HasOptional(sv => sv.Lop)
                .WithMany(l => l.SinhViens)
                .HasForeignKey(sv => sv.MaLop);

            modelBuilder.Entity<MonHoc>().HasKey(m => m.MaMonHoc).ToTable("MonHoc");
            modelBuilder.Entity<MonHoc>().Property(m => m.MaMonHoc).HasMaxLength(50);
            modelBuilder.Entity<MonHoc>().Property(m => m.TenMonHoc).HasMaxLength(100);
            modelBuilder.Entity<MonHoc>().Property(m => m.TinhChat).HasMaxLength(20);

            modelBuilder.Entity<KetQua>().HasKey(kq => new
            {
                kq.MaSinhVien,
                kq.MaMonHoc,
                kq.NamHoc,
                kq.HocKy
            }).ToTable("KetQua");

            modelBuilder.Entity<KetQua>().HasRequired(kq => kq.SinhVien)
              .WithMany().HasForeignKey(kq => kq.MaSinhVien);
            modelBuilder.Entity<KetQua>().HasRequired(kq => kq.MonHoc)
              .WithMany().HasForeignKey(kq => kq.MaMonHoc);
        }
    }   
}
