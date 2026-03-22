using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace QuanLyBanHang.Data
{
    public class NhaCungCap
    {
        [Key]
        public int MaNCC { get; set; }
        public string? TenNCC { get; set; }
        public string? DiaChi { get; set; }
        public string? SoDienThoai { get; set; }
        public string? TrangThai { get; set; }  // "Hoạt động" / "Ngừng"
        public virtual ObservableCollectionListSource<SanPham> SanPhams { get; } = new();
        public virtual ObservableCollectionListSource<PhieuNhap> PhieuNhaps { get; } = new();
        public virtual ObservableCollectionListSource<CongNo> CongNos { get; } = new();

    }
}
