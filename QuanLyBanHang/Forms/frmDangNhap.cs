using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyBanHang.Data;

namespace QuanLyBanHang.Forms
{
    public partial class frmDangNhap : Form
    {
        QLBHDbContext context = new QLBHDbContext();
        public frmDangNhap()
        {
            InitializeComponent();
        }

        private void frmDangNhap_Load(object sender, EventArgs e)
        {
            // Đưa con trỏ chuột vào ô đăng nhập ngay khi mở
            txtTenDangNhap.Focus();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string tenDangNhap = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text.Trim();

            // 1. Kiểm tra bỏ trống
            if (string.IsNullOrEmpty(tenDangNhap) || string.IsNullOrEmpty(matKhau))
            {
                MessageBox.Show("Vui lòng nhập tài khoản và mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Xác thực tài khoản
            if (context.NhanVien.Any(nv => nv.TenDangNhap == tenDangNhap && nv.MatKhau == matKhau))
            {
                // Đăng nhập thành công
                this.DialogResult = DialogResult.OK;
                this.Close(); // Đóng form đăng nhập để hiện frmMain
            }
            else
            {
                // Thông báo sai thông tin
                MessageBox.Show("Tài khoản hoặc mật khẩu không chính xác!", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMatKhau.Clear();
                txtMatKhau.Focus();
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            // Thoát ứng dụng nếu hủy đăng nhập
            Application.Exit();
        }

        private void txtMatKhau_KeyDown(object sender, KeyEventArgs e)
        {
            // Nhấn Enter ở ô mật khẩu là đăng nhập luôn
            if (e.KeyCode == Keys.Enter)
            {
                btnDangNhap_Click(sender, e);
            }
        }
    }
}