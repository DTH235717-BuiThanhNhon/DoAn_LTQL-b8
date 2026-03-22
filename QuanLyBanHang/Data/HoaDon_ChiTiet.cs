using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyBanHang.Data
{
    public class HoaDon_ChiTiet
    {
        [Key]
        public int ID { get; set; }
        public int MaHoaDon { get; set; }
        public int MaSanPham { get; set; }
        public decimal DonGiaBan { get; set; }
        public int SoLuongBan { get; set; }
        public decimal ThanhTien { get; set; }  // DonGiaBan * SoLuongBan

        // Navigation FK
        [ForeignKey("MaHoaDon")]
        public virtual HoaDon? HoaDon { get; set; }

        [ForeignKey("MaSanPham")]
        public virtual SanPham? SanPham { get; set; }
    }
    public class DanhSachHoaDon_ChiTiet
    {
        public int ID { get; set; }
        public int HoaDonID { get; set; }
        public int SanPhamID { get; set; }
        public string? TenSanPham { get; set; }
        public short SoLuongBan { get; set; } // Ép kiểu short theo yêu cầu của DataTable trong Report
        public decimal DonGiaBan { get; set; }
        public decimal ThanhTien { get; set; }
    }
}