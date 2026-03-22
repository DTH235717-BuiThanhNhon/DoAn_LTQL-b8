using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace QuanLyBanHang.Data
{
    public class SanPham
    {
        [Key]
        public int ID { get; set; }
        public int MaLoai { get; set; }
      
        public string? TenSanPham { get; set; }
        public decimal DonGia { get; set; }
        public int SoLuong { get; set; }
        public string? HinhAnh { get; set; }
        public string? DonViTinh { get; set; }
        public decimal GiaNhap { get; set; }
        public int MaNCC { get; set; } // Khóa ngoại kết nối tới bảng Nhà Cung Cấp
        public virtual NhaCungCap? NhaCungCap { get; set; }
        public DateTime? HanSuDung { get; set; }
        // Navigation
        public virtual LoaiSanPham? LoaiSanPham { get; set; }

        // Navigation collections

        public virtual ObservableCollectionListSource<HoaDon_ChiTiet> HoaDon_ChiTiets { get; } = new();
        public virtual ObservableCollectionListSource<PhieuNhap_ChiTiet> PhieuNhap_ChiTiets { get; } = new();
        public virtual ObservableCollectionListSource<HanSuDung> HanSuDungs { get; } = new();
        public virtual ObservableCollectionListSource<TonKho> TonKhos { get; } = new();

    }
    
}
