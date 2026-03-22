using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace QuanLyBanHang.Data
{
    public class PhieuNhap
    {
        [Key]
        public int MaPhieu { get; set; }
        public int MaNCC { get; set; }
        public DateTime NgayNhap { get; set; }
        public decimal TongTien { get; set; }
        public virtual NhaCungCap? NhaCungCap { get; set; } 

        // Navigation FK
        

        // Navigation collection
        public virtual ObservableCollectionListSource<PhieuNhap_ChiTiet> PhieuNhap_ChiTiets { get; } = new();
        public virtual ObservableCollectionListSource<HanSuDung> HanSuDungs { get; } = new();
    }
}
