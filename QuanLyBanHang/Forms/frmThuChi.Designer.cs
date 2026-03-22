namespace QuanLyBanHang.Forms
{
    partial class frmThuChi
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
            dgvThuChi = new DataGridView();
            LoaiPhieu = new DataGridViewTextBoxColumn();
            Ten = new DataGridViewTextBoxColumn();
            DoiTuong = new DataGridViewTextBoxColumn();
            SoTien = new DataGridViewTextBoxColumn();
            NoiDung = new DataGridViewTextBoxColumn();
            NgayTao = new DataGridViewTextBoxColumn();
            groupBox1 = new GroupBox();
            cboTen = new ComboBox();
            btnXuat = new Button();
            btnNhap = new Button();
            btnTimKiem = new Button();
            btnThoat = new Button();
            btnHuyBo = new Button();
            btnLuu = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            txtSoTien = new TextBox();
            txtNoiDung = new TextBox();
            cboDoiTuong = new ComboBox();
            label6 = new Label();
            label5 = new Label();
            label3 = new Label();
            label2 = new Label();
            cboLoaiPhieu = new ComboBox();
            dtpNgay = new DateTimePicker();
            label4 = new Label();
            label1 = new Label();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvThuChi).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvThuChi);
            groupBox2.Location = new Point(13, 215);
            groupBox2.Margin = new Padding(3, 4, 3, 4);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(3, 4, 3, 4);
            groupBox2.Size = new Size(1007, 406);
            groupBox2.TabIndex = 5;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách thu chi";
            // 
            // dgvThuChi
            // 
            dgvThuChi.AllowUserToAddRows = false;
            dgvThuChi.AllowUserToDeleteRows = false;
            dgvThuChi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvThuChi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvThuChi.Columns.AddRange(new DataGridViewColumn[] { LoaiPhieu, Ten, DoiTuong, SoTien, NoiDung, NgayTao });
            dgvThuChi.Dock = DockStyle.Fill;
            dgvThuChi.Location = new Point(3, 24);
            dgvThuChi.Margin = new Padding(3, 4, 3, 4);
            dgvThuChi.MultiSelect = false;
            dgvThuChi.Name = "dgvThuChi";
            dgvThuChi.ReadOnly = true;
            dgvThuChi.RowHeadersWidth = 82;
            dgvThuChi.Size = new Size(1001, 378);
            dgvThuChi.TabIndex = 0;
            // 
            // LoaiPhieu
            // 
            LoaiPhieu.DataPropertyName = "LoaiPhieu";
            LoaiPhieu.HeaderText = "Loại phiếu";
            LoaiPhieu.MinimumWidth = 6;
            LoaiPhieu.Name = "LoaiPhieu";
            LoaiPhieu.ReadOnly = true;
            // 
            // Ten
            // 
            Ten.DataPropertyName = "Ten";
            Ten.HeaderText = "Tên";
            Ten.MinimumWidth = 6;
            Ten.Name = "Ten";
            Ten.ReadOnly = true;
            // 
            // DoiTuong
            // 
            DoiTuong.DataPropertyName = "DoiTuong";
            DoiTuong.HeaderText = "Đối tượng";
            DoiTuong.MinimumWidth = 6;
            DoiTuong.Name = "DoiTuong";
            DoiTuong.ReadOnly = true;
            // 
            // SoTien
            // 
            SoTien.DataPropertyName = "SoTien";
            SoTien.HeaderText = "Số tiền";
            SoTien.MinimumWidth = 6;
            SoTien.Name = "SoTien";
            SoTien.ReadOnly = true;
            // 
            // NoiDung
            // 
            NoiDung.DataPropertyName = "NoiDung";
            NoiDung.HeaderText = "Nội dung";
            NoiDung.MinimumWidth = 6;
            NoiDung.Name = "NoiDung";
            NoiDung.ReadOnly = true;
            // 
            // NgayTao
            // 
            NgayTao.DataPropertyName = "NgayTao";
            NgayTao.HeaderText = "Ngày tạo";
            NgayTao.MinimumWidth = 6;
            NgayTao.Name = "NgayTao";
            NgayTao.ReadOnly = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cboTen);
            groupBox1.Controls.Add(btnXuat);
            groupBox1.Controls.Add(btnNhap);
            groupBox1.Controls.Add(btnTimKiem);
            groupBox1.Controls.Add(btnThoat);
            groupBox1.Controls.Add(btnHuyBo);
            groupBox1.Controls.Add(btnLuu);
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(btnSua);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Controls.Add(txtSoTien);
            groupBox1.Controls.Add(txtNoiDung);
            groupBox1.Controls.Add(cboDoiTuong);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(cboLoaiPhieu);
            groupBox1.Controls.Add(dtpNgay);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(13, 13);
            groupBox1.Margin = new Padding(3, 4, 3, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 4, 3, 4);
            groupBox1.Size = new Size(1007, 180);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Lập phiếu";
            // 
            // cboTen
            // 
            cboTen.FormattingEnabled = true;
            cboTen.Location = new Point(398, 77);
            cboTen.Name = "cboTen";
            cboTen.Size = new Size(261, 28);
            cboTen.TabIndex = 59;
            cboTen.SelectedIndexChanged += cboTen_SelectedIndexChanged_1;
            cboTen.Click += cboTen_SelectedIndexChanged_1;
            // 
            // btnXuat
            // 
            btnXuat.BackColor = Color.Pink;
            btnXuat.Location = new Point(899, 119);
            btnXuat.Margin = new Padding(2, 1, 2, 1);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(93, 31);
            btnXuat.TabIndex = 58;
            btnXuat.Text = "Xuất...";
            btnXuat.UseVisualStyleBackColor = false;
            btnXuat.Click += btnXuat_Click;
            // 
            // btnNhap
            // 
            btnNhap.BackColor = Color.BlueViolet;
            btnNhap.Location = new Point(899, 74);
            btnNhap.Margin = new Padding(2, 1, 2, 1);
            btnNhap.Name = "btnNhap";
            btnNhap.Size = new Size(93, 33);
            btnNhap.TabIndex = 57;
            btnNhap.Text = "Nhập...";
            btnNhap.UseVisualStyleBackColor = false;
            // 
            // btnTimKiem
            // 
            btnTimKiem.BackColor = Color.SpringGreen;
            btnTimKiem.Location = new Point(899, 35);
            btnTimKiem.Margin = new Padding(2, 1, 2, 1);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(93, 33);
            btnTimKiem.TabIndex = 56;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = false;
            // 
            // btnThoat
            // 
            btnThoat.BackColor = Color.PaleGoldenrod;
            btnThoat.Location = new Point(783, 119);
            btnThoat.Margin = new Padding(3, 4, 3, 4);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(102, 31);
            btnThoat.TabIndex = 55;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = false;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnHuyBo
            // 
            btnHuyBo.Location = new Point(783, 74);
            btnHuyBo.Margin = new Padding(3, 4, 3, 4);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(102, 31);
            btnHuyBo.TabIndex = 54;
            btnHuyBo.Text = "Hủy bỏ";
            btnHuyBo.UseVisualStyleBackColor = true;
            btnHuyBo.Click += btnHuyBo_Click;
            // 
            // btnLuu
            // 
            btnLuu.BackColor = Color.CornflowerBlue;
            btnLuu.ForeColor = Color.Black;
            btnLuu.Location = new Point(783, 35);
            btnLuu.Margin = new Padding(3, 4, 3, 4);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(102, 33);
            btnLuu.TabIndex = 53;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.LimeGreen;
            btnXoa.ForeColor = Color.Black;
            btnXoa.Location = new Point(673, 119);
            btnXoa.Margin = new Padding(3, 4, 3, 4);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(102, 31);
            btnXoa.TabIndex = 52;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.Yellow;
            btnSua.Location = new Point(673, 76);
            btnSua.Margin = new Padding(3, 4, 3, 4);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(102, 31);
            btnSua.TabIndex = 51;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.Red;
            btnThem.Location = new Point(673, 35);
            btnThem.Margin = new Padding(3, 4, 3, 4);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(102, 31);
            btnThem.TabIndex = 50;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // txtSoTien
            // 
            txtSoTien.Location = new Point(398, 37);
            txtSoTien.Name = "txtSoTien";
            txtSoTien.Size = new Size(261, 27);
            txtSoTien.TabIndex = 49;
            // 
            // txtNoiDung
            // 
            txtNoiDung.Location = new Point(112, 119);
            txtNoiDung.Name = "txtNoiDung";
            txtNoiDung.Size = new Size(191, 27);
            txtNoiDung.TabIndex = 47;
            // 
            // cboDoiTuong
            // 
            cboDoiTuong.FormattingEnabled = true;
            cboDoiTuong.Location = new Point(112, 77);
            cboDoiTuong.Name = "cboDoiTuong";
            cboDoiTuong.Size = new Size(191, 28);
            cboDoiTuong.TabIndex = 46;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(325, 40);
            label6.Name = "label6";
            label6.Size = new Size(55, 20);
            label6.TabIndex = 45;
            label6.Text = "Số tiền";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(26, 120);
            label5.Name = "label5";
            label5.Size = new Size(74, 20);
            label5.TabIndex = 44;
            label5.Text = "Nội dung:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(26, 80);
            label3.Name = "label3";
            label3.Size = new Size(80, 20);
            label3.TabIndex = 43;
            label3.Text = "Đối tượng:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(26, 40);
            label2.Name = "label2";
            label2.Size = new Size(81, 20);
            label2.TabIndex = 42;
            label2.Text = "Loại phiếu:";
            // 
            // cboLoaiPhieu
            // 
            cboLoaiPhieu.FormattingEnabled = true;
            cboLoaiPhieu.Location = new Point(113, 36);
            cboLoaiPhieu.Name = "cboLoaiPhieu";
            cboLoaiPhieu.Size = new Size(190, 28);
            cboLoaiPhieu.TabIndex = 41;
            // 
            // dtpNgay
            // 
            dtpNgay.Location = new Point(398, 117);
            dtpNgay.Name = "dtpNgay";
            dtpNgay.Size = new Size(261, 27);
            dtpNgay.TabIndex = 40;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(325, 80);
            label4.Name = "label4";
            label4.Size = new Size(35, 20);
            label4.TabIndex = 38;
            label4.Text = "Tên:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(325, 120);
            label1.Name = "label1";
            label1.Size = new Size(67, 20);
            label1.TabIndex = 0;
            label1.Text = "Ngày (*):";
            // 
            // frmThuChi
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1032, 517);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "frmThuChi";
            Text = "frmThuChi";
            Load += frmThuChi_Load;
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvThuChi).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox2;
        private DataGridView dgvThuChi;
        private GroupBox groupBox1;
        private ComboBox cboLoaiPhieu;
        private DateTimePicker dtpNgay;
        private Label label4;
        private Label label1;
        private TextBox txtNoiDung;
        private ComboBox cboDoiTuong;
        private Label label6;
        private Label label5;
        private Label label3;
        private Label label2;
        private TextBox txtSoTien;
        private Button btnXuat;
        private Button btnNhap;
        private Button btnTimKiem;
        private Button btnThoat;
        private Button btnHuyBo;
        private Button btnLuu;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private DataGridViewTextBoxColumn LoaiPhieu;
        private DataGridViewTextBoxColumn Ten;
        private DataGridViewTextBoxColumn DoiTuong;
        private DataGridViewTextBoxColumn SoTien;
        private DataGridViewTextBoxColumn NoiDung;
        private DataGridViewTextBoxColumn NgayTao;
        private ComboBox cboTen;
    }
}