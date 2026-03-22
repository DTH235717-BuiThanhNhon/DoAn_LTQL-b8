using ClosedXML.Excel;
using QuanLyBanHang.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyBanHang.Forms
{
    public partial class frmKhachHang : Form
    {
        QLBHDbContext context = new QLBHDbContext();
        bool xuLyThem = false;
        int id;

        public frmKhachHang()
        {
            InitializeComponent();
        }

        // =============================
        // BẬT / TẮT TRẠNG THÁI
        // =============================
        private void BatTatChucNang(bool giaTri)
        {
            // Các ô nhập liệu
            txtHoVaTen.Enabled = giaTri;
            txtDienThoai.Enabled = giaTri;
            txtDiaChi.Enabled = giaTri;
            cboLoaiKH.Enabled = giaTri;

            // Nút Thao tác
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
            btnNhap.Enabled = !giaTri;
            btnXuat.Enabled = !giaTri;
        }

        // =============================
        // RESET DỮ LIỆU Ô NHẬP
        // =============================
        private void ResetInputs()
        {
            txtHoVaTen.Clear();
            txtDienThoai.Clear();
            txtDiaChi.Clear();
            cboLoaiKH.SelectedIndex = -1;

            // Xóa luôn ô tìm kiếm để reset lại lưới tự động
            txtTimKiem.Clear();
        }

        // =============================
        // LOAD FORM
        // =============================
        private void frmKhachHang_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);

            cboLoaiKH.Items.Clear();
            cboLoaiKH.Items.Add("Sỉ");
            cboLoaiKH.Items.Add("Lẻ");

            LoadData();
        }

        // =============================
        // LOAD DATA
        // =============================
        private void LoadData()
        {
            var ds = context.KhachHang.Select(k => new
            {
                k.ID,
                k.HoVaTen,
                k.LoaiKhachHang,
                k.DienThoai,
                k.DiaChi
            }).ToList();

            dataGridView1.DataSource = ds;

            if (dataGridView1.Columns["ID"] != null)
                dataGridView1.Columns["ID"].Visible = false;
        }

        // =============================
        // CLICK GRID (ĐỔ DỮ LIỆU LÊN Ô)
        // =============================
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && !btnLuu.Enabled)
            {
                id = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["ID"].Value);

                var kh = context.KhachHang.Find(id);
                if (kh != null)
                {
                    txtHoVaTen.Text = kh.HoVaTen;
                    txtDienThoai.Text = kh.DienThoai;
                    txtDiaChi.Text = kh.DiaChi;
                    cboLoaiKH.Text = kh.LoaiKhachHang;
                }
            }
        }

        // =============================
        // THÊM
        // =============================
        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);

            // Dùng hàm Reset để dọn dẹp sạch sẽ trước khi thêm
            ResetInputs();
            txtHoVaTen.Focus();
        }

        // =============================
        // SỬA
        // =============================
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;

            xuLyThem = false;
            BatTatChucNang(true);

            id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value);
        }

        // =============================
        // LƯU
        // =============================
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoVaTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên khách hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoVaTen.Focus();
                return;
            }

            if (xuLyThem)
            {
                KhachHang kh = new KhachHang();
                kh.HoVaTen = txtHoVaTen.Text;
                kh.DienThoai = txtDienThoai.Text;
                kh.DiaChi = txtDiaChi.Text;
                kh.LoaiKhachHang = cboLoaiKH.Text;
                kh.CongNo = 0;

                context.KhachHang.Add(kh);
            }
            else
            {
                var kh = context.KhachHang.Find(id);
                if (kh != null)
                {
                    kh.HoVaTen = txtHoVaTen.Text;
                    kh.DienThoai = txtDienThoai.Text;
                    kh.DiaChi = txtDiaChi.Text;
                    kh.LoaiKhachHang = cboLoaiKH.Text;

                    context.KhachHang.Update(kh);
                }
            }

            context.SaveChanges();
            MessageBox.Show("Lưu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ResetInputs();
            LoadData();
            BatTatChucNang(false);
        }

        // =============================
        // XÓA
        // =============================
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa khách hàng này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value);

                var kh = context.KhachHang.Find(id);
                if (kh != null)
                {
                    context.KhachHang.Remove(kh);
                    context.SaveChanges();
                }

                ResetInputs();
                LoadData();
            }
        }

        // =============================
        // HỦY BỎ
        // =============================
        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            ResetInputs(); // Gọi hàm này để xóa sạch cả ô tìm kiếm và các ô nhập liệu
            BatTatChucNang(false);
            LoadData(); // Load lại toàn bộ data gốc
        }

        // =============================
        // TÌM KIẾM
        // =============================
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.ToLower();

            var ds = context.KhachHang
                .Where(k => k.HoVaTen.ToLower().Contains(tuKhoa) || k.DienThoai.Contains(tuKhoa))
                .Select(k => new
                {
                    k.ID,
                    k.HoVaTen,
                    k.LoaiKhachHang,
                    k.DienThoai,
                    k.DiaChi
                }).ToList();

            dataGridView1.DataSource = ds;
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            btnTimKiem.PerformClick();
        }

        // =============================
        // NHẬP EXCEL
        // =============================
        private void btnNhap_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Excel|*.xlsx";

            if (open.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (XLWorkbook wb = new XLWorkbook(open.FileName))
                    {
                        var ws = wb.Worksheet(1);
                        var rows = ws.RangeUsed().RowsUsed().Skip(1);

                        foreach (var r in rows)
                        {
                            KhachHang kh = new KhachHang();
                            kh.HoVaTen = r.Cell(1).Value.ToString();
                            kh.LoaiKhachHang = r.Cell(2).Value.ToString();
                            kh.DienThoai = r.Cell(3).Value.ToString();
                            kh.DiaChi = r.Cell(4).Value.ToString();
                            kh.CongNo = 0;

                            context.KhachHang.Add(kh);
                        }

                        context.SaveChanges();
                    }

                    LoadData();
                    MessageBox.Show("Nhập Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        // =============================
        // XUẤT EXCEL
        // =============================
        private void btnXuat_Click(object sender, EventArgs e)
        {
            SaveFileDialog save = new SaveFileDialog();
            save.Filter = "Excel|*.xlsx";
            save.FileName = "KhachHang_" + DateTime.Now.ToString("ddMMyyyy");

            if (save.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();

                    table.Columns.Add("Họ tên");
                    table.Columns.Add("Loại KH");
                    table.Columns.Add("Điện thoại");
                    table.Columns.Add("Địa chỉ");

                    foreach (var k in context.KhachHang)
                    {
                        table.Rows.Add(k.HoVaTen, k.LoaiKhachHang, k.DienThoai, k.DiaChi);
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "KhachHang");
                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(save.FileName);
                    }

                    MessageBox.Show("Xuất Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        // =============================
        // THOÁT
        // =============================
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}