using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace QuanLyBanHang.Data
{
    public class KhachHang
    {
        [Key]
        public int ID { get; set; }
        public string? HoVaTen { get; set; }
        public string? DienThoai { get; set; }
        public string? DiaChi { get; set; }
        public string? LoaiKhachHang { get; set; }  // "Sỉ" / "Lẻ"
        public decimal CongNo { get; set; }

        public virtual ObservableCollectionListSource<HoaDon> HoaDon { get; } = new();
        public virtual ObservableCollectionListSource<Data.CongNo> CongNos { get; } = new();
    }
}