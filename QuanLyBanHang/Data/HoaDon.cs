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
    public class HoaDon
    {
        [Key]
        public int ID { get; set; }
        public int MaNhanVien { get; set; }
        public int? MaKhachHang { get; set; }   // nullable: khách vãng lai
        public DateTime? NgayLap { get; set; }
        public decimal ThanhTien { get; set; }
        public string? LoaiHoaDon { get; set; }  // "Sỉ" / "Lẻ"
        public decimal ChietKhau { get; set; }  // % chiết khấu
        public decimal ThucThu { get; set; }    // TongTien sau chiết khấu
        public string? GhiChu { get; set; }

        
        public decimal? TienKhachTra { get; set; }

        [NotMapped]
        public string? TinhTrang
        {
            get
            {
                decimal tienKhachDaTra = TienKhachTra ?? 0;
                if (tienKhachDaTra == 0) return "Chưa trả";
                if (tienKhachDaTra >= ThucThu) return "Đã thanh toán đủ";
                return "Còn nợ";
            }
        }

        // Navigation FK
        [ForeignKey("MaNhanVien")]
        public virtual NhanVien? NhanVien { get; set; }

        [ForeignKey("MaKhachHang")]
        public virtual KhachHang? KhachHang { get; set; }

        // Navigation collection
        public virtual ObservableCollectionListSource<HoaDon_ChiTiet> HoaDon_ChiTiet { get; } = new();
    }
    public class DanhSachHoaDon
    {
        public int ID { get; set; }

        // Lấy từ NhanVien.HoVaTen
        public string? TenNhanVien { get; set; }

        // Lấy từ KhachHang.HoVaTen (xử lý khách vãng lai)
        public string? TenKhachHang { get; set; }

        public DateTime NgayLap { get; set; }
        public string? LoaiHoaDon { get; set; }

        // Tổng tiền gốc
        public decimal TongTien { get; set; }

        public decimal ChietKhau { get; set; }

        // Số tiền sau chiết khấu
        public decimal ThucThu { get; set; }

        public string? GhiChu { get; set; }

        // Bạn có thể thêm trường này nếu muốn hiện số lượng mặt hàng trong grid
        public int SoMatHang { get; set; }
    }

}
