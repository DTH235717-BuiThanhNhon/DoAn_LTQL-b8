using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace QuanLyBanHang.Data
{
    public class CongNo
    {
        [Key]
        public int ID { get; set; }
        public string? LoaiNo { get; set; }    // "KhachHang" / "NCC"
        public int? MaKhachHang { get; set; }
        public int? MaNCC { get; set; }
        public string? HoVaTen { get; set; }
        public string? DienThoai { get; set; }
        public decimal TongNo { get; set; }
        public decimal DaThanhToan { get; set; }
        public decimal ConLai { get; set; }   // TongNo - DaThanhToan
        public DateTime NgayCapNhat { get; set; }

        // Navigation
        public virtual KhachHang? KhachHang { get; set; }
        public virtual NhaCungCap? NhaCungCap { get; set; } 
    }
}