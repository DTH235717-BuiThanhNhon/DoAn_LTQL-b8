using QuanLyBanHang.Data;
using QuanLyBanHang.Reports;
using System;
using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;
using BC = BCrypt.Net.BCrypt;

namespace QuanLyBanHang.Forms
{
    public partial class frmMain : Form
    {
        QLBHDbContext context = new QLBHDbContext();

        frmLoaiSanPham loaiSanPham = null;
        frmSanPham sanPham = null;
        frmKhachHang khachHang = null;
        frmNhanVien nhanVien = null;
        frmHoaDon hoaDon = null;
        frmDangNhap dangNhap = null;
        frmThongKeSanPham thongKeSanPham = null;
        frmThongKeDoanhThu thongKeDoanhThu = null;
        frmCongNo congNo = null;
        frmThuChi thuChi = null;
        frmTonKho tonKho = null;
        frmHanSuDung hanSuDung = null;
        frmNhaCungCap nhaCungCap = null;
        frmNhapHang nhapHang = null;

        string hoVaTenNhanVien = "";
        string quyenHanHienTai = "";

        public frmMain()
        {
            InitializeComponent();
        }

        // ======================= PHÂN QUYỀN =======================

        public void ChuaDangNhap()
        {
            mnuDangNhap.Enabled = true;
            mnuDangXuat.Enabled = false;
            mnuDoiMatKhau.Enabled = false;
            mnuLoaiSanPhamm.Enabled = false;
            mnuSanPhamm.Enabled = false;
            mnuKhachHangg.Enabled = false;
            mnuNhanVienn.Enabled = false;
            mnuNhaCungCapp.Enabled = false;
            mnuNhapHangg.Enabled = false;
            mnuHoaDonn.Enabled = false;
            mnuCongNo.Enabled = false;
            mnuThuChi.Enabled = false;
            mnuTonKho.Enabled = false;
            mnuHanSuDungg.Enabled = false;
            mnuThongKeSanPham.Enabled = false;
            mnuThongKeDoanhThu.Enabled = false;
            quyenHanHienTai = "";
            lblTrangThai.Text = "Chưa đăng nhập.";
        }

        /// <summary>Admin: toàn quyền truy cập tất cả giao diện</summary>
        public void QuyenQuanLy()
        {
            mnuDangNhap.Enabled = false;
            mnuDangXuat.Enabled = true;
            mnuDoiMatKhau.Enabled = true;
            mnuLoaiSanPhamm.Enabled = true;
            mnuSanPhamm.Enabled = true;
            mnuKhachHangg.Enabled = true;
            mnuNhanVienn.Enabled = true;
            mnuNhaCungCapp.Enabled = true;
            mnuNhapHangg.Enabled = true;
            mnuHoaDonn.Enabled = true;
            mnuCongNo.Enabled = true;
            mnuThuChi.Enabled = true;
            mnuTonKho.Enabled = true;
            mnuHanSuDungg.Enabled = true;
            mnuThongKeSanPham.Enabled = true;
            mnuThongKeDoanhThu.Enabled = true;
            quyenHanHienTai = "Admin";
            lblTrangThai.Text = "Quản lý: " + hoVaTenNhanVien;
        }

        /// <summary>
        /// Nhân viên: chỉ các chức năng bán hàng thực tế
        /// Được: Khách hàng, Hóa đơn, Tồn kho, Hạn sử dụng, Báo cáo
        /// Không được: Loại SP, Sản phẩm, Nhân viên, NCC, Nhập hàng, Công nợ, Thu chi
        /// </summary>
        public void QuyenNhanVien()
        {
            mnuDangNhap.Enabled = false;
            mnuDangXuat.Enabled = true;
            mnuDoiMatKhau.Enabled = true;
            // Không cho quản lý danh mục nội bộ
            mnuLoaiSanPhamm.Enabled = false;
            mnuSanPhamm.Enabled = false;
            mnuNhanVienn.Enabled = false;
            mnuNhaCungCapp.Enabled = false;
            mnuNhapHangg.Enabled = false;
            // Được thao tác bán hàng
            mnuKhachHangg.Enabled = true;
            mnuHoaDonn.Enabled = true;
            // Không cho xem tài chính nội bộ
            mnuCongNo.Enabled = false;
            mnuThuChi.Enabled = false;
            // Được xem kho
            mnuTonKho.Enabled = true;
            mnuHanSuDungg.Enabled = true;
            // Được xem báo cáo
            mnuThongKeSanPham.Enabled = true;
            mnuThongKeDoanhThu.Enabled = true;
            quyenHanHienTai = "NhanVien";
            lblTrangThai.Text = "Nhân viên: " + hoVaTenNhanVien;
        }

        // ======================= ĐĂNG NHẬP / ĐĂNG XUẤT =======================

        private void DangNhap()
        {
            while (true)
            {
                dangNhap = new frmDangNhap();

                if (dangNhap.ShowDialog() == DialogResult.OK)
                {
                    string tenDangNhap = dangNhap.txtTenDangNhap.Text.Trim();
                    string matKhau = dangNhap.txtMatKhau.Text.Trim();

                    var nv = context.NhanVien
                        .Where(r => r.TenDangNhap == tenDangNhap)
                        .SingleOrDefault();

                    if (nv == null)
                    {
                        MessageBox.Show("Tên đăng nhập không chính xác!", "Lỗi đăng nhập",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        continue;
                    }

                    // Hỗ trợ cả BCrypt hash lẫn plaintext (legacy)
                    bool matKhauDung = false;
                    try
                    {
                        matKhauDung = BC.Verify(matKhau, nv.MatKhau);
                    }
                    catch
                    {
                        matKhauDung = (matKhau == nv.MatKhau);
                    }

                    if (matKhauDung)
                    {
                        hoVaTenNhanVien = nv.HoVaTen;
                        if (nv.QuyenHan == "Admin")
                            QuyenQuanLy();
                        else if (nv.QuyenHan == "NhanVien")
                            QuyenNhanVien();
                        else
                            ChuaDangNhap();
                        break;
                    }
                    else
                    {
                        MessageBox.Show("Mật khẩu không chính xác!", "Lỗi đăng nhập",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        continue;
                    }
                }
                else
                {
                    ChuaDangNhap();
                    break;
                }
            }
        }

        private void đăngNhậpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DangNhap();
        }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất?", "Xác nhận đăng xuất",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                foreach (Form child in MdiChildren)
                    child.Close();
                hoVaTenNhanVien = "";
                ChuaDangNhap();
            }
        }

        private void mnuDoiMatKhau_Click(object sender, EventArgs e)
        {
            string matKhauMoi = Microsoft.VisualBasic.Interaction.InputBox(
                "Nhập mật khẩu mới:", "Đổi mật khẩu", "");
            if (string.IsNullOrWhiteSpace(matKhauMoi)) return;
            try
            {
                var nv = context.NhanVien
                    .Where(r => r.HoVaTen == hoVaTenNhanVien)
                    .SingleOrDefault();
                if (nv != null)
                {
                    nv.MatKhau = BC.HashPassword(matKhauMoi);
                    context.SaveChanges();
                    MessageBox.Show("Đổi mật khẩu thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đổi mật khẩu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ======================= QUẢN LÝ DANH MỤC =======================

        private void mnuLoaiSanPhamm_Click(object sender, EventArgs e)
        {
            if (loaiSanPham == null || loaiSanPham.IsDisposed)
            { loaiSanPham = new frmLoaiSanPham(); loaiSanPham.MdiParent = this; loaiSanPham.Show(); }
            else loaiSanPham.Activate();
        }

        private void mnuSanPhamm_Click(object sender, EventArgs e)
        {
            if (sanPham == null || sanPham.IsDisposed)
            { sanPham = new frmSanPham(); sanPham.MdiParent = this; sanPham.Show(); }
            else sanPham.Activate();
        }

        private void mnuKhachHangg_Click(object sender, EventArgs e)
        {
            if (khachHang == null || khachHang.IsDisposed)
            { khachHang = new frmKhachHang(); khachHang.MdiParent = this; khachHang.Show(); }
            else khachHang.Activate();
        }

        private void mnuNhanVienn_Click(object sender, EventArgs e)
        {
            if (nhanVien == null || nhanVien.IsDisposed)
            { nhanVien = new frmNhanVien(); nhanVien.MdiParent = this; nhanVien.Show(); }
            else nhanVien.Activate();
        }

        private void mnuNhaCungCapp_Click(object sender, EventArgs e)
        {
            if (nhaCungCap == null || nhaCungCap.IsDisposed)
            { nhaCungCap = new frmNhaCungCap(); nhaCungCap.MdiParent = this; nhaCungCap.Show(); }
            else nhaCungCap.Activate();
        }

        private void mnuNhapHangg_Click(object sender, EventArgs e)
        {
            if (nhapHang == null || nhapHang.IsDisposed)
            { nhapHang = new frmNhapHang(); nhapHang.MdiParent = this; nhapHang.Show(); }
            else nhapHang.Activate();
        }

        private void mnuHoaDonn_Click(object sender, EventArgs e)
        {
            if (hoaDon == null || hoaDon.IsDisposed)
            { hoaDon = new frmHoaDon(); hoaDon.MdiParent = this; hoaDon.Show(); }
            else hoaDon.Activate();
        }

        // ======================= TÀI CHÍNH =======================

        private void mnuCongNo_Click(object sender, EventArgs e)
        {
            if (congNo == null || congNo.IsDisposed)
            { congNo = new frmCongNo(); congNo.MdiParent = this; congNo.Show(); }
            else congNo.Activate();
        }

        private void mnuThuChi_Click(object sender, EventArgs e)
        {
            if (thuChi == null || thuChi.IsDisposed)
            { thuChi = new frmThuChi(); thuChi.MdiParent = this; thuChi.Show(); }
            else thuChi.Activate();
        }

        // ======================= KHO =======================

        private void mnuTonKho_Click(object sender, EventArgs e)
        {
            if (tonKho == null || tonKho.IsDisposed)
            { tonKho = new frmTonKho(); tonKho.MdiParent = this; tonKho.Show(); }
            else tonKho.Activate();
        }

        private void mnuHanSuDungg_Click(object sender, EventArgs e)
        {
            if (hanSuDung == null || hanSuDung.IsDisposed)
            { hanSuDung = new frmHanSuDung(); hanSuDung.MdiParent = this; hanSuDung.Show(); }
            else hanSuDung.Activate();
        }

        // ======================= BÁO CÁO - THỐNG KÊ =======================

        private void mnuThongKeSanPham_Click(object sender, EventArgs e)
        {
            if (thongKeSanPham == null || thongKeSanPham.IsDisposed)
            { thongKeSanPham = new frmThongKeSanPham(); thongKeSanPham.MdiParent = this; thongKeSanPham.Show(); }
            else thongKeSanPham.Activate();
        }

        private void mnuThongKeDoanhThu_Click(object sender, EventArgs e)
        {
            if (thongKeDoanhThu == null || thongKeDoanhThu.IsDisposed)
            { thongKeDoanhThu = new frmThongKeDoanhThu(); thongKeDoanhThu.MdiParent = this; thongKeDoanhThu.Show(); }
            else thongKeDoanhThu.Activate();
        }

        // ======================= HỆ THỐNG - TRỢ GIÚP =======================

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát phần mềm?", "Xác nhận thoát",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
                Application.Exit();
        }

        private void mnuHuongDanSuDung_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Mở tệp hướng dẫn sử dụng (HDSD.pdf)...\n\nBạn có thể code thêm Process.Start(\"HDSD.pdf\") tại đây.",
                "Hướng dẫn sử dụng", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void mnuThongTinPhanMem_Click(object sender, EventArgs e)
        {
            string thongTin = "PHẦN MỀM QUẢN LÝ BÁN HÀNG\n\n";
            thongTin += "Phiên bản: 1.0.0\n";
            thongTin += "Đồ án môn học - Khoa CNTT\n";
            thongTin += "Bản quyền © 2026\n";
            MessageBox.Show(thongTin, "Thông tin phần mềm",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void lblLienKet_Click(object sender, EventArgs e)
        {
            ProcessStartInfo info = new ProcessStartInfo();
            info.FileName = "explorer.exe";
            info.Arguments = "https://fit.agu.edu.vn";
            Process.Start(info);
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            ChuaDangNhap();
            DangNhap();
        }
    }
}
