using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace QuanLyBanHang.Data
{
    public class QLBHDbContext : DbContext
    {
        public DbSet<LoaiSanPham> LoaiSanPham { get; set; }
        public DbSet<SanPham> SanPham { get; set; }
        public DbSet<NhaCungCap> NhaCungCap { get; set; }
        public DbSet<KhachHang> KhachHang { get; set; }
        public DbSet<NhanVien> NhanVien { get; set; }
        public DbSet<HoaDon> HoaDon { get; set; }
        public DbSet<HoaDon_ChiTiet> HoaDon_ChiTiet { get; set; }
        public DbSet<PhieuNhap> PhieuNhap { get; set; }
        public DbSet<PhieuNhap_ChiTiet> PhieuNhap_ChiTiet { get; set; }
        public DbSet<PhieuThuChi> PhieuThuChi { get; set; }
        public DbSet<CongNo> CongNo { get; set; }
        public DbSet<HanSuDung> HanSuDung { get; set; }
        public DbSet<TonKho> TonKho { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            if (!optionsBuilder.IsConfigured)
            {
                string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["QLBHConnection"].ConnectionString;
                optionsBuilder.UseSqlServer(connectionString);
            }
        }


        protected override void OnModelCreating(ModelBuilder mb)
        {
            base.OnModelCreating(mb);

            // ── Decimal precision ──────────────────────────────────────
            foreach (var entity in mb.Model.GetEntityTypes())
            {
                foreach (var prop in entity.GetProperties()
                    .Where(p => p.ClrType == typeof(decimal)
                             || p.ClrType == typeof(decimal?)))
                {
                    prop.SetColumnType("decimal(18,2)");
                }
            }

            // ── Primary keys ───────────────────────────────────────────
            mb.Entity<NhaCungCap>().HasKey(n => n.MaNCC);
            mb.Entity<PhieuNhap>().HasKey(p => p.MaPhieu);
            mb.Entity<PhieuThuChi>().HasKey(p => p.MaPhieu);

            // ── Bỏ qua field trùng ────────────────────────────────────
            // LoaiSanPhamID đã được xóa khỏi SanPham.cs, chỉ dùng MaLoai làm FK

            // ── SanPham ────────────────────────────────────────────────
            mb.Entity<SanPham>()
                .HasOne(s => s.LoaiSanPham)
                .WithMany(l => l.SanPham)
                .HasForeignKey(s => s.MaLoai)
                .OnDelete(DeleteBehavior.NoAction);

            mb.Entity<SanPham>()
                .HasOne(s => s.NhaCungCap)
                .WithMany(n => n.SanPhams)
                .HasForeignKey(s => s.MaNCC)

                .OnDelete(DeleteBehavior.Restrict);// ← NoAction thay vì Cascade

            // ── HoaDon ─────────────────────────────────────────────────
            mb.Entity<HoaDon>()
                .HasOne(h => h.NhanVien)
                .WithMany(nv => nv.HoaDon)
                .HasForeignKey(h => h.MaNhanVien)
                .OnDelete(DeleteBehavior.NoAction);

            mb.Entity<HoaDon>()
                .HasOne(h => h.KhachHang)
                .WithMany(kh => kh.HoaDon)
                .HasForeignKey(h => h.MaKhachHang)
                .OnDelete(DeleteBehavior.NoAction);

            // ── HoaDon_ChiTiet ─────────────────────────────────────────
            mb.Entity<HoaDon_ChiTiet>()
                .HasOne(ct => ct.HoaDon)
                .WithMany(h => h.HoaDon_ChiTiet)
                .HasForeignKey(ct => ct.MaHoaDon)
                .OnDelete(DeleteBehavior.NoAction);

            mb.Entity<HoaDon_ChiTiet>()
                .HasOne(ct => ct.SanPham)
                .WithMany(s => s.HoaDon_ChiTiets)
                .HasForeignKey(ct => ct.MaSanPham)
                .OnDelete(DeleteBehavior.NoAction);

            // ── PhieuNhap ──────────────────────────────────────────────
            mb.Entity<PhieuNhap>()
                .HasOne(p => p.NhaCungCap)
                .WithMany(n => n.PhieuNhaps)
                .HasForeignKey(p => p.MaNCC)
                .OnDelete(DeleteBehavior.NoAction);

            // ── PhieuNhap_ChiTiet ──────────────────────────────────────
            mb.Entity<PhieuNhap_ChiTiet>()
                .HasOne(ct => ct.PhieuNhap)
                .WithMany(p => p.PhieuNhap_ChiTiets)
                .HasForeignKey(ct => ct.MaPhieu)
                .OnDelete(DeleteBehavior.NoAction);

            mb.Entity<PhieuNhap_ChiTiet>()
                .HasOne(ct => ct.SanPham)
                .WithMany(s => s.PhieuNhap_ChiTiets)
                .HasForeignKey(ct => ct.MaSanPham)
                .OnDelete(DeleteBehavior.NoAction);

            // ── HanSuDung ──────────────────────────────────────────────
            mb.Entity<HanSuDung>()
                .HasOne(h => h.SanPham)
                .WithMany(s => s.HanSuDungs)
                .HasForeignKey(h => h.MaSanPham)
                .OnDelete(DeleteBehavior.NoAction);

            mb.Entity<HanSuDung>()
                .HasOne(h => h.PhieuNhap)
                .WithMany(p => p.HanSuDungs)
                .HasForeignKey(h => h.MaPhieu)
                .OnDelete(DeleteBehavior.NoAction);

            // ── CongNo ─────────────────────────────────────────────────
            mb.Entity<CongNo>()
                .HasOne(c => c.KhachHang)
                .WithMany(kh => kh.CongNos)
                .HasForeignKey(c => c.MaKhachHang)
                .OnDelete(DeleteBehavior.NoAction);

            mb.Entity<CongNo>()
                .HasOne(c => c.NhaCungCap)
                .WithMany(n => n.CongNos)
                .HasForeignKey(c => c.MaNCC)
                .OnDelete(DeleteBehavior.NoAction);

            // ── TonKho ─────────────────────────────────────────────────
            mb.Entity<TonKho>()
                .HasOne(t => t.SanPham)
                .WithMany(s => s.TonKhos)
                .HasForeignKey(t => t.MaSanPham)
                .OnDelete(DeleteBehavior.NoAction);

            // ── PhieuThuChi ────────────────────────────────────────────
            mb.Entity<PhieuThuChi>()
                .HasOne(p => p.NhanVien)
                .WithMany(nv => nv.PhieuThuChi)
                .HasForeignKey(p => p.MaNhanVien)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}