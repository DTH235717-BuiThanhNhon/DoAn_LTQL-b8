namespace QuanLyBanHang.Forms
{
    partial class frmCongNo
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
            dgvCongNo = new DataGridView();
            LoaiNo = new DataGridViewTextBoxColumn();
            HoVaTen = new DataGridViewTextBoxColumn();
            DienThoai = new DataGridViewTextBoxColumn();
            TongNo = new DataGridViewTextBoxColumn();
            DaThanhToan = new DataGridViewTextBoxColumn();
            ConLai = new DataGridViewTextBoxColumn();
            TrangThai = new DataGridViewTextBoxColumn();
            groupBox1 = new GroupBox();
            cboKhachHang = new ComboBox();
            label5 = new Label();
            dtpNgayCapNhat = new DateTimePicker();
            btnXuat = new Button();
            cboLoaiNo = new ComboBox();
            btnNhap = new Button();
            btnTimKiem = new Button();
            label2 = new Label();
            btnThoat = new Button();
            label4 = new Label();
            btnHuyBo = new Button();
            btnLuu = new Button();
            label1 = new Label();
            btnXoa = new Button();
            btnThem = new Button();
            btnSua = new Button();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCongNo).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvCongNo);
            groupBox2.Location = new Point(12, 286);
            groupBox2.Margin = new Padding(3, 4, 3, 4);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(3, 4, 3, 4);
            groupBox2.Size = new Size(899, 312);
            groupBox2.TabIndex = 6;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách công nợ";
            // 
            // dgvCongNo
            // 
            dgvCongNo.AllowUserToAddRows = false;
            dgvCongNo.AllowUserToDeleteRows = false;
            dgvCongNo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCongNo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCongNo.Columns.AddRange(new DataGridViewColumn[] { LoaiNo, HoVaTen, DienThoai, TongNo, DaThanhToan, ConLai, TrangThai });
            dgvCongNo.Dock = DockStyle.Fill;
            dgvCongNo.Location = new Point(3, 24);
            dgvCongNo.Margin = new Padding(3, 4, 3, 4);
            dgvCongNo.MultiSelect = false;
            dgvCongNo.Name = "dgvCongNo";
            dgvCongNo.ReadOnly = true;
            dgvCongNo.RowHeadersWidth = 82;
            dgvCongNo.Size = new Size(893, 284);
            dgvCongNo.TabIndex = 0;
            // 
            // LoaiNo
            // 
            LoaiNo.DataPropertyName = "LoaiNo";
            LoaiNo.HeaderText = "Loại nợ";
            LoaiNo.MinimumWidth = 6;
            LoaiNo.Name = "LoaiNo";
            LoaiNo.ReadOnly = true;
            // 
            // HoVaTen
            // 
            HoVaTen.DataPropertyName = "HoVaTen";
            HoVaTen.HeaderText = "Khách hàng";
            HoVaTen.MinimumWidth = 6;
            HoVaTen.Name = "HoVaTen";
            HoVaTen.ReadOnly = true;
            // 
            // DienThoai
            // 
            DienThoai.DataPropertyName = "DienThoai";
            DienThoai.HeaderText = "Số điện thoại";
            DienThoai.MinimumWidth = 6;
            DienThoai.Name = "DienThoai";
            DienThoai.ReadOnly = true;
            // 
            // TongNo
            // 
            TongNo.DataPropertyName = "TongNo";
            TongNo.HeaderText = "Tổng nợ";
            TongNo.MinimumWidth = 6;
            TongNo.Name = "TongNo";
            TongNo.ReadOnly = true;
            // 
            // DaThanhToan
            // 
            DaThanhToan.DataPropertyName = "DaThanhToan";
            DaThanhToan.HeaderText = "Đã thanh toán";
            DaThanhToan.MinimumWidth = 6;
            DaThanhToan.Name = "DaThanhToan";
            DaThanhToan.ReadOnly = true;
            // 
            // ConLai
            // 
            ConLai.DataPropertyName = "ConLai";
            ConLai.HeaderText = "Còn lại";
            ConLai.MinimumWidth = 6;
            ConLai.Name = "ConLai";
            ConLai.ReadOnly = true;
            // 
            // TrangThai
            // 
            TrangThai.DataPropertyName = "TrangThai";
            TrangThai.HeaderText = "Trạng thái";
            TrangThai.MinimumWidth = 6;
            TrangThai.Name = "TrangThai";
            TrangThai.ReadOnly = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cboKhachHang);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(dtpNgayCapNhat);
            groupBox1.Controls.Add(btnXuat);
            groupBox1.Controls.Add(cboLoaiNo);
            groupBox1.Controls.Add(btnNhap);
            groupBox1.Controls.Add(btnTimKiem);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(btnThoat);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(btnHuyBo);
            groupBox1.Controls.Add(btnLuu);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Location = new Point(12, 13);
            groupBox1.Margin = new Padding(3, 4, 3, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 4, 3, 4);
            groupBox1.Size = new Size(899, 224);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "Bộ lọc";
            // 
            // cboKhachHang
            // 
            cboKhachHang.FormattingEnabled = true;
            cboKhachHang.Location = new Point(150, 43);
            cboKhachHang.Name = "cboKhachHang";
            cboKhachHang.Size = new Size(333, 28);
            cboKhachHang.TabIndex = 50;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(26, 133);
            label5.Name = "label5";
            label5.Size = new Size(108, 20);
            label5.TabIndex = 49;
            label5.Text = "Ngày cập nhật:";
            // 
            // dtpNgayCapNhat
            // 
            dtpNgayCapNhat.Location = new Point(150, 126);
            dtpNgayCapNhat.Name = "dtpNgayCapNhat";
            dtpNgayCapNhat.Size = new Size(333, 27);
            dtpNgayCapNhat.TabIndex = 47;
            // 
            // btnXuat
            // 
            btnXuat.BackColor = Color.Pink;
            btnXuat.Location = new Point(778, 122);
            btnXuat.Margin = new Padding(2, 1, 2, 1);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(93, 31);
            btnXuat.TabIndex = 46;
            btnXuat.Text = "Xuất...";
            btnXuat.UseVisualStyleBackColor = false;
            btnXuat.Click += btnXuat_Click;
            // 
            // cboLoaiNo
            // 
            cboLoaiNo.FormattingEnabled = true;
            cboLoaiNo.Location = new Point(150, 86);
            cboLoaiNo.Name = "cboLoaiNo";
            cboLoaiNo.Size = new Size(333, 28);
            cboLoaiNo.TabIndex = 40;
            // 
            // btnNhap
            // 
            btnNhap.BackColor = Color.BlueViolet;
            btnNhap.Location = new Point(778, 77);
            btnNhap.Margin = new Padding(2, 1, 2, 1);
            btnNhap.Name = "btnNhap";
            btnNhap.Size = new Size(93, 33);
            btnNhap.TabIndex = 45;
            btnNhap.Text = "Nhập...";
            btnNhap.UseVisualStyleBackColor = false;
            // 
            // btnTimKiem
            // 
            btnTimKiem.BackColor = Color.SpringGreen;
            btnTimKiem.Location = new Point(778, 38);
            btnTimKiem.Margin = new Padding(2, 1, 2, 1);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(93, 33);
            btnTimKiem.TabIndex = 44;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = false;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(26, 90);
            label2.Name = "label2";
            label2.Size = new Size(61, 20);
            label2.TabIndex = 39;
            label2.Text = "Loại nợ:";
            // 
            // btnThoat
            // 
            btnThoat.BackColor = Color.PaleGoldenrod;
            btnThoat.Location = new Point(662, 122);
            btnThoat.Margin = new Padding(3, 4, 3, 4);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(102, 31);
            btnThoat.TabIndex = 43;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = false;
            btnThoat.Click += btnThoat_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(26, 47);
            label4.Name = "label4";
            label4.Size = new Size(0, 20);
            label4.TabIndex = 38;
            // 
            // btnHuyBo
            // 
            btnHuyBo.Location = new Point(662, 77);
            btnHuyBo.Margin = new Padding(3, 4, 3, 4);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(102, 31);
            btnHuyBo.TabIndex = 42;
            btnHuyBo.Text = "Hủy bỏ";
            btnHuyBo.UseVisualStyleBackColor = true;
            btnHuyBo.Click += btnHuyBo_Click;
            // 
            // btnLuu
            // 
            btnLuu.BackColor = Color.CornflowerBlue;
            btnLuu.ForeColor = Color.Black;
            btnLuu.Location = new Point(662, 38);
            btnLuu.Margin = new Padding(3, 4, 3, 4);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(102, 33);
            btnLuu.TabIndex = 41;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 47);
            label1.Name = "label1";
            label1.Size = new Size(116, 20);
            label1.TabIndex = 0;
            label1.Text = "Tìm khách hàng:";
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.LimeGreen;
            btnXoa.ForeColor = Color.Black;
            btnXoa.Location = new Point(552, 122);
            btnXoa.Margin = new Padding(3, 4, 3, 4);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(102, 31);
            btnXoa.TabIndex = 40;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.Red;
            btnThem.Location = new Point(552, 38);
            btnThem.Margin = new Padding(3, 4, 3, 4);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(102, 31);
            btnThem.TabIndex = 38;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.Yellow;
            btnSua.Location = new Point(552, 79);
            btnSua.Margin = new Padding(3, 4, 3, 4);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(102, 31);
            btnSua.TabIndex = 39;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            // 
            // frmCongNo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(923, 506);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "frmCongNo";
            Text = "CongNo";
            Load += frmCongNo_Load;
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCongNo).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox2;
        private DataGridView dgvCongNo;
        private GroupBox groupBox1;
        private ComboBox cboLoaiNo;
        private Label label2;
        private Label label4;
        private Label label1;
        private Button btnXuat;
        private Button btnNhap;
        private Button btnTimKiem;
        private Button btnThoat;
        private Button btnHuyBo;
        private Button btnLuu;
        private Button btnXoa;
        private Button btnThem;
        private Button btnSua;
        private Label label5;
        private DateTimePicker dtpNgayCapNhat;
        private DataGridViewTextBoxColumn LoaiNo;
        private DataGridViewTextBoxColumn HoVaTen;
        private DataGridViewTextBoxColumn DienThoai;
        private DataGridViewTextBoxColumn TongNo;
        private DataGridViewTextBoxColumn DaThanhToan;
        private DataGridViewTextBoxColumn ConLai;
        private DataGridViewTextBoxColumn TrangThai;
        private ComboBox cboKhachHang;
    }
}