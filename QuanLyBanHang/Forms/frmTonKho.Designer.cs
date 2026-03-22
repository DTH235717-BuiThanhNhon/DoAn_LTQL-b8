namespace QuanLyBanHang.Forms
{
    partial class frmTonKho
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
            label1 = new Label();
            groupBox1 = new GroupBox();
            cboSanPham = new ComboBox();
            cboDanhMuc = new ComboBox();
            label2 = new Label();
            label4 = new Label();
            btnXuat = new Button();
            btnNhap = new Button();
            btnTimKiem = new Button();
            btnThoat = new Button();
            btnHuyBo = new Button();
            btnLuu = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            groupBox2 = new GroupBox();
            dgvTonKho = new DataGridView();
            MaSanPham = new DataGridViewTextBoxColumn();
            TenSanPham = new DataGridViewTextBoxColumn();
            MaLoai = new DataGridViewTextBoxColumn();
            TonKho = new DataGridViewTextBoxColumn();
            ToiThieu = new DataGridViewTextBoxColumn();
            GiaNhap = new DataGridViewTextBoxColumn();
            TrangThai = new DataGridViewTextBoxColumn();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTonKho).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 46);
            label1.Name = "label1";
            label1.Size = new Size(105, 20);
            label1.TabIndex = 0;
            label1.Text = "Tìm sản phẩm:";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cboSanPham);
            groupBox1.Controls.Add(cboDanhMuc);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(btnXuat);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(btnNhap);
            groupBox1.Controls.Add(btnTimKiem);
            groupBox1.Controls.Add(btnThoat);
            groupBox1.Controls.Add(btnHuyBo);
            groupBox1.Controls.Add(btnLuu);
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Location = new Point(12, 13);
            groupBox1.Margin = new Padding(3, 4, 3, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 4, 3, 4);
            groupBox1.Size = new Size(899, 188);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Bộ lọc";
            // 
            // cboSanPham
            // 
            cboSanPham.FormattingEnabled = true;
            cboSanPham.Location = new Point(150, 39);
            cboSanPham.Name = "cboSanPham";
            cboSanPham.Size = new Size(352, 28);
            cboSanPham.TabIndex = 41;
            // 
            // cboDanhMuc
            // 
            cboDanhMuc.FormattingEnabled = true;
            cboDanhMuc.Location = new Point(150, 86);
            cboDanhMuc.Name = "cboDanhMuc";
            cboDanhMuc.Size = new Size(152, 28);
            cboDanhMuc.TabIndex = 40;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(26, 89);
            label2.Name = "label2";
            label2.Size = new Size(79, 20);
            label2.TabIndex = 39;
            label2.Text = "Danh mục:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(26, 46);
            label4.Name = "label4";
            label4.Size = new Size(0, 20);
            label4.TabIndex = 38;
            // 
            // btnXuat
            // 
            btnXuat.BackColor = Color.Pink;
            btnXuat.Location = new Point(795, 123);
            btnXuat.Margin = new Padding(2, 1, 2, 1);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(93, 31);
            btnXuat.TabIndex = 37;
            btnXuat.Text = "Xuất...";
            btnXuat.UseVisualStyleBackColor = false;
            btnXuat.Click += btnXuat_Click;
            // 
            // btnNhap
            // 
            btnNhap.BackColor = Color.BlueViolet;
            btnNhap.Location = new Point(795, 78);
            btnNhap.Margin = new Padding(2, 1, 2, 1);
            btnNhap.Name = "btnNhap";
            btnNhap.Size = new Size(93, 33);
            btnNhap.TabIndex = 36;
            btnNhap.Text = "Nhập...";
            btnNhap.UseVisualStyleBackColor = false;
            // 
            // btnTimKiem
            // 
            btnTimKiem.BackColor = Color.SpringGreen;
            btnTimKiem.Location = new Point(795, 39);
            btnTimKiem.Margin = new Padding(2, 1, 2, 1);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(93, 33);
            btnTimKiem.TabIndex = 35;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = false;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // btnThoat
            // 
            btnThoat.BackColor = Color.PaleGoldenrod;
            btnThoat.Location = new Point(679, 123);
            btnThoat.Margin = new Padding(3, 4, 3, 4);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(102, 31);
            btnThoat.TabIndex = 34;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = false;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnHuyBo
            // 
            btnHuyBo.Location = new Point(679, 78);
            btnHuyBo.Margin = new Padding(3, 4, 3, 4);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(102, 31);
            btnHuyBo.TabIndex = 33;
            btnHuyBo.Text = "Hủy bỏ";
            btnHuyBo.UseVisualStyleBackColor = true;
            btnHuyBo.Click += btnHuyBo_Click;
            // 
            // btnLuu
            // 
            btnLuu.BackColor = Color.CornflowerBlue;
            btnLuu.ForeColor = Color.Black;
            btnLuu.Location = new Point(679, 39);
            btnLuu.Margin = new Padding(3, 4, 3, 4);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(102, 33);
            btnLuu.TabIndex = 32;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.LimeGreen;
            btnXoa.ForeColor = Color.Black;
            btnXoa.Location = new Point(569, 123);
            btnXoa.Margin = new Padding(3, 4, 3, 4);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(102, 31);
            btnXoa.TabIndex = 31;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.Yellow;
            btnSua.Location = new Point(569, 80);
            btnSua.Margin = new Padding(3, 4, 3, 4);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(102, 31);
            btnSua.TabIndex = 30;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.Red;
            btnThem.Location = new Point(569, 39);
            btnThem.Margin = new Padding(3, 4, 3, 4);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(102, 31);
            btnThem.TabIndex = 29;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvTonKho);
            groupBox2.Location = new Point(12, 219);
            groupBox2.Margin = new Padding(3, 4, 3, 4);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(3, 4, 3, 4);
            groupBox2.Size = new Size(899, 394);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách tồn kho";
            // 
            // dgvTonKho
            // 
            dgvTonKho.AllowUserToAddRows = false;
            dgvTonKho.AllowUserToDeleteRows = false;
            dgvTonKho.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTonKho.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTonKho.Columns.AddRange(new DataGridViewColumn[] { MaSanPham, TenSanPham, MaLoai, TonKho, ToiThieu, GiaNhap, TrangThai });
            dgvTonKho.Dock = DockStyle.Fill;
            dgvTonKho.Location = new Point(3, 24);
            dgvTonKho.Margin = new Padding(3, 4, 3, 4);
            dgvTonKho.MultiSelect = false;
            dgvTonKho.Name = "dgvTonKho";
            dgvTonKho.ReadOnly = true;
            dgvTonKho.RowHeadersWidth = 82;
            dgvTonKho.Size = new Size(893, 366);
            dgvTonKho.TabIndex = 0;
            // 
            // MaSanPham
            // 
            MaSanPham.DataPropertyName = "MaSanPham";
            MaSanPham.HeaderText = "Mã sản phẩm";
            MaSanPham.MinimumWidth = 6;
            MaSanPham.Name = "MaSanPham";
            MaSanPham.ReadOnly = true;
            MaSanPham.Visible = false;
            // 
            // TenSanPham
            // 
            TenSanPham.DataPropertyName = "TenSanPham";
            TenSanPham.HeaderText = "Tên sản phẩm";
            TenSanPham.MinimumWidth = 6;
            TenSanPham.Name = "TenSanPham";
            TenSanPham.ReadOnly = true;
            // 
            // MaLoai
            // 
            MaLoai.DataPropertyName = "MaLoai";
            MaLoai.HeaderText = "Loại";
            MaLoai.MinimumWidth = 6;
            MaLoai.Name = "MaLoai";
            MaLoai.ReadOnly = true;
            // 
            // TonKho
            // 
            TonKho.DataPropertyName = "TonKho";
            TonKho.HeaderText = "Số lượng tồn";
            TonKho.MinimumWidth = 6;
            TonKho.Name = "TonKho";
            TonKho.ReadOnly = true;
            // 
            // ToiThieu
            // 
            ToiThieu.DataPropertyName = "ToiThieu";
            ToiThieu.HeaderText = "Số lượng tối thiểu";
            ToiThieu.MinimumWidth = 6;
            ToiThieu.Name = "ToiThieu";
            ToiThieu.ReadOnly = true;
            // 
            // GiaNhap
            // 
            GiaNhap.DataPropertyName = "GiaNhap";
            GiaNhap.HeaderText = "Giá nhập";
            GiaNhap.MinimumWidth = 6;
            GiaNhap.Name = "GiaNhap";
            GiaNhap.ReadOnly = true;
            // 
            // TrangThai
            // 
            TrangThai.DataPropertyName = "TrangThai";
            TrangThai.HeaderText = "Trạng thái";
            TrangThai.MinimumWidth = 6;
            TrangThai.Name = "TrangThai";
            TrangThai.ReadOnly = true;
            // 
            // frmTonKho
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(925, 527);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "frmTonKho";
            Text = "frmTonKho";
            Load += frmTonKho_Load;
            DoubleClick += frmTonKho_Activated;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTonKho).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private GroupBox groupBox1;
        private Label label4;
        private Button btnXuat;
        private Button btnNhap;
        private Button btnTimKiem;
        private Button btnThoat;
        private Button btnHuyBo;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private Button btnLuu;
        private ComboBox cboDanhMuc;
        private Label label2;
        private GroupBox groupBox2;
        private DataGridView dgvTonKho;
        private ComboBox cboSanPham;
        private DataGridViewTextBoxColumn MaSanPham;
        private DataGridViewTextBoxColumn TenSanPham;
        private DataGridViewTextBoxColumn MaLoai;
        private DataGridViewTextBoxColumn TonKho;
        private DataGridViewTextBoxColumn ToiThieu;
        private DataGridViewTextBoxColumn GiaNhap;
        private DataGridViewTextBoxColumn TrangThai;
    }
}