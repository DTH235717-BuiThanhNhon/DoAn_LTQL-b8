namespace QuanLyBanHang.Forms
{
    partial class frmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            menuStrip = new MenuStrip();
            mnuHeThong = new ToolStripMenuItem();
            mnuDangNhap = new ToolStripMenuItem();
            mnuDangXuat = new ToolStripMenuItem();
            mnuDoiMatKhau = new ToolStripMenuItem();
            mnuThoat = new ToolStripMenuItem();
            mnuQuanLy = new ToolStripMenuItem();
            mnuSanPhamm = new ToolStripMenuItem();
            mnuLoaiSanPhamm = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            mnuKhachHangg = new ToolStripMenuItem();
            mnuNhanVienn = new ToolStripMenuItem();
            mnuNhaCungCapp = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            mnuNhapHangg = new ToolStripMenuItem();
            toolStripSeparator3 = new ToolStripSeparator();
            mnuHoaDonn = new ToolStripMenuItem();
            tàiChínhToolStripMenuItem = new ToolStripMenuItem();
            mnuCongNo = new ToolStripMenuItem();
            mnuThuChi = new ToolStripMenuItem();
            khoToolStripMenuItem = new ToolStripMenuItem();
            mnuTonKho = new ToolStripMenuItem();
            mnuHanSuDungg = new ToolStripMenuItem();
            báoCáoThốngKêToolStripMenuItem = new ToolStripMenuItem();
            mnuThongKeSanPham = new ToolStripMenuItem();
            mnuThongKeDoanhThu = new ToolStripMenuItem();
            trợGiúpToolStripMenuItem = new ToolStripMenuItem();
            hướngDẫnSửDụngCtrlF1ToolStripMenuItem = new ToolStripMenuItem();
            thôngTinPhầnMềmToolStripMenuItem = new ToolStripMenuItem();
            trợGiúpToolStripMenuItem1 = new ToolStripMenuItem();
            mnuLoaiSanPham = new ToolStripMenuItem();
            mnuKhachHang = new ToolStripMenuItem();
            mnuNhanVien = new ToolStripMenuItem();
            mnuHoaDon = new ToolStripMenuItem();
            mnuHanSuDung = new ToolStripMenuItem();
            lblTrangThai = new ToolStripStatusLabel();
            statusStrip = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            lblLienKet = new ToolStripStatusLabel();
            mnuNhaCungCap = new ToolStripMenuItem();
            menuStrip.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.ImageScalingSize = new Size(20, 20);
            menuStrip.Items.AddRange(new ToolStripItem[] { mnuHeThong, mnuQuanLy, tàiChínhToolStripMenuItem, khoToolStripMenuItem, báoCáoThốngKêToolStripMenuItem, trợGiúpToolStripMenuItem });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Padding = new Padding(7, 3, 0, 3);
            menuStrip.Size = new Size(914, 30);
            menuStrip.TabIndex = 1;
            menuStrip.Text = "menuStrip1";
            // 
            // mnuHeThong
            // 
            mnuHeThong.DropDownItems.AddRange(new ToolStripItem[] { mnuDangNhap, mnuDangXuat, mnuDoiMatKhau, mnuThoat });
            mnuHeThong.Name = "mnuHeThong";
            mnuHeThong.Size = new Size(88, 24);
            mnuHeThong.Text = "Hệ Thống";
            // 
            // mnuDangNhap
            // 
            mnuDangNhap.Name = "mnuDangNhap";
            mnuDangNhap.Size = new Size(242, 26);
            mnuDangNhap.Text = "Đăng nhập...";
            mnuDangNhap.Click += đăngNhậpToolStripMenuItem_Click;
            // 
            // mnuDangXuat
            // 
            mnuDangXuat.Name = "mnuDangXuat";
            mnuDangXuat.Size = new Size(242, 26);
            mnuDangXuat.Text = "Đăng xuất...";
            mnuDangXuat.Click += mnuDangXuat_Click;
            // 
            // mnuDoiMatKhau
            // 
            mnuDoiMatKhau.Name = "mnuDoiMatKhau";
            mnuDoiMatKhau.Size = new Size(242, 26);
            mnuDoiMatKhau.Text = "Đổi mật khẩu...";
            // 
            // mnuThoat
            // 
            mnuThoat.Name = "mnuThoat";
            mnuThoat.Size = new Size(242, 26);
            mnuThoat.Text = "Thoát                 Alt+F4";
            mnuThoat.Click += mnuThoat_Click;
            // 
            // mnuQuanLy
            // 
            mnuQuanLy.DropDownItems.AddRange(new ToolStripItem[] { mnuSanPhamm, mnuLoaiSanPhamm, toolStripSeparator1, mnuKhachHangg, mnuNhanVienn, mnuNhaCungCapp, toolStripSeparator2, mnuNhapHangg, toolStripSeparator3, mnuHoaDonn });
            mnuQuanLy.Name = "mnuQuanLy";
            mnuQuanLy.Size = new Size(73, 24);
            mnuQuanLy.Text = "Quản lý";
            // 
            // mnuSanPhamm
            // 
            mnuSanPhamm.Name = "mnuSanPhamm";
            mnuSanPhamm.Size = new Size(225, 26);
            mnuSanPhamm.Text = "Sản phẩm...";
            mnuSanPhamm.Click += mnuSanPhamm_Click;
            // 
            // mnuLoaiSanPhamm
            // 
            mnuLoaiSanPhamm.Name = "mnuLoaiSanPhamm";
            mnuLoaiSanPhamm.Size = new Size(225, 26);
            mnuLoaiSanPhamm.Text = "Loại sản phẩm...";
            mnuLoaiSanPhamm.Click += mnuLoaiSanPhamm_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(222, 6);
            // 
            // mnuKhachHangg
            // 
            mnuKhachHangg.Name = "mnuKhachHangg";
            mnuKhachHangg.Size = new Size(225, 26);
            mnuKhachHangg.Text = "Khách hàng...";
            mnuKhachHangg.Click += mnuKhachHangg_Click;
            // 
            // mnuNhanVienn
            // 
            mnuNhanVienn.Name = "mnuNhanVienn";
            mnuNhanVienn.Size = new Size(225, 26);
            mnuNhanVienn.Text = "Nhân viên";
            mnuNhanVienn.Click += mnuNhanVienn_Click;
            // 
            // mnuNhaCungCapp
            // 
            mnuNhaCungCapp.Name = "mnuNhaCungCapp";
            mnuNhaCungCapp.Size = new Size(225, 26);
            mnuNhaCungCapp.Text = "Nhà cung cấp";
            mnuNhaCungCapp.Click += mnuNhaCungCapp_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(222, 6);
            // 
            // mnuNhapHangg
            // 
            mnuNhapHangg.Name = "mnuNhapHangg";
            mnuNhapHangg.Size = new Size(225, 26);
            mnuNhapHangg.Text = "Nhập hàng";
            mnuNhapHangg.Click += mnuNhapHangg_Click;
            // 
            // toolStripSeparator3
            // 
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Size = new Size(222, 6);
            // 
            // mnuHoaDonn
            // 
            mnuHoaDonn.Name = "mnuHoaDonn";
            mnuHoaDonn.Size = new Size(225, 26);
            mnuHoaDonn.Text = "Hóa đơn bán hàng...";
            mnuHoaDonn.Click += mnuHoaDonn_Click;
            // 
            // tàiChínhToolStripMenuItem
            // 
            tàiChínhToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mnuCongNo, mnuThuChi });
            tàiChínhToolStripMenuItem.Name = "tàiChínhToolStripMenuItem";
            tàiChínhToolStripMenuItem.Size = new Size(80, 24);
            tàiChínhToolStripMenuItem.Text = "Tài chính";
            // 
            // mnuCongNo
            // 
            mnuCongNo.Name = "mnuCongNo";
            mnuCongNo.Size = new Size(218, 26);
            mnuCongNo.Text = "Công nợ..";
            mnuCongNo.Click += mnuCongNo_Click;
            // 
            // mnuThuChi
            // 
            mnuThuChi.Name = "mnuThuChi";
            mnuThuChi.Size = new Size(218, 26);
            mnuThuChi.Text = "Thu chi hằng ngày..";
            mnuThuChi.Click += mnuThuChi_Click;
            // 
            // khoToolStripMenuItem
            // 
            khoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mnuTonKho, mnuHanSuDungg });
            khoToolStripMenuItem.Name = "khoToolStripMenuItem";
            khoToolStripMenuItem.Size = new Size(49, 24);
            khoToolStripMenuItem.Text = "Kho";
            // 
            // mnuTonKho
            // 
            mnuTonKho.Name = "mnuTonKho";
            mnuTonKho.Size = new Size(185, 26);
            mnuTonKho.Text = "Tồn kho..";
            mnuTonKho.Click += mnuTonKho_Click;
            // 
            // mnuHanSuDungg
            // 
            mnuHanSuDungg.Name = "mnuHanSuDungg";
            mnuHanSuDungg.Size = new Size(185, 26);
            mnuHanSuDungg.Text = "Hạn sử dụng...";
            mnuHanSuDungg.Click += mnuHanSuDungg_Click;
            // 
            // báoCáoThốngKêToolStripMenuItem
            // 
            báoCáoThốngKêToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mnuThongKeSanPham, mnuThongKeDoanhThu });
            báoCáoThốngKêToolStripMenuItem.Name = "báoCáoThốngKêToolStripMenuItem";
            báoCáoThốngKêToolStripMenuItem.Size = new Size(144, 24);
            báoCáoThốngKêToolStripMenuItem.Text = "Báo cáo-Thống kê";
            // 
            // mnuThongKeSanPham
            // 
            mnuThongKeSanPham.Name = "mnuThongKeSanPham";
            mnuThongKeSanPham.Size = new Size(230, 26);
            mnuThongKeSanPham.Text = "Thống kế sản phẩm..";
            mnuThongKeSanPham.Click += mnuThongKeSanPham_Click;
            // 
            // mnuThongKeDoanhThu
            // 
            mnuThongKeDoanhThu.Name = "mnuThongKeDoanhThu";
            mnuThongKeDoanhThu.Size = new Size(230, 26);
            mnuThongKeDoanhThu.Text = "Thống kê doanh thu..";
            mnuThongKeDoanhThu.Click += mnuThongKeDoanhThu_Click;
            // 
            // trợGiúpToolStripMenuItem
            // 
            trợGiúpToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { hướngDẫnSửDụngCtrlF1ToolStripMenuItem, thôngTinPhầnMềmToolStripMenuItem, trợGiúpToolStripMenuItem1 });
            trợGiúpToolStripMenuItem.Name = "trợGiúpToolStripMenuItem";
            trợGiúpToolStripMenuItem.Size = new Size(78, 24);
            trợGiúpToolStripMenuItem.Text = "Trợ giúp";
            // 
            // hướngDẫnSửDụngCtrlF1ToolStripMenuItem
            // 
            hướngDẫnSửDụngCtrlF1ToolStripMenuItem.Name = "hướngDẫnSửDụngCtrlF1ToolStripMenuItem";
            hướngDẫnSửDụngCtrlF1ToolStripMenuItem.Size = new Size(276, 26);
            hướngDẫnSửDụngCtrlF1ToolStripMenuItem.Text = "Hướng dẫn sử dụng Ctrl+F1";
            hướngDẫnSửDụngCtrlF1ToolStripMenuItem.Click += mnuHuongDanSuDung_Click;
            // 
            // thôngTinPhầnMềmToolStripMenuItem
            // 
            thôngTinPhầnMềmToolStripMenuItem.Name = "thôngTinPhầnMềmToolStripMenuItem";
            thôngTinPhầnMềmToolStripMenuItem.Size = new Size(276, 26);
            thôngTinPhầnMềmToolStripMenuItem.Text = "Thông tin phần mềm...";
            thôngTinPhầnMềmToolStripMenuItem.Click += mnuThongTinPhanMem_Click;
            // 
            // trợGiúpToolStripMenuItem1
            // 
            trợGiúpToolStripMenuItem1.Name = "trợGiúpToolStripMenuItem1";
            trợGiúpToolStripMenuItem1.Size = new Size(276, 26);
            trợGiúpToolStripMenuItem1.Text = "Trợ giúp";
            // 
            // mnuLoaiSanPham
            // 
            mnuLoaiSanPham.Name = "mnuLoaiSanPham";
            mnuLoaiSanPham.Size = new Size(32, 19);
            // 
            // mnuKhachHang
            // 
            mnuKhachHang.Name = "mnuKhachHang";
            mnuKhachHang.Size = new Size(32, 19);
            // 
            // mnuNhanVien
            // 
            mnuNhanVien.Name = "mnuNhanVien";
            mnuNhanVien.Size = new Size(225, 26);
            mnuNhanVien.Text = "Nhân viên...";
            // 
            // mnuHoaDon
            // 
            mnuHoaDon.Name = "mnuHoaDon";
            mnuHoaDon.Size = new Size(32, 19);
            // 
            // mnuHanSuDung
            // 
            mnuHanSuDung.Name = "mnuHanSuDung";
            mnuHanSuDung.Size = new Size(32, 19);
            // 
            // lblTrangThai
            // 
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(118, 20);
            lblTrangThai.Text = "Chưa đăng nhập";
            // 
            // statusStrip
            // 
            statusStrip.ImageScalingSize = new Size(20, 20);
            statusStrip.Items.AddRange(new ToolStripItem[] { lblTrangThai, toolStripStatusLabel1, lblLienKet });
            statusStrip.Location = new Point(0, 574);
            statusStrip.Name = "statusStrip";
            statusStrip.Padding = new Padding(1, 0, 16, 0);
            statusStrip.Size = new Size(914, 26);
            statusStrip.TabIndex = 2;
            statusStrip.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(701, 20);
            toolStripStatusLabel1.Spring = true;
            // 
            // lblLienKet
            // 
            lblLienKet.IsLink = true;
            lblLienKet.Name = "lblLienKet";
            lblLienKet.Size = new Size(78, 20);
            lblLienKet.Text = "@2024 FIT";
            // 
            // mnuNhaCungCap
            // 
            mnuNhaCungCap.Name = "mnuNhaCungCap";
            mnuNhaCungCap.Size = new Size(32, 19);
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(914, 600);
            Controls.Add(statusStrip);
            Controls.Add(menuStrip);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip;
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lí bán hàng";
            WindowState = FormWindowState.Maximized;
            Load += frmMain_Load;
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip;
        private ToolStripMenuItem mnuHeThong;
        private ToolStripMenuItem mnuDangNhap;
        private ToolStripMenuItem mnuDangXuat;
        private ToolStripMenuItem mnuDoiMatKhau;
        private ToolStripMenuItem mnuThoat;
        private ToolStripMenuItem mnuQuanLy;
        private ToolStripMenuItem mnuLoaiSanPham;
        private ToolStripMenuItem mnuHangSanXuat;
        private ToolStripMenuItem mnuSanPham;
        private ToolStripMenuItem mnuKhachHang;
        private ToolStripMenuItem mnuNhanVien;
        private ToolStripMenuItem mnuHoaDon;
        private ToolStripStatusLabel lblTrangThai;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private ToolStripStatusLabel lblLienKet;
        private ToolStripMenuItem tàiChínhToolStripMenuItem;
        private ToolStripMenuItem côngNợToolStripMenuItem;
        private ToolStripMenuItem thuChiHằngNgàyToolStripMenuItem;
        private ToolStripMenuItem báoCáoThốngKêToolStripMenuItem;
        private ToolStripMenuItem thốngKêSảnPhẩmToolStripMenuItem;
        private ToolStripMenuItem mnuThongKeDoanhThu;
        private ToolStripMenuItem trợGiúpToolStripMenuItem;
        private ToolStripMenuItem hướngDẫnSửDụngCtrlF1ToolStripMenuItem;
        private ToolStripMenuItem thôngTinPhầnMềmToolStripMenuItem;
        private ToolStripMenuItem khoToolStripMenuItem;
        private ToolStripMenuItem tồnKhoToolStripMenuItem;
        private ToolStripMenuItem mnuHanSuDung;
        private ToolStripMenuItem mnuCongNo;
        private ToolStripMenuItem mnuThuChi;
        private ToolStripMenuItem mnuTonKho;
        private ToolStripMenuItem mnuThongKeSanPham;
        private ToolStripMenuItem trợGiúpToolStripMenuItem1;
        private ToolStripMenuItem mnuHanSuDungg;
        private ToolStripMenuItem mnuSanPhamm;
        private ToolStripMenuItem mnuLoaiSanPhamm;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem mnuNhaCungCap;
        private ToolStripMenuItem mnuKhachHangg;
        private ToolStripMenuItem mnuNhanVienn;
        private ToolStripMenuItem mnuBanHangg;
        private ToolStripMenuItem mnuNhaCungCapp;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripMenuItem mnuNhapHangg;
        private ToolStripSeparator toolStripSeparator3;
        private ToolStripMenuItem mnuHoaDonn;
    }
}