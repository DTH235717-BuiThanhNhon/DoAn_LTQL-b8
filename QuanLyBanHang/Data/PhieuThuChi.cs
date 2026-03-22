using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyBanHang.Data
{
    public class PhieuThuChi
    {
        [Key]
        public int MaPhieu { get; set; }
        public string? LoaiPhieu { get; set; }   // "Thu" / "Chi"
        public string? DoiTuong { get; set; }    // "KhachHang" / "NCC" / "Khác"
        public int? MaDoiTuong { get; set; }    // nullable
        public string? Ten { get; set; }
        public decimal SoTien { get; set; }
        public string? NoiDung { get; set; }
        public DateTime NgayTao { get; set; }
        public int? MaNhanVien { get; set; }
        // Navigation FK
        public virtual NhanVien? NhanVien { get; set; } 
    }
}
