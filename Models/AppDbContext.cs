using System;
using Microsoft.EntityFrameworkCore;

namespace TuVanTrucTuyen.Models;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<ChuyenGia> ChuyenGia { get; set; }
    public DbSet<DanhGia> DanhGia { get; set; }
    public DbSet<DichVu> DichVus { get; set; }
    public DbSet<HoTroKhachHang> HoTroKhachHang { get; set; }
    public DbSet<NguoiDung> NguoiDung { get; set; }
    public DbSet<ThanhToan> ThanhToan { get; set; }
    public DbSet<TinNhan> TinNhan { get; set; }
    public DbSet<TuVan> TuVan { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Server=DESKTOP-S3N6LFM;Database=TuVanTruTuyen;Trusted_Connection=True;TrustServerCertificate=True;");

protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<NguoiDung>().ToTable("NguoiDung"); // Đảm bảo đúng tên bảng
    modelBuilder.Entity<ChuyenGia>().ToTable("ChuyenGia");
    modelBuilder.Entity<DanhGia>().ToTable("DanhGia");
    modelBuilder.Entity<DichVu>().ToTable("DichVu");
    modelBuilder.Entity<HoTroKhachHang>().ToTable("HoTroKhachHang");
    modelBuilder.Entity<ThanhToan>().ToTable("ThanhToan");
    modelBuilder.Entity<TinNhan>().ToTable("TinNhan");
    modelBuilder.Entity<TuVan>().ToTable("TuVan");
}

}