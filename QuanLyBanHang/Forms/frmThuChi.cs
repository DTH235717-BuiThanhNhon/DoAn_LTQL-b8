using ClosedXML.Excel;
using QuanLyBanHang.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyBanHang.Forms
{
    public partial class frmThuChi : Form
    {
        QLBHDbContext context = new QLBHDbContext();

        // Sự kiện dùng để báo cho frmCongNo (và các form khác) biết dữ liệu đã thay đổi
        public delegate void DataChangedHandler();
        public event DataChangedHandler OnDataChanged;

        bool xuLyThem = false;
        int id;

        // Class phụ trợ để chứa dữ liệu gộp từ Khách hàng và Nhân viên
        public class DoiTacCombo
        {
            public string Ten { get; set; }
            public string LoaiDoiTuong { get; set; }
        }

        public frmThuChi()
        {
            InitializeComponent();
            // Đăng ký sự kiện: Khi chọn Tên thì tự điền loại Đối tượng
            cboTen.SelectedIndexChanged += cboTen_SelectedIndexChanged_1;
        }

        // =============================
        // BẬT TẮT CHỨC NĂNG
        // =============================
        private void BatTatChucNang(bool giaTri)
        {
            cboLoaiPhieu.Enabled = giaTri;
            cboTen.Enabled = giaTri;

            // cboDoiTuong luôn bị mờ (false) vì hệ thống sẽ tự động điền dựa vào cboTen
            cboDoiTuong.Enabled = false;

            txtSoTien.Enabled = giaTri;
            txtNoiDung.Enabled = giaTri;
            dtpNgay.Enabled = giaTri;

            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
            btnTimKiem.Enabled = !giaTri;
            btnNhap.Enabled = !giaTri; // Nếu form của bạn có nút Nhập
            btnXuat.Enabled = !giaTri;
        }

        // =============================
        // LOAD FORM VÀ COMBOBOX
        // =============================
        private void frmThuChi_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);

            cboLoaiPhieu.Items.Clear();
            cboLoaiPhieu.Items.AddRange(new string[] { "Thu", "Chi" });

            LoadAllNamesToCombo();
            LoadData();
        }

        // HÀM QUAN TRỌNG: Nạp tất cả Khách hàng, Nhân viên vào cboTen
        private void LoadAllNamesToCombo()
        {
            using (var db = new QLBHDbContext())
            {
                var dsKhachHang = db.KhachHang.Select(x => new DoiTacCombo { Ten = x.HoVaTen, LoaiDoiTuong = "Khách hàng" }).ToList();
                var dsNhanVien = db.NhanVien.Select(x => new DoiTacCombo { Ten = x.HoVaTen, LoaiDoiTuong = "Nhân viên" }).ToList();

                var tongHop = dsKhachHang.Concat(dsNhanVien).ToList();

                // LƯU Ý QUAN TRỌNG: Bắt buộc phải gán Display và Value TRƯỚC DataSource
                cboTen.DisplayMember = "Ten";
                cboTen.ValueMember = "LoaiDoiTuong";
                cboTen.DataSource = tongHop;

                cboTen.SelectedIndex = -1;
            }
        }

        // LOGIC LIÊN KẾT: Chọn Tên -> Tự nhảy Đối Tượng


        // =============================
        // LOAD DATA GRIDVIEW
        // =============================
        private void LoadData()
        {
            context = new QLBHDbContext();
            var ds = context.PhieuThuChi
                .OrderByDescending(p => p.NgayTao)
                .Select(p => new
                {
                    p.MaPhieu,
                    p.LoaiPhieu,
                    p.Ten,
                    p.DoiTuong,
                    p.SoTien,
                    p.NoiDung,
                    p.NgayTao
                }).ToList();

            dgvThuChi.DataSource = ds;

            if (dgvThuChi.Columns["MaPhieu"] != null) dgvThuChi.Columns["MaPhieu"].Visible = false;
            if (dgvThuChi.Columns["SoTien"] != null) dgvThuChi.Columns["SoTien"].DefaultCellStyle.Format = "N0";
        }

        // =============================
        // CLICK DATA GRIDVIEW
        // =============================
        private void dgvThuChi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && !btnLuu.Enabled)
            {
                id = Convert.ToInt32(dgvThuChi.Rows[e.RowIndex].Cells["MaPhieu"].Value);

                var p = context.PhieuThuChi.Find(id);
                if (p != null)
                {
                    cboLoaiPhieu.Text = p.LoaiPhieu;
                    cboDoiTuong.Text = p.DoiTuong;
                    cboTen.Text = p.Ten;
                    txtSoTien.Text = p.SoTien.ToString("N0");
                    txtNoiDung.Text = p.NoiDung;
                    dtpNgay.Value = p.NgayTao;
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

            cboLoaiPhieu.SelectedIndex = -1;
            cboDoiTuong.Text = "";
            cboTen.SelectedIndex = -1;
            cboTen.Text = "";
            txtSoTien.Clear();
            txtNoiDung.Clear();
            dtpNgay.Value = DateTime.Now;
        }

        // =============================
        // SỬA
        // =============================
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvThuChi.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn phiếu cần sửa!", "Thông báo");
                return;
            }

            xuLyThem = false;
            BatTatChucNang(true);

            id = Convert.ToInt32(dgvThuChi.CurrentRow.Cells["MaPhieu"].Value);

            var p = context.PhieuThuChi.Find(id);
            if (p != null)
            {
                cboLoaiPhieu.Text = p.LoaiPhieu;
                cboDoiTuong.Text = p.DoiTuong;
                cboTen.Text = p.Ten;
                txtSoTien.Text = p.SoTien.ToString("N0");
                txtNoiDung.Text = p.NoiDung;
                dtpNgay.Value = p.NgayTao;
            }
        }

        // =============================
        // LƯU
        // =============================
        // =============================
        // LƯU
        // =============================
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cboTen.Text) || string.IsNullOrWhiteSpace(cboLoaiPhieu.Text))
            {
                MessageBox.Show("Vui lòng chọn loại phiếu và đối tượng (tên)!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Loại bỏ dấu phẩy/chấm ngàn trước khi parse tiền
            string tienStr = txtSoTien.Text.Replace(",", "").Replace(".", "");
            if (!decimal.TryParse(tienStr, out decimal soTien))
            {
                MessageBox.Show("Số tiền không hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (xuLyThem)
                {
                    PhieuThuChi p = new PhieuThuChi();
                    p.LoaiPhieu = cboLoaiPhieu.Text;
                    p.DoiTuong = cboDoiTuong.Text;
                    p.Ten = cboTen.Text;
                    p.SoTien = soTien;
                    p.NoiDung = txtNoiDung.Text;
                    p.NgayTao = dtpNgay.Value;

                    context.PhieuThuChi.Add(p); // Thêm mới thì vẫn dùng Add bình thường
                }
                else
                {
                    var p = context.PhieuThuChi.Find(id);
                    if (p != null)
                    {
                        p.LoaiPhieu = cboLoaiPhieu.Text;
                        p.DoiTuong = cboDoiTuong.Text;
                        p.Ten = cboTen.Text;
                        p.SoTien = soTien;
                        p.NoiDung = txtNoiDung.Text;
                        p.NgayTao = dtpNgay.Value;

                        // ĐÃ XÓA DÒNG: context.PhieuThuChi.Update(p);
                        // Vì EF Core dùng Find() đã tự động theo dõi (track) sự thay đổi rồi!
                    }
                }

                context.SaveChanges();

                OnDataChanged?.Invoke();

                LoadData();
                BatTatChucNang(false);
                MessageBox.Show("Lưu phiếu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =============================
        // XÓA
        // =============================
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvThuChi.CurrentRow == null) return;

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa phiếu này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dgvThuChi.CurrentRow.Cells["MaPhieu"].Value);

                var p = context.PhieuThuChi.Find(id);
                if (p != null)
                {
                    context.PhieuThuChi.Remove(p);
                    context.SaveChanges();

                    OnDataChanged?.Invoke();
                }

                LoadData();
            }
        }

        // =============================
        // HỦY BỎ
        // =============================
        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            LoadData();
        }

        // =============================
        // TÌM KIẾM
        // =============================
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = cboTen.Text.ToLower();

            var ds = context.PhieuThuChi
                .Where(p => p.Ten.ToLower().Contains(tuKhoa) || p.NoiDung.ToLower().Contains(tuKhoa))
                .OrderByDescending(p => p.NgayTao)
                .Select(p => new
                {
                    p.MaPhieu,
                    p.LoaiPhieu,
                    p.Ten,
                    p.DoiTuong,
                    p.SoTien,
                    p.NoiDung,
                    p.NgayTao
                }).ToList();

            dgvThuChi.DataSource = ds;
        }

        // =============================
        // XUẤT EXCEL
        // =============================
        private void btnXuat_Click(object sender, EventArgs e)
        {
            SaveFileDialog save = new SaveFileDialog();
            save.Filter = "Excel Workbook|*.xlsx";
            save.FileName = "DanhSachThuChi_" + DateTime.Now.ToString("ddMMyyyy");

            if (save.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();

                    table.Columns.Add("Loại phiếu");
                    table.Columns.Add("Tên");
                    table.Columns.Add("Đối tượng");
                    table.Columns.Add("Số tiền", typeof(decimal)); // Định dạng số cho Excel
                    table.Columns.Add("Nội dung");
                    table.Columns.Add("Ngày tạo");

                    var dsThuChi = context.PhieuThuChi.OrderByDescending(p => p.NgayTao).ToList();

                    foreach (var p in dsThuChi)
                    {
                        table.Rows.Add(p.LoaiPhieu, p.Ten, p.DoiTuong, p.SoTien, p.NoiDung, p.NgayTao.ToString("dd/MM/yyyy"));
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var ws = wb.Worksheets.Add("ThuChi");
                        ws.Cell(1, 1).InsertTable(table);
                        ws.Columns().AdjustToContents();
                        wb.SaveAs(save.FileName);
                    }

                    MessageBox.Show("Xuất Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xuất file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        

        private void cboTen_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cboDoiTuong == null || cboTen == null) return;

            // 2. Chỉ nhảy dữ liệu khi combobox đang được bật (tức là lúc người dùng đang thao tác Thêm/Sửa)
            if (cboTen.Enabled)
            {
                // 3. Ép kiểu an toàn bằng "is DoiTacCombo", không dùng .ToString() nên không bao giờ lo lỗi Null
                if (cboTen.SelectedItem is DoiTacCombo dt)
                {
                    cboDoiTuong.Text = dt.LoaiDoiTuong;
                }
                else if (cboTen.SelectedIndex == -1)
                {
                    cboDoiTuong.Text = ""; // Xóa rỗng nếu không chọn gì
                }
            }
        }
    }
}
