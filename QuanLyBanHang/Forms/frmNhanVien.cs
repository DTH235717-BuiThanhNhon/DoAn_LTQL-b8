using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using ClosedXML.Excel;
using QuanLyBanHang.Data;

namespace QuanLyBanHang.Forms
{
    public partial class frmNhanVien : Form
    {
        QLBHDbContext context = new QLBHDbContext();
        bool xuLyThem = false;
        int id;

        public frmNhanVien()
        {
            InitializeComponent();
        }

        // =============================
        // BẬT / TẮT TRẠNG THÁI
        // =============================
        void BatTatChucNang(bool giaTri)
        {
            // Bật/tắt các ô nhập liệu
            txtHoVaTen.Enabled = giaTri;
            txtDienThoai.Enabled = giaTri;
            txtDiaChi.Enabled = giaTri;
            txtTenDangNhap.Enabled = giaTri;
            txtMatKhau.Enabled = giaTri;
            cboQuyenHan.Enabled = giaTri;

            // Bật/tắt nút Lưu, Hủy
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;

            // Bật/tắt các nút chức năng (ngược lại với nhập liệu)
            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
            btnNhap.Enabled = !giaTri;
            btnXuat.Enabled = !giaTri;

            // Lưu ý: Tuyệt đối KHÔNG đưa btnTimKiem và txtTimKiem vào đây 
            // để chúng luôn được hoạt động mọi lúc.
        }

        // =============================
        // LOAD DATA TỪ DATABASE
        // =============================
        void LoadDuLieu()
        {
            var ds = context.NhanVien.Select(nv => new
            {
                nv.ID,
                nv.HoVaTen,
                nv.DienThoai,
                nv.DiaChi,
                nv.TenDangNhap,
                nv.MatKhau,
                nv.QuyenHan
            }).ToList();

            dgvNhanVien.DataSource = ds;

            // Ẩn cột ID cho đẹp
            if (dgvNhanVien.Columns["ID"] != null)
                dgvNhanVien.Columns["ID"].Visible = false;
        }

        // =============================
        // LOAD FORM
        // =============================
        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);

            cboQuyenHan.Items.Clear();
            cboQuyenHan.Items.Add("Admin");
            cboQuyenHan.Items.Add("NhanVien");
            cboQuyenHan.Items.Add("Kho");

