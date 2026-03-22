using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using QuanLyBanHang.Data;

namespace QuanLyBanHang.Forms
{
    public partial class frmHoaDon_ChiTiet : Form
    {
        QLBHDbContext context = new QLBHDbContext();
        List<HoaDon_ChiTiet> gioHang = new List<HoaDon_ChiTiet>();
        private int _maHoaDon = 0;

        // Constructor: Nhận ID Hóa Đơn từ form ngoài truyền vào
        public frmHoaDon_ChiTiet(int? maHD = null)
        {
            InitializeComponent();
            _maHoaDon = maHD ?? 0;
        }

        private void frmHoaDon_ChiTiet_Load(object sender, EventArgs e)
        {
            try
            {
                // Cấu hình hiển thị số
                nudTienNhan.ThousandsSeparator = true;
                nudDonGia.ThousandsSeparator = true;

                LoadDuLieuCombobox();

                // CHẾ ĐỘ XEM/SỬA: Load dữ liệu cũ lên form nếu có ID
                if (_maHoaDon > 0)
                {
                    var hd = context.HoaDon
                        .Include(x => x.HoaDon_ChiTiet)
                        .FirstOrDefault(x => x.ID == _maHoaDon);

                    if (hd != null)
                    {
                        // 1. Đổ dữ liệu vào ComboBox (Kiểm tra kỹ lưỡng tránh lỗi null)
                        if (hd.MaNhanVien > 0) cboNhanVien.SelectedValue = hd.MaNhanVien;
                        if (hd.MaKhachHang != null) cboKhachHang.SelectedValue = hd.MaKhachHang;

                        // 2. Load TextBox và Radio
                        txtGhiChuHoaDon.Text = hd.GhiChu;
                        if (hd.LoaiHoaDon == "Sỉ") rdoSi.Checked = true;
                        else rdoLe.Checked = true;

                        // 3. Load số tiền (Sử dụng Math.Max/Min để tránh lỗi vượt quá giới hạn của NumericUpDown làm văng App)
                        nudChietKhau.Value = Math.Max(nudChietKhau.Minimum, Math.Min(nudChietKhau.Maximum, hd.ChietKhau));
                        nudTienNhan.Value = Math.Max(nudTienNhan.Minimum, Math.Min(nudTienNhan.Maximum, hd.TienKhachTra ?? 0));

                        // 4. Lấy chi tiết sản phẩm và đưa lên DataGridView
                        gioHang = hd.HoaDon_ChiTiet.ToList();
                        CapNhatGioHang();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi trong quá trình tải dữ liệu hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================= LOAD DỮ LIỆU LÊN COMBOBOX =================
        void LoadDuLieuCombobox()
        {
            cboNhanVien.DisplayMember = "HoVaTen";
            cboNhanVien.ValueMember = "ID";
            cboNhanVien.DataSource = context.NhanVien.AsNoTracking().ToList();
            if (cboNhanVien.Items.Count > 0) cboNhanVien.SelectedIndex = 0;

            cboKhachHang.DisplayMember = "HoVaTen";
            cboKhachHang.ValueMember = "ID";
            cboKhachHang.DataSource = context.KhachHang.AsNoTracking().ToList();
            cboKhachHang.SelectedIndex = -1;

            cboSanPham.DisplayMember = "TenSanPham";
            cboSanPham.ValueMember = "ID";
            cboSanPham.DataSource = context.SanPham.AsNoTracking().ToList();
            cboSanPham.SelectedIndex = -1;
        }

        private void cboSanPham_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboSanPham.SelectedValue != null && int.TryParse(cboSanPham.SelectedValue.ToString(), out int maSP))
            {
                var sp = context.SanPham.Find(maSP);
                if (sp != null) nudDonGia.Value = sp.DonGia;
            }
        }

        // ================= THAO TÁC GIỎ HÀNG (DATAGRIDVIEW) =================
        private void btnThemVaoGio_Click(object sender, EventArgs e)
        {
            if (cboSanPham.SelectedValue == null) return;

            int maSP = (int)cboSanPham.SelectedValue;
            var item = gioHang.FirstOrDefault(x => x.MaSanPham == maSP);

            if (item != null)
            {
                item.SoLuongBan += (int)nudSoLuong.Value;
                item.ThanhTien = item.SoLuongBan * item.DonGiaBan;
            }
            else
            {
                gioHang.Add(new HoaDon_ChiTiet
                {
                    MaSanPham = maSP,
                    DonGiaBan = nudDonGia.Value,
                    SoLuongBan = (int)nudSoLuong.Value,
                    ThanhTien = nudDonGia.Value * nudSoLuong.Value
                });
            }
            CapNhatGioHang();
        }

        void CapNhatGioHang()
        {
            dgvChiTiet.DataSource = null;
            dgvChiTiet.DataSource = gioHang.Select(x => new
            {
                x.MaSanPham,
                TenSanPham = context.SanPham.Find(x.MaSanPham)?.TenSanPham,
                x.SoLuongBan,
                DonGiaBan = x.DonGiaBan.ToString("N0"),
                ThanhTien = x.ThanhTien.ToString("N0")
            }).ToList();

            txtTongTien.Text = gioHang.Sum(x => x.ThanhTien).ToString("N0");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvChiTiet.CurrentRow == null) return;
            int index = dgvChiTiet.CurrentRow.Index;
            if (index >= 0 && index < gioHang.Count)
            {
                gioHang.RemoveAt(index);
                CapNhatGioHang();
            }
        }

        // ================= LƯU HÓA ĐƠN =================
        private void btnLuuHoaDon_Click(object sender, EventArgs e)
        {
            if (gioHang.Count == 0)
            {
                MessageBox.Show("Vui lòng thêm ít nhất 1 sản phẩm!", "Nhắc nhở");
                return;
            }

            try
            {
                using (var db = new QLBHDbContext())
                {
                    int maNV = Convert.ToInt32(cboNhanVien.SelectedValue);
                    int? maKH = cboKhachHang.SelectedValue != null ? (int?)Convert.ToInt32(cboKhachHang.SelectedValue) : null;

                    HoaDon hd;
                    bool laThemMoi = (_maHoaDon == 0);

                    if (laThemMoi)
                    {
                        hd = new HoaDon();
                        db.HoaDon.Add(hd);
                    }
                    else
                    {
                        hd = db.HoaDon.Include(x => x.HoaDon_ChiTiet).FirstOrDefault(x => x.ID == _maHoaDon);
                        if (hd == null) return;

                        db.HoaDon_ChiTiet.RemoveRange(hd.HoaDon_ChiTiet);
                        db.SaveChanges();
                    }

                    hd.MaNhanVien = maNV;
                    if (maKH.HasValue) hd.MaKhachHang = maKH.Value;

                    if (laThemMoi) hd.NgayLap = DateTime.Now;

                    hd.LoaiHoaDon = rdoSi.Checked ? "Sỉ" : "Lẻ";
                    hd.ChietKhau = nudChietKhau.Value;
                    hd.GhiChu = txtGhiChuHoaDon.Text;

                    hd.ThanhTien = gioHang.Sum(x => x.ThanhTien);
                    hd.ThucThu = hd.ThanhTien - (hd.ThanhTien * hd.ChietKhau / 100);
                    hd.TienKhachTra = nudTienNhan.Value;

                    db.SaveChanges();

                    var gioHangDaGop = gioHang
                        .GroupBy(x => x.MaSanPham)
                        .Select(g => new
                        {
                            MaSanPham = g.Key,
                            SoLuongBan = g.Sum(x => x.SoLuongBan),
                            DonGiaBan = g.First().DonGiaBan,
                            ThanhTien = g.Sum(x => x.ThanhTien)
                        }).ToList();

                    foreach (var item in gioHangDaGop)
                    {
                        db.HoaDon_ChiTiet.Add(new HoaDon_ChiTiet
                        {
                            MaHoaDon = hd.ID,
                            MaSanPham = item.MaSanPham,
                            SoLuongBan = item.SoLuongBan,
                            DonGiaBan = item.DonGiaBan,
                            ThanhTien = item.ThanhTien
                        });
                    }

                    db.SaveChanges();

                    MessageBox.Show("Lưu hóa đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                string errorDetail = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                MessageBox.Show("Lỗi hệ thống khi lưu: \n" + errorDetail, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e) => this.Close();
    }
}