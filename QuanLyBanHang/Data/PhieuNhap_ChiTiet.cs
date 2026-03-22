using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyBanHang.Data
{
    public class PhieuNhap_ChiTiet
    {
        [Key]
        public int ID { get; set; }
        public int MaPhieu { get; set; }
        public int MaSanPham { get; set; }
        public int SoLuong { get; set; }
        public decimal GiaNhap { get; set; }
        public decimal ThanhTien { get; set; }  // SoLuong * GiaNhap

        // Navigation FK
        public virtual PhieuNhap? PhieuNhap { get; set; } 
        public virtual SanPham? SanPham { get; set; } 
    }
}
