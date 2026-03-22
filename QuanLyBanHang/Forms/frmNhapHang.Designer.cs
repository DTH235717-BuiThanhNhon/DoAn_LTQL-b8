namespace QuanLyBanHang.Forms
{
    partial class frmNhapHang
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
            groupBox2 = new GroupBox();
            dgvNhapHang = new DataGridView();
            groupBox1 = new GroupBox();
            cboDonViTinh = new ComboBox();
            label7 = new Label();
            cboSanPham = new ComboBox();
            btnXuat = new Button();
            label6 = new Label();
            btnNhap = new Button();
            btnTimKiem = new Button();
            txtMaPhieu = new TextBox();
            btnThoat = new Button();
            nudSoLuong = new NumericUpDown();
            btnHuyBo = new Button();
            nudGiaNhap = new NumericUpDown();
            btnLuu = new Button();
            label5 = new Label();
            btnXoa = new Button();
            btnSua = new Button();
            label3 = new Label();
            btnThem = new Button();
            label2 = new Label();
            cboNhaCungCap = new ComboBox();
            dtpNgayNhap = new DateTimePicker();
            label4 = new Label();
            label1 = new Label();
            MaSanPham = new DataGridViewTextBoxColumn();
            MaPhieu = new DataGridViewTextBoxColumn();
            TenNCC = new DataGridViewTextBoxColumn();
            TenSanPham = new DataGridViewTextBoxColumn();
            DonViTinh = new DataGridViewTextBoxColumn();
            SoLuong = new DataGridViewTextBoxColumn();
            GiaNhap = new DataGridViewTextBoxColumn();
            NgayNhap = new DataGridViewTextBoxColumn();
            ThanhTien = new DataGridViewTextBoxColumn();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhapHang).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudSoLuong).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudGiaNhap).BeginInit();
            SuspendLayout();
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvNhapHang);
            groupBox2.Location = new Point(10, 311);
            groupBox2.Margin = new Padding(3, 4, 3, 4);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(3, 4, 3, 4);
            groupBox2.Size = new Size(942, 309);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách";
            // 
            // dgvNhapHang
            // 
            dgvNhapHang.AllowUserToAddRows = false;
            dgvNhapHang.AllowUserToDeleteRows = false;
            dgvNhapHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNhapHang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNhapHang.Columns.AddRange(new DataGridViewColumn[] { MaSanPham, MaPhieu, TenNCC, TenSanPham, DonViTinh, SoLuong, GiaNhap, NgayNhap, ThanhTien });
            dgvNhapHang.Dock = DockStyle.Fill;
            dgvNhapHang.Location = new Point(3, 24);
            dgvNhapHang.Margin = new Padding(3, 4, 3, 4);
            dgvNhapHang.MultiSelect = false;
            dgvNhapHang.Name = "dgvNhapHang";
            dgvNhapHang.ReadOnly = true;
            dgvNhapHang.RowHeadersWidth = 82;
            dgvNhapHang.Size = new Size(936, 281);
            dgvNhapHang.TabIndex = 0;
            dgvNhapHang.CellClick += dgvNhapHang_CellClick;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cboDonViTinh);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(cboSanPham);
            groupBox1.Controls.Add(btnXuat);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(btnNhap);
            groupBox1.Controls.Add(btnTimKiem);
            groupBox1.Controls.Add(txtMaPhieu);
            groupBox1.Controls.Add(btnThoat);
            groupBox1.Controls.Add(nudSoLuong);
            groupBox1.Controls.Add(btnHuyBo);
            groupBox1.Controls.Add(nudGiaNhap);
            groupBox1.Controls.Add(btnLuu);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(cboNhaCungCap);
            groupBox1.Controls.Add(dtpNgayNhap);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(10, 12);
            groupBox1.Margin = new Padding(3, 4, 3, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 4, 3, 4);
            groupBox1.Size = new Size(942, 271);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Nhà cung cấp";
            // 
            // cboDonViTinh
            // 
            cboDonViTinh.FormattingEnabled = true;
            cboDonViTinh.Location = new Point(149, 211);
            cboDonViTinh.Name = "cboDonViTinh";
            cboDonViTinh.Size = new Size(151, 28);
            cboDonViTinh.TabIndex = 70;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(26, 214);
            label7.Name = "label7";
            label7.Size = new Size(104, 20);
            label7.TabIndex = 69;
            label7.Text = "Đơn vị tính (*):";
            // 
            // cboSanPham
            // 
            cboSanPham.FormattingEnabled = true;
            cboSanPham.Location = new Point(149, 166);
            cboSanPham.Name = "cboSanPham";
            cboSanPham.Size = new Size(151, 28);
            cboSanPham.TabIndex = 68;
            // 
            // btnXuat
            // 
            btnXuat.BackColor = Color.Pink;
            btnXuat.Location = new Point(831, 120);
            btnXuat.Margin = new Padding(2, 1, 2, 1);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(93, 31);
            btnXuat.TabIndex = 67;
            btnXuat.Text = "Xuất...";
            btnXuat.UseVisualStyleBackColor = false;
            btnXuat.Click += btnXuat_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(26, 122);
            label6.Name = "label6";
            label6.Size = new Size(94, 20);
            label6.TabIndex = 46;
            label6.Text = "Mã phiếu (*):";
            // 
            // btnNhap
            // 
            btnNhap.BackColor = Color.BlueViolet;
            btnNhap.Location = new Point(831, 75);
            btnNhap.Margin = new Padding(2, 1, 2, 1);
            btnNhap.Name = "btnNhap";
            btnNhap.Size = new Size(93, 33);
            btnNhap.TabIndex = 66;
            btnNhap.Text = "Nhập...";
            btnNhap.UseVisualStyleBackColor = false;
            btnNhap.Click += btnNhap_Click;
            // 
            // btnTimKiem
            // 
            btnTimKiem.BackColor = Color.SpringGreen;
            btnTimKiem.Location = new Point(831, 36);
            btnTimKiem.Margin = new Padding(2, 1, 2, 1);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(93, 33);
            btnTimKiem.TabIndex = 65;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = false;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // txtMaPhieu
            // 
            txtMaPhieu.Location = new Point(149, 119);
            txtMaPhieu.Name = "txtMaPhieu";
            txtMaPhieu.Size = new Size(147, 27);
            txtMaPhieu.TabIndex = 45;
            // 
            // btnThoat
            // 
            btnThoat.BackColor = Color.PaleGoldenrod;
            btnThoat.Location = new Point(715, 120);
            btnThoat.Margin = new Padding(3, 4, 3, 4);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(102, 31);
            btnThoat.TabIndex = 64;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = false;
            btnThoat.Click += btnThoat_Click;
            // 
            // nudSoLuong
            // 
            nudSoLuong.Location = new Point(149, 80);
            nudSoLuong.Margin = new Padding(2, 1, 2, 1);
            nudSoLuong.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            nudSoLuong.Name = "nudSoLuong";
            nudSoLuong.Size = new Size(147, 27);
            nudSoLuong.TabIndex = 44;
            nudSoLuong.ThousandsSeparator = true;
            // 
            // btnHuyBo
            // 
            btnHuyBo.Location = new Point(715, 75);
            btnHuyBo.Margin = new Padding(3, 4, 3, 4);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(102, 31);
            btnHuyBo.TabIndex = 63;
            btnHuyBo.Text = "Hủy bỏ";
            btnHuyBo.UseVisualStyleBackColor = true;
            btnHuyBo.Click += btnHuyBo_Click;
            // 
            // nudGiaNhap
            // 
            nudGiaNhap.Location = new Point(430, 76);
            nudGiaNhap.Margin = new Padding(2, 1, 2, 1);
            nudGiaNhap.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            nudGiaNhap.Name = "nudGiaNhap";
            nudGiaNhap.Size = new Size(147, 27);
            nudGiaNhap.TabIndex = 24;
            nudGiaNhap.ThousandsSeparator = true;
            // 
            // btnLuu
            // 
            btnLuu.BackColor = Color.CornflowerBlue;
            btnLuu.ForeColor = Color.Black;
            btnLuu.Location = new Point(715, 36);
            btnLuu.Margin = new Padding(3, 4, 3, 4);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(102, 33);
            btnLuu.TabIndex = 62;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(326, 81);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(91, 20);
            label5.TabIndex = 23;
            label5.Text = "Giá nhập (*):";
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.LimeGreen;
            btnXoa.ForeColor = Color.Black;
            btnXoa.Location = new Point(605, 120);
            btnXoa.Margin = new Padding(3, 4, 3, 4);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(102, 31);
            btnXoa.TabIndex = 61;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.Yellow;
            btnSua.Location = new Point(605, 77);
            btnSua.Margin = new Padding(3, 4, 3, 4);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(102, 31);
            btnSua.TabIndex = 60;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(26, 81);
            label3.Name = "label3";
            label3.Size = new Size(72, 20);
            label3.TabIndex = 42;
            label3.Text = "Số lượng:";
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.Red;
            btnThem.Location = new Point(605, 36);
            btnThem.Margin = new Padding(3, 4, 3, 4);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(102, 31);
            btnThem.TabIndex = 59;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(26, 166);
            label2.Name = "label2";
            label2.Size = new Size(103, 20);
            label2.TabIndex = 39;
            label2.Text = "Tên sản phẩm:";
            // 
            // cboNhaCungCap
            // 
            cboNhaCungCap.FormattingEnabled = true;
            cboNhaCungCap.Location = new Point(149, 37);
            cboNhaCungCap.Name = "cboNhaCungCap";
            cboNhaCungCap.Size = new Size(428, 28);
            cboNhaCungCap.TabIndex = 41;
            // 
            // dtpNgayNhap
            // 
            dtpNgayNhap.Location = new Point(430, 119);
            dtpNgayNhap.Name = "dtpNgayNhap";
            dtpNgayNhap.Size = new Size(147, 27);
            dtpNgayNhap.TabIndex = 40;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(26, 45);
            label4.Name = "label4";
            label4.Size = new Size(103, 20);
            label4.TabIndex = 38;
            label4.Text = "Nhà cung cấp:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(313, 122);
            label1.Name = "label1";
            label1.Size = new Size(104, 20);
            label1.TabIndex = 0;
            label1.Text = "Ngày nhập (*):";
            // 
            // MaSanPham
            // 
            MaSanPham.DataPropertyName = "MaSanPham";
            MaSanPham.HeaderText = "Mã sản phẩm";
            MaSanPham.MinimumWidth = 6;
            MaSanPham.Name = "MaSanPham";
            MaSanPham.ReadOnly = true;
            // 
            // MaPhieu
            // 
            MaPhieu.DataPropertyName = "MaPhieu";
            MaPhieu.HeaderText = "Mã phiếu";
            MaPhieu.MinimumWidth = 6;
            MaPhieu.Name = "MaPhieu";
            MaPhieu.ReadOnly = true;
            // 
            // TenNCC
            // 
            TenNCC.DataPropertyName = "TenNCC";
            TenNCC.HeaderText = "Nhà cung cấp";
            TenNCC.MinimumWidth = 6;
            TenNCC.Name = "TenNCC";
            TenNCC.ReadOnly = true;
            // 
            // TenSanPham
            // 
            TenSanPham.DataPropertyName = "TenSanPham";
            TenSanPham.HeaderText = "Tên sản phẩm";
            TenSanPham.MinimumWidth = 6;
            TenSanPham.Name = "TenSanPham";
            TenSanPham.ReadOnly = true;
            // 
            // DonViTinh
            // 
            DonViTinh.DataPropertyName = "DonViTinh";
            DonViTinh.HeaderText = "Đơn vị tính";
            DonViTinh.MinimumWidth = 6;
            DonViTinh.Name = "DonViTinh";
            DonViTinh.ReadOnly = true;
            // 
            // SoLuong
            // 
            SoLuong.DataPropertyName = "SoLuong";
            SoLuong.HeaderText = "Số lượng";
            SoLuong.MinimumWidth = 6;
            SoLuong.Name = "SoLuong";
            SoLuong.ReadOnly = true;
            // 
            // GiaNhap
            // 
            GiaNhap.DataPropertyName = "GiaNhap";
            GiaNhap.HeaderText = "Giá nhập";
            GiaNhap.MinimumWidth = 6;
            GiaNhap.Name = "GiaNhap";
            GiaNhap.ReadOnly = true;
            // 
            // NgayNhap
            // 
            NgayNhap.DataPropertyName = "NgayNhap";
            NgayNhap.HeaderText = "Ngày nhập";
            NgayNhap.MinimumWidth = 6;
            NgayNhap.Name = "NgayNhap";
            NgayNhap.ReadOnly = true;
            // 
            // ThanhTien
            // 
            ThanhTien.DataPropertyName = "ThanhTien";
            ThanhTien.HeaderText = "Tổng tiền";
            ThanhTien.MinimumWidth = 6;
            ThanhTien.Name = "ThanhTien";
            ThanhTien.ReadOnly = true;
            ThanhTien.Resizable = DataGridViewTriState.True;
            // 
            // frmNhapHang
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(972, 504);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "frmNhapHang";
            Text = "NhapHang";
            Load += frmNhapHang_Load;
            Click += frmNhapHang_Load;
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvNhapHang).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudSoLuong).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudGiaNhap).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox2;
        private DataGridView dgvNhapHang;
        private GroupBox groupBox1;
        private Label label4;
        private Label label1;
        private ComboBox cboNhaCungCap;
        private DateTimePicker dtpNgayNhap;
        private Label label3;
        private Label label2;
        private NumericUpDown nudGiaNhap;
        private Label label5;
        private Label label6;
        private TextBox txtMaPhieu;
        private NumericUpDown nudSoLuong;
        private Button btnXuat;
        private Button btnNhap;
        private Button btnTimKiem;
        private Button btnThoat;
        private Button btnHuyBo;
        private Button btnLuu;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private ComboBox cboDonViTinh;
        private Label label7;
        private ComboBox cboSanPham;
        private DataGridViewTextBoxColumn MaSanPham;
        private DataGridViewTextBoxColumn MaPhieu;
        private DataGridViewTextBoxColumn TenNCC;
        private DataGridViewTextBoxColumn TenSanPham;
        private DataGridViewTextBoxColumn DonViTinh;
        private DataGridViewTextBoxColumn SoLuong;
        private DataGridViewTextBoxColumn GiaNhap;
        private DataGridViewTextBoxColumn NgayNhap;
        private DataGridViewTextBoxColumn ThanhTien;
    }
}