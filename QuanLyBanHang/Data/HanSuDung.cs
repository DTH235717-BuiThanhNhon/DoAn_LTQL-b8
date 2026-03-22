using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyBanHang.Data
{
    public class HanSuDung
    {
        [Key]
        public int ID { get; set; }
        public int MaSanPham { get; set; }
        public int? MaPhieu { get; set; }
        
        public DateTime NgayHetHan { get; set; }
        public int SoLuongLo { get; set; }

        // Navigation FK
        public virtual SanPham SanPham { get; set; } = null!;
        public virtual PhieuNhap? PhieuNhap { get; set; }
    }
}