            LoadDuLieu();
        }

        // =============================
        // CLICK LƯỚI ĐỂ ĐỔ DỮ LIỆU LÊN Ô NHẬP (Thay cho DataBinding)
        // =============================
        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Chỉ cho phép click để xem thông tin khi KHÔNG PHẢI đang Thêm/Sửa
            if (e.RowIndex >= 0 && !btnLuu.Enabled)
            {
                id = Convert.ToInt32(dgvNhanVien.Rows[e.RowIndex].Cells["ID"].Value);

                var nv = context.NhanVien.Find(id);
                if (nv != null)
                {
                    txtHoVaTen.Text = nv.HoVaTen;
                    txtDienThoai.Text = nv.DienThoai;
                    txtDiaChi.Text = nv.DiaChi;
                    txtTenDangNhap.Text = nv.TenDangNhap;
                    txtMatKhau.Text = nv.MatKhau;
                    cboQuyenHan.Text = nv.QuyenHan;
                }
            }
        }

        // =============================
        // NÚT THÊM
        // =============================
        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);

            // Xóa trắng để nhập mới
            txtHoVaTen.Clear();
            txtDienThoai.Clear();
            txtDiaChi.Clear();
            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            cboQuyenHan.SelectedIndex = -1;

            txtHoVaTen.Focus();
        }

        // =============================
        // NÚT SỬA
        // =============================
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow == null) return;

            xuLyThem = false;
            BatTatChucNang(true);

            id = Convert.ToInt32(dgvNhanVien.CurrentRow.Cells["ID"].Value);
            txtHoVaTen.Focus();
        }

        // =============================
        // NÚT XÓA
        // =============================
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow == null) return;

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa nhân viên này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dgvNhanVien.CurrentRow.Cells["ID"].Value);

                var nv = context.NhanVien.Find(id);
                if (nv != null)
                {
                    context.NhanVien.Remove(nv);
                    context.SaveChanges();
                }

                LoadDuLieu();
                MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // =============================
        // NÚT LƯU
        // =============================
        private void btnLuu_Click(object sender, EventArgs e)
        {
            // Bắt lỗi cơ bản
            if (string.IsNullOrWhiteSpace(txtHoVaTen.Text) || string.IsNullOrWhiteSpace(txtTenDangNhap.Text))
            {
                MessageBox.Show("Vui lòng nhập đủ Họ tên và Tên đăng nhập!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (xuLyThem)
            {
                // Logic Thêm mới
                NhanVien nv = new NhanVien();
                nv.HoVaTen = txtHoVaTen.Text;
                nv.DienThoai = txtDienThoai.Text;
                nv.DiaChi = txtDiaChi.Text;
                nv.TenDangNhap = txtTenDangNhap.Text;
                nv.MatKhau = txtMatKhau.Text;
                nv.QuyenHan = cboQuyenHan.Text;

                context.NhanVien.Add(nv);
            }
            else
            {
                // Logic Cập nhật
                var nv = context.NhanVien.Find(id);
                if (nv != null)
                {
                    nv.HoVaTen = txtHoVaTen.Text;
                    nv.DienThoai = txtDienThoai.Text;
                    nv.DiaChi = txtDiaChi.Text;
                    nv.TenDangNhap = txtTenDangNhap.Text;
                    nv.MatKhau = txtMatKhau.Text;
                    nv.QuyenHan = cboQuyenHan.Text;

                    context.NhanVien.Update(nv);
                }
            }

            context.SaveChanges();
            MessageBox.Show("Lưu dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            LoadDuLieu();
            BatTatChucNang(false);
        }

        // =============================
        // NÚT HỦY BỎ
        // =============================
        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            LoadDuLieu();
        }

        // =============================
        // TÌM KIẾM (Bằng TextBox txtTimKiem)
        // =============================
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.ToLower();

            var ds = context.NhanVien
                .Where(x => x.HoVaTen.ToLower().Contains(tuKhoa) ||
                            x.TenDangNhap.ToLower().Contains(tuKhoa) ||
                            x.DienThoai.Contains(tuKhoa)) // Hỗ trợ tìm bằng Họ tên, User, SĐT
                .Select(nv => new
                {
                    nv.ID,
                    nv.HoVaTen,
                    nv.DienThoai,
                    nv.DiaChi,
                    nv.TenDangNhap,
                    nv.MatKhau,
                    nv.QuyenHan
                }).ToList();

            dgvNhanVien.DataSource = ds;
        }

        // Gõ tới đâu tự tìm tới đó
        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            btnTimKiem.PerformClick();
        }

        // =============================
        // NHẬP EXCEL
        // =============================
        private void btnNhap_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Excel|*.xlsx";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (XLWorkbook wb = new XLWorkbook(ofd.FileName))
                    {
                        var ws = wb.Worksheet(1);
                        var rows = ws.RangeUsed().RowsUsed().Skip(1);

                        foreach (var r in rows)
                        {
                            NhanVien nv = new NhanVien();
                            nv.HoVaTen = r.Cell(1).Value.ToString();
                            nv.DienThoai = r.Cell(2).Value.ToString();
                            nv.DiaChi = r.Cell(3).Value.ToString();
                            nv.TenDangNhap = r.Cell(4).Value.ToString();
                            nv.MatKhau = r.Cell(5).Value.ToString();
                            nv.QuyenHan = r.Cell(6).Value.ToString();

                            context.NhanVien.Add(nv);
                        }
                        context.SaveChanges();
                    }

                    LoadDuLieu();
                    MessageBox.Show("Nhập dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi nhập: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // =============================
        // XUẤT EXCEL
        // =============================
        private void btnXuat_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel|*.xlsx";
            sfd.FileName = "DanhSachNhanVien_" + DateTime.Now.ToString("ddMMyyyy");

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable dt = new DataTable();
                    dt.Columns.Add("Họ và Tên");
                    dt.Columns.Add("Điện thoại");
                    dt.Columns.Add("Địa chỉ");
                    dt.Columns.Add("Tên đăng nhập");
                    dt.Columns.Add("Mật khẩu");
                    dt.Columns.Add("Quyền hạn");

                    var list = context.NhanVien.ToList();

                    foreach (var nv in list)
                    {
                        dt.Rows.Add(nv.HoVaTen, nv.DienThoai, nv.DiaChi, nv.TenDangNhap, nv.MatKhau, nv.QuyenHan);
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(dt, "NhanVien");
                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(sfd.FileName);
                    }

                    MessageBox.Show("Xuất Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xuất: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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