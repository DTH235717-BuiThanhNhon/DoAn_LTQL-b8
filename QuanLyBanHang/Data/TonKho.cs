 using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyBanHang.Data
{
    public class TonKho
    {
            [Key]
            public int ID { get; set; }
            public int MaSanPham { get; set; }
            public int SoLuongTon { get; set; }
            public int SoLuongToiThieu { get; set; }
            public decimal GiaNhapGanNhat { get; set; }
            public DateTime NgayCapNhat { get; set; }


        [ForeignKey("MaSanPham")]
        public virtual SanPham SanPham { get; set; } = new SanPham();
    }
}
