using ClosedXML.Excel;
using QuanLyBanHang.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyBanHang.Forms
{
    public partial class frmNhaCungCap : Form
    {
        QLBHDbContext context = new QLBHDbContext();
        bool xuLyThem = false;
        int id;

        public frmNhaCungCap()
        {
            InitializeComponent();
        }

        void BatTatChucNang(bool giaTri)
        {
            txtTenNCC.Enabled = giaTri;
            txtDiaChi.Enabled = giaTri;
            txtDienThoai.Enabled = giaTri;
            cboTrangThai.Enabled = giaTri;

            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
            btnTimKiem.Enabled = !giaTri;
            btnNhap.Enabled = !giaTri;
            btnXuat.Enabled = !giaTri;
        }

        void LoadData()
        {
            var ds = context.NhaCungCap.ToList();

            BindingSource bs = new BindingSource();
            bs.DataSource = ds;

            // Chỉ cần đổ dữ liệu vào DataGridView, không cần DataBindings cho Textbox nữa
            dgvNhaCungCap.DataSource = bs;

            // Ẩn ID
            if (dgvNhaCungCap.Columns["MaNCC"] != null)
                dgvNhaCungCap.Columns["MaNCC"].Visible = false;
        }

        private void frmNhaCungCap_Load(object sender, EventArgs e)
        {
            cboTrangThai.Items.Add("Hoạt động");
            cboTrangThai.Items.Add("Ngừng");

            BatTatChucNang(false);
            LoadData();
        }

        // ================= THÊM =================
        // ================= THÊM =================
        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);

            // THÊM 4 DÒNG NÀY VÀO: 
            // Ngắt kết nối Binding để khi Clear text không làm thay đổi dữ liệu của dòng đang chọn
            txtTenNCC.DataBindings.Clear();
            txtDiaChi.DataBindings.Clear();
            txtDienThoai.DataBindings.Clear();
            cboTrangThai.DataBindings.Clear();

            // Sau khi ngắt kết nối thì xóa trắng bình thường
            txtTenNCC.Clear();
            txtDiaChi.Clear();
            txtDienThoai.Clear();
            cboTrangThai.SelectedIndex = 0;
        }

        // ================= SỬA =================
        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);

            id = Convert.ToInt32(dgvNhaCungCap.CurrentRow.Cells["MaNCC"].Value);
        }

        // ================= LƯU =================
        // ================= LƯU =================
        private void btnLuu_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra kỹ dữ liệu đầu vào (Validation)
            if (string.IsNullOrWhiteSpace(txtTenNCC.Text))
            {
                MessageBox.Show("Vui lòng nhập tên nhà cung cấp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenNCC.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDiaChi.Text))
            {
                MessageBox.Show("Vui lòng nhập địa chỉ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiaChi.Focus();
                return;
            }

            // Bọc trong try-catch để bắt lỗi Database và chống văng App
            try
            {
                if (xuLyThem)
                {
                    NhaCungCap ncc = new NhaCungCap();
                    ncc.TenNCC = txtTenNCC.Text;
                    ncc.DiaChi = txtDiaChi.Text;
                    ncc.SoDienThoai = txtDienThoai.Text;
                    ncc.TrangThai = cboTrangThai.Text;

                    context.NhaCungCap.Add(ncc);
                }
                else
                {
                    var ncc = context.NhaCungCap.Find(id);
                    if (ncc != null)
                    {
                        ncc.TenNCC = txtTenNCC.Text;
                        ncc.DiaChi = txtDiaChi.Text;
                        ncc.SoDienThoai = txtDienThoai.Text;
                        ncc.TrangThai = cboTrangThai.Text;

                        context.NhaCungCap.Update(ncc);
                    }
                }

                context.SaveChanges();
                MessageBox.Show("Lưu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadData();
                BatTatChucNang(false);
            }
            catch (Exception ex)
            {
                // 2. Nếu có lỗi xảy ra, thông báo cho người dùng
                string chiTietLoi = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                MessageBox.Show("Lỗi khi lưu vào Database:\n" + chiTietLoi, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

                // 3. QUAN TRỌNG: Khởi tạo lại context để dọn dẹp cái Entity bị lỗi đang mắc kẹt
                context = new QLBHDbContext();
                LoadData();
            }
        }

        // ================= XÓA =================
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xóa nhà cung cấp?", "Xác nhận",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dgvNhaCungCap.CurrentRow.Cells["MaNCC"].Value);

                var ncc = context.NhaCungCap.Find(id);
                if (ncc != null)
                {
                    context.NhaCungCap.Remove(ncc);
                    context.SaveChanges();
                }

                LoadData();
            }
        }

        // ================= HỦY =================
        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            LoadData();
            BatTatChucNang(false);
        }

        // ================= THOÁT =================
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ================= TÌM KIẾM =================
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTenNCC.Text.ToLower();

            var ds = context.NhaCungCap
                .Where(x => x.TenNCC.ToLower().Contains(tuKhoa))
                .ToList();

            dgvNhaCungCap.DataSource = ds;
        }

        // ================= NHẬP EXCEL =================
        private void btnNhap_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Excel|*.xlsx";

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                using (var wb = new XLWorkbook(dlg.FileName))
                {
                    var ws = wb.Worksheet(1);

                    foreach (var row in ws.RowsUsed().Skip(1))
                    {
                        NhaCungCap ncc = new NhaCungCap();
                        ncc.TenNCC = row.Cell(1).Value.ToString();
                        ncc.DiaChi = row.Cell(2).Value.ToString();
                        ncc.SoDienThoai = row.Cell(3).Value.ToString();
                        ncc.TrangThai = row.Cell(4).Value.ToString();

                        context.NhaCungCap.Add(ncc);
                    }
                    context.SaveChanges();
                }

                LoadData();
                MessageBox.Show("Nhập thành công!");
            }
        }

        // ================= XUẤT EXCEL =================
        private void btnXuat_Click(object sender, EventArgs e)
        {
            SaveFileDialog dlg = new SaveFileDialog();
            dlg.Filter = "Excel|*.xlsx";

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                var ds = context.NhaCungCap.ToList();

                DataTable table = new DataTable();
                table.Columns.Add("TenNCC");
                table.Columns.Add("DiaChi");
                table.Columns.Add("SoDienThoai");
                table.Columns.Add("TrangThai");

                foreach (var item in ds)
                {
                    table.Rows.Add(
                        item.TenNCC,
                        item.DiaChi,
                        item.SoDienThoai,
                        item.TrangThai
                    );
                }

                using (XLWorkbook wb = new XLWorkbook())
                {
                    wb.Worksheets.Add(table, "NhaCungCap");
                    wb.SaveAs(dlg.FileName);
                }

                MessageBox.Show("Xuất thành công!");
            }
        }

        private void frmNhaCungCap_Load_1(object sender, EventArgs e)
        {

        }
        private void dgvNhaCungCap_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra xem người dùng có click vào dòng dữ liệu hợp lệ không (tránh click vào tiêu đề cột bị lỗi)
            if (e.RowIndex >= 0)
            {
                // Lấy ra dòng đang được bấm
                DataGridViewRow row = dgvNhaCungCap.Rows[e.RowIndex];

                // Đẩy dữ liệu từ dòng đó lên các ô Textbox
                txtTenNCC.Text = row.Cells["TenNCC"].Value?.ToString();
                txtDiaChi.Text = row.Cells["DiaChi"].Value?.ToString();
                txtDienThoai.Text = row.Cells["SoDienThoai"].Value?.ToString();
                cboTrangThai.Text = row.Cells["TrangThai"].Value?.ToString();

                // Cập nhật luôn biến 'id' để nếu bạn bấm nút "Sửa" hoặc "Xóa" thì nó biết đang thao tác với ID nào
                if (row.Cells["MaNCC"].Value != null)
                {
                    id = Convert.ToInt32(row.Cells["MaNCC"].Value);
                }
            }
        }
    }
}