namespace QuanLyBanHang.Forms
{
    partial class frmHoaDon_ChiTiet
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            groupBox1 = new GroupBox();
            nudChietKhau = new NumericUpDown();
            cboKhachHang = new ComboBox();
            label8 = new Label();
            rdoLe = new RadioButton();
            rdoSi = new RadioButton();
            label7 = new Label();
            cboNhanVien = new ComboBox();
            txtGhiChuHoaDon = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            dgvChiTiet = new DataGridView();
            TenSanPham = new DataGridViewTextBoxColumn();
            DonGiaBan = new DataGridViewTextBoxColumn();
            SoLuongBan = new DataGridViewTextBoxColumn();
            ThanhTien = new DataGridViewTextBoxColumn();
            btnXoa = new Button();
            btnThemVaoGio = new Button();
            cboSanPham = new ComboBox();
            nudDonGia = new NumericUpDown();
            nudSoLuong = new NumericUpDown();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            btnLuuHoaDon = new Button();
            btnThoat = new Button();
            groupBox3 = new GroupBox();
            nudTienNhan = new NumericUpDown();
            label11 = new Label();
            label10 = new Label();
            txtTongTien = new TextBox();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudChietKhau).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudDonGia).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudSoLuong).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudTienNhan).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(nudChietKhau);
            groupBox1.Controls.Add(cboKhachHang);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(rdoLe);
            groupBox1.Controls.Add(rdoSi);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(cboNhanVien);
            groupBox1.Controls.Add(txtGhiChuHoaDon);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(7, 8);
            groupBox1.Margin = new Padding(2, 1, 2, 1);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(2, 1, 2, 1);
            groupBox1.Size = new Size(834, 177);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin hóa đơn";
            // 
            // nudChietKhau
            // 
            nudChietKhau.Location = new Point(592, 81);
            nudChietKhau.Name = "nudChietKhau";
            nudChietKhau.Size = new Size(203, 27);
            nudChietKhau.TabIndex = 12;
            // 
            // cboKhachHang
            // 
            cboKhachHang.FormattingEnabled = true;
            cboKhachHang.Location = new Point(592, 35);
            cboKhachHang.Name = "cboKhachHang";
            cboKhachHang.Size = new Size(203, 28);
            cboKhachHang.TabIndex = 11;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(475, 83);
            label8.Margin = new Padding(2, 0, 2, 0);
            label8.Name = "label8";
            label8.Size = new Size(107, 20);
            label8.TabIndex = 9;
            label8.Text = "Chiết khấu (%):";
            // 
            // rdoLe
            // 
            rdoLe.AutoSize = true;
            rdoLe.Location = new Point(205, 128);
            rdoLe.Name = "rdoLe";
            rdoLe.Size = new Size(42, 24);
            rdoLe.TabIndex = 10;
            rdoLe.TabStop = true;
            rdoLe.Text = "lẻ";
            rdoLe.UseVisualStyleBackColor = true;
            // 
            // rdoSi
            // 
            rdoSi.AutoSize = true;
            rdoSi.Location = new Point(157, 128);
            rdoSi.Name = "rdoSi";
            rdoSi.Size = new Size(42, 24);
            rdoSi.TabIndex = 9;
            rdoSi.TabStop = true;
            rdoSi.Text = "Sỉ";
            rdoSi.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(22, 130);
            label7.Margin = new Padding(2, 0, 2, 0);
            label7.Name = "label7";
            label7.Size = new Size(119, 20);
            label7.TabIndex = 8;
            label7.Text = "Loại hóa đơn (*):";
            // 
            // cboNhanVien
            // 
            cboNhanVien.FormattingEnabled = true;
            cboNhanVien.Location = new Point(157, 35);
            cboNhanVien.Margin = new Padding(2, 1, 2, 1);
            cboNhanVien.Name = "cboNhanVien";
            cboNhanVien.Size = new Size(269, 28);
            cboNhanVien.TabIndex = 4;
            // 
            // txtGhiChuHoaDon
            // 
            txtGhiChuHoaDon.Location = new Point(157, 80);
            txtGhiChuHoaDon.Margin = new Padding(2, 1, 2, 1);
            txtGhiChuHoaDon.Name = "txtGhiChuHoaDon";
            txtGhiChuHoaDon.Size = new Size(269, 27);
            txtGhiChuHoaDon.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(475, 36);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(109, 20);
            label3.TabIndex = 2;
            label3.Text = "Khách hàng (*):";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(22, 80);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(120, 20);
            label2.TabIndex = 1;
            label2.Text = "Ghi chú hóa đơn:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 36);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(123, 20);
            label1.TabIndex = 0;
            label1.Text = "Nhân viên lập (*):";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvChiTiet);
            groupBox2.Controls.Add(btnXoa);
            groupBox2.Controls.Add(btnThemVaoGio);
            groupBox2.Controls.Add(cboSanPham);
            groupBox2.Controls.Add(nudDonGia);
            groupBox2.Controls.Add(nudSoLuong);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label4);
            groupBox2.Location = new Point(7, 201);
            groupBox2.Margin = new Padding(2, 1, 2, 1);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(2, 1, 2, 1);
            groupBox2.Size = new Size(834, 312);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Thông tin chi tiết hóa đơn";
            // 
            // dgvChiTiet
            // 
            dgvChiTiet.AllowUserToAddRows = false;
            dgvChiTiet.AllowUserToDeleteRows = false;
            dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTiet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvChiTiet.Columns.AddRange(new DataGridViewColumn[] { TenSanPham, DonGiaBan, SoLuongBan, ThanhTien });
            dgvChiTiet.Dock = DockStyle.Bottom;
            dgvChiTiet.Location = new Point(2, 123);
            dgvChiTiet.Margin = new Padding(2, 1, 2, 1);
            dgvChiTiet.MultiSelect = false;
            dgvChiTiet.Name = "dgvChiTiet";
            dgvChiTiet.ReadOnly = true;
            dgvChiTiet.RowHeadersWidth = 82;
            dgvChiTiet.Size = new Size(830, 188);
            dgvChiTiet.TabIndex = 8;
            // 
            // TenSanPham
            // 
            TenSanPham.DataPropertyName = "TenSanPham";
            TenSanPham.HeaderText = "Tên Sản Phẩm";
            TenSanPham.MinimumWidth = 10;
            TenSanPham.Name = "TenSanPham";
            TenSanPham.ReadOnly = true;
            // 
            // DonGiaBan
            // 
            DonGiaBan.DataPropertyName = "DonGiaBan";
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle1.Format = "N0";
            dataGridViewCellStyle1.NullValue = null;
            DonGiaBan.DefaultCellStyle = dataGridViewCellStyle1;
            DonGiaBan.HeaderText = "Đơn Giá Bán";
            DonGiaBan.MinimumWidth = 10;
            DonGiaBan.Name = "DonGiaBan";
            DonGiaBan.ReadOnly = true;
            // 
            // SoLuongBan
            // 
            SoLuongBan.DataPropertyName = "SoLuongBan";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleRight;
            SoLuongBan.DefaultCellStyle = dataGridViewCellStyle2;
            SoLuongBan.HeaderText = "Số Lượng Bán";
            SoLuongBan.MinimumWidth = 10;
            SoLuongBan.Name = "SoLuongBan";
            SoLuongBan.ReadOnly = true;
            // 
            // ThanhTien
            // 
            ThanhTien.DataPropertyName = "ThanhTien";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.Font = new Font("Microsoft Sans Serif", 7.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.Blue;
            ThanhTien.DefaultCellStyle = dataGridViewCellStyle3;
            ThanhTien.HeaderText = "Thành Tiền";
            ThanhTien.MinimumWidth = 10;
            ThanhTien.Name = "ThanhTien";
            ThanhTien.ReadOnly = true;
            // 
            // btnXoa
            // 
            btnXoa.ForeColor = Color.Red;
            btnXoa.Location = new Point(743, 76);
            btnXoa.Margin = new Padding(2, 1, 2, 1);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(67, 29);
            btnXoa.TabIndex = 7;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnThemVaoGio
            // 
            btnThemVaoGio.Location = new Point(603, 76);
            btnThemVaoGio.Margin = new Padding(2, 1, 2, 1);
            btnThemVaoGio.Name = "btnThemVaoGio";
            btnThemVaoGio.Size = new Size(112, 29);
            btnThemVaoGio.TabIndex = 6;
            btnThemVaoGio.Text = "Thêm vào giỏ";
            btnThemVaoGio.UseVisualStyleBackColor = true;
            btnThemVaoGio.Click += btnThemVaoGio_Click;
            // 
            // cboSanPham
            // 
            cboSanPham.FormattingEnabled = true;
            cboSanPham.Location = new Point(22, 79);
            cboSanPham.Margin = new Padding(2, 1, 2, 1);
            cboSanPham.Name = "cboSanPham";
            cboSanPham.Size = new Size(223, 28);
            cboSanPham.TabIndex = 5;
            // 
            // nudDonGia
            // 
            nudDonGia.Location = new Point(264, 79);
            nudDonGia.Margin = new Padding(2, 1, 2, 1);
            nudDonGia.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            nudDonGia.Name = "nudDonGia";
            nudDonGia.Size = new Size(147, 27);
            nudDonGia.TabIndex = 4;
            nudDonGia.ThousandsSeparator = true;
            // 
            // nudSoLuong
            // 
            nudSoLuong.Location = new Point(443, 79);
            nudSoLuong.Margin = new Padding(2, 1, 2, 1);
            nudSoLuong.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudSoLuong.Name = "nudSoLuong";
            nudSoLuong.Size = new Size(147, 27);
            nudSoLuong.TabIndex = 3;
            nudSoLuong.ThousandsSeparator = true;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(442, 48);
            label6.Margin = new Padding(2, 0, 2, 0);
            label6.Name = "label6";
            label6.Size = new Size(121, 20);
            label6.TabIndex = 2;
            label6.Text = "Số lượng bán (*):";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(261, 48);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(85, 20);
            label5.TabIndex = 1;
            label5.Text = "Đơn giá (*):";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(21, 48);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(98, 20);
            label4.TabIndex = 0;
            label4.Text = "Sản phẩm (*):";
            // 
            // btnLuuHoaDon
            // 
            btnLuuHoaDon.ForeColor = SystemColors.MenuHighlight;
            btnLuuHoaDon.Location = new Point(892, 22);
            btnLuuHoaDon.Margin = new Padding(2, 1, 2, 1);
            btnLuuHoaDon.Name = "btnLuuHoaDon";
            btnLuuHoaDon.Size = new Size(141, 29);
            btnLuuHoaDon.TabIndex = 2;
            btnLuuHoaDon.Text = "Lưu hóa đơn";
            btnLuuHoaDon.UseVisualStyleBackColor = true;
            btnLuuHoaDon.Click += btnLuuHoaDon_Click;
            // 
            // btnThoat
            // 
            btnThoat.ForeColor = Color.Red;
            btnThoat.Location = new Point(892, 84);
            btnThoat.Margin = new Padding(2, 1, 2, 1);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(141, 29);
            btnThoat.TabIndex = 3;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(nudTienNhan);
            groupBox3.Controls.Add(label11);
            groupBox3.Controls.Add(label10);
            groupBox3.Controls.Add(txtTongTien);
            groupBox3.Location = new Point(862, 356);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(236, 156);
            groupBox3.TabIndex = 7;
            groupBox3.TabStop = false;
            groupBox3.Text = "Thành tiền";
            // 
            // nudTienNhan
            // 
            nudTienNhan.Location = new Point(91, 87);
            nudTienNhan.Maximum = new decimal(new int[] { -727379969, 232, 0, 0 });
            nudTienNhan.Name = "nudTienNhan";
            nudTienNhan.Size = new Size(125, 27);
            nudTienNhan.TabIndex = 16;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(5, 89);
            label11.Margin = new Padding(2, 0, 2, 0);
            label11.Name = "label11";
            label11.Size = new Size(76, 20);
            label11.TabIndex = 15;
            label11.Text = "Tiền nhận:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(5, 37);
            label10.Margin = new Padding(2, 0, 2, 0);
            label10.Name = "label10";
            label10.Size = new Size(46, 20);
            label10.TabIndex = 14;
            label10.Text = "Tổng:";
            // 
            // txtTongTien
            // 
            txtTongTien.Location = new Point(91, 34);
            txtTongTien.Name = "txtTongTien";
            txtTongTien.Size = new Size(125, 27);
            txtTongTien.TabIndex = 0;
            // 
            // frmHoaDon_ChiTiet
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1150, 569);
            Controls.Add(groupBox3);
            Controls.Add(btnThoat);
            Controls.Add(btnLuuHoaDon);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Margin = new Padding(2, 1, 2, 1);
            Name = "frmHoaDon_ChiTiet";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hóa đơn chi tiết";
            Load += frmHoaDon_ChiTiet_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudChietKhau).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudDonGia).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudSoLuong).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudTienNhan).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private ComboBox cboNhanVien;
        private TextBox txtGhiChuHoaDon;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label label6;
        private Label label5;
        private Label label4;
        private Button btnXoa;
        private Button btnThemVaoGio;
        private ComboBox cboSanPham;
        private NumericUpDown nudDonGia;
        private NumericUpDown nudSoLuong;
        private Button btnLuuHoaDon;
        private Button btnThoat;
        private DataGridView dgvChiTiet;
        private RadioButton rdoLe;
        private RadioButton rdoSi;
        private Label label7;
        private Label label8;
        private ComboBox cboKhachHang;
        private NumericUpDown nudChietKhau;
        private GroupBox groupBox3;
        private Label label11;
        private Label label10;
        private TextBox txtTongTien;
        private NumericUpDown nudTienNhan;
        private DataGridViewTextBoxColumn TenSanPham;
        private DataGridViewTextBoxColumn DonGiaBan;
        private DataGridViewTextBoxColumn SoLuongBan;
        private DataGridViewTextBoxColumn ThanhTien;
    }
}