using ClosedXML.Excel;
using QuanLyBanHang.Data;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace QuanLyBanHang.Forms
{
    public partial class frmTonKho : Form
    {
        private QLBHDbContext context;
        private bool isEdit = false;
        private int currentId = -1;
        private bool isLoading = false;

        public frmTonKho()
        {
            InitializeComponent();
        }

        private void frmTonKho_Load(object sender, EventArgs e)
        {
            context = new QLBHDbContext();

            isLoading = true;
            LoadSanPham();
            LoadDuLieuLenLuoi(null);
            isLoading = false;

            SetButtonState(false);
        }

        // ================= UI STATE =================
        private void SetButtonState(bool edit)
        {
            isEdit = edit;

            btnLuu.Enabled = edit;
            btnHuyBo.Enabled = edit;

            btnThem.Enabled = !edit;
            btnSua.Enabled = !edit;
            btnXoa.Enabled = !edit;
            btnNhap.Enabled = !edit;
            btnXuat.Enabled = !edit;

            cboSanPham.Enabled = true;
        }

        // ================= LOAD COMBO =================
        private void LoadSanPham()
        {
            var ds = context.SanPham
                .AsNoTracking()
                .Select(x => new
                {
                    x.ID,
                    x.TenSanPham
                })
                .ToList();

            cboSanPham.DataSource = null;
            cboSanPham.DataSource = ds;
            cboSanPham.DisplayMember = "TenSanPham";
            cboSanPham.ValueMember = "ID";
            cboSanPham.SelectedIndex = -1;
        }

        // ================= LOAD GRID (GIẢI QUYẾT LỖI HIỂN THỊ SP MỚI) =================
        private void LoadDuLieuLenLuoi(int? maSP)
        {
            // Dùng LEFT JOIN: Lấy TẤT CẢ sản phẩm, dù chưa có trong bảng TonKho
            var query = from sp in context.SanPham.AsNoTracking()
                        join tk in context.TonKho.AsNoTracking() on sp.ID equals tk.MaSanPham into tkGroup
                        from tk in tkGroup.DefaultIfEmpty()
                        select new
                        {
                            ID = tk != null ? tk.ID : -1,
                            MaSanPham = sp.ID,
                            TenSanPham = sp.TenSanPham,
                            // Lấy số lượng từ bảng SanPham nếu chưa có trong TonKho
                            TonKho = tk != null ? tk.SoLuongTon : sp.SoLuong,

                            ToiThieu = tk != null ? tk.SoLuongToiThieu : 10,
                            // Lấy giá nhập từ bảng SanPham nếu chưa có trong TonKho
                            GiaNhap = tk != null ? tk.GiaNhapGanNhat : sp.GiaNhap,
                            TrangThai = (tk == null || sp.SoLuong < (tk != null ? tk.SoLuongToiThieu : 10))? "⚠ Thiếu hàng" : "✓ Còn hàng"
                        };

            // Tìm kiếm theo mã SP nếu có
            if (maSP.HasValue && maSP.Value > 0)
            {
                query = query.Where(t => t.MaSanPham == maSP.Value);
            }

            var ds = query.ToList();

            // Thêm cột Số Thứ Tự (STT) và định hình lại Grid
            var finalData = ds.Select((item, index) => new
            {
                STT = index + 1, // Đánh số thứ tự tự động
                item.ID,
                item.MaSanPham,
                item.TenSanPham,
                item.TonKho,
                item.ToiThieu,
                item.GiaNhap,
                item.TrangThai
            }).ToList();

            dgvTonKho.DataSource = null;
            dgvTonKho.DataSource = finalData;   

            // Ẩn các cột ID hệ thống cho đẹp giao diện
            if (dgvTonKho.Columns["ID"] != null) dgvTonKho.Columns["ID"].Visible = false;
            if (dgvTonKho.Columns["MaSanPham"] != null) dgvTonKho.Columns["MaSanPham"].Visible = false;
            // Cấu hình cột Giá nhập: Thêm dấu phẩy và căn lề phải
            if (dgvTonKho.Columns["GiaNhap"] != null)
            {
                // "N0" giúp hiển thị phân cách hàng nghìn và bỏ phần thập phân (vd: 150,000)
                dgvTonKho.Columns["GiaNhap"].DefaultCellStyle.Format = "N0";

                // Căn lề phải cho đẹp mắt
                dgvTonKho.Columns["GiaNhap"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        // =======
        // ========== CLICK GRID =================
        private void dgvTonKho_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || isEdit) return;

            var row = dgvTonKho.Rows[e.RowIndex];

            currentId = Convert.ToInt32(row.Cells["ID"].Value);
            int maSP = Convert.ToInt32(row.Cells["MaSanPham"].Value);

            isLoading = true;
            cboSanPham.SelectedValue = maSP;
            isLoading = false;
        }
        private void frmTonKho_Activated(object sender, EventArgs e)
        {
            // Bỏ qua nếu form đang trong quá trình Load lần đầu để tránh giật lag
            if (isLoading) return;

            // Tự động tải lại danh sách ComboBox (lỡ bạn vừa thêm sản phẩm mới)
            LoadSanPham();

            // Tự động tải lại lưới dữ liệu
            LoadDuLieuLenLuoi(null);
        }
        // ================= THÊM =================
        private void btnThem_Click(object sender, EventArgs e)
        {
            SetButtonState(true);
            cboSanPham.SelectedIndex = -1;
        }

        // ================= SỬA =================
        private void btnSua_Click(object sender, EventArgs e)
        {
            // Nếu currentId == -1 tức là SP này chưa có trong kho, phải dùng nút Thêm chứ không được Sửa
            if (currentId == -1)
            {
                MessageBox.Show("Sản phẩm này chưa có hồ sơ Tồn Kho. Vui lòng nhấn nút 'Thêm' để khởi tạo!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SetButtonState(true);
        }

        // ================= LƯU =================
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (cboSanPham.SelectedValue == null)
            {
                MessageBox.Show("Chọn sản phẩm!");
                return;
            }

            int maSP = Convert.ToInt32(cboSanPham.SelectedValue);

            try
            {
                if (isEdit && currentId == -1) // Đang ở trạng thái thêm mới vào Kho
                {
                    if (context.TonKho.Any(x => x.MaSanPham == maSP))
                    {
                        MessageBox.Show("Sản phẩm đã tồn tại trong kho!");
                        return;
                    }

                    context.TonKho.Add(new TonKho
                    {
                        MaSanPham = maSP,
                        SoLuongTon = 0,
                        SoLuongToiThieu = 5,
                        GiaNhapGanNhat = 0,
                        NgayCapNhat = DateTime.Now
                    });
                }
                else // Trạng thái cập nhật (Sửa)
                {
                    var tk = context.TonKho.Find(currentId);
                    if (tk != null)
                    {
                        tk.MaSanPham = maSP;
                        tk.NgayCapNhat = DateTime.Now;
                    }
                }

                context.SaveChanges();

                LoadDuLieuLenLuoi(null);
                SetButtonState(false);
                currentId = -1;

                MessageBox.Show("Lưu thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // ================= XÓA =================
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (currentId == -1)
            {
                MessageBox.Show("Sản phẩm này chưa có trong kho, không thể xóa!");
                return;
            }

            if (MessageBox.Show("Xóa hồ sơ tồn kho của sản phẩm này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var tk = context.TonKho.Find(currentId);
                if (tk != null)
                {
                    context.TonKho.Remove(tk);
                    context.SaveChanges();
                }

                LoadDuLieuLenLuoi(null);
                currentId = -1;
            }
        }

        // ================= TÌM KIẾM =================
        private void cboSanPham_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoading) return;
            if (cboSanPham.SelectedValue == null) return;

            btnTimKiem.PerformClick();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            int? maSP = null;

            if (cboSanPham.SelectedValue != null && int.TryParse(cboSanPham.SelectedValue.ToString(), out int temp))
            {
                maSP = temp;
            }

            LoadDuLieuLenLuoi(maSP);
        }

        // ================= HỦY BỎ & THOÁT =================
        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            cboSanPham.SelectedIndex = -1;
            SetButtonState(false);
            LoadDuLieuLenLuoi(null);
            currentId = -1;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ================= XUẤT EXCEL =================
        private void btnXuat_Click(object sender, EventArgs e)
        {
            SaveFileDialog save = new SaveFileDialog();
            save.Filter = "Excel|*.xlsx";

            if (save.ShowDialog() == DialogResult.OK)
            {
                // Dùng Left Join cho hàm Xuất Excel để đảm bảo đủ dữ liệu y như trên lưới
                var data = (from sp in context.SanPham.AsNoTracking()
                            join tk in context.TonKho.AsNoTracking() on sp.ID equals tk.MaSanPham into tkGroup
                            from tk in tkGroup.DefaultIfEmpty()
                            select new
                            {
                                MaSanPham = sp.ID,
                                TenSanPham = sp.TenSanPham,
                                TonKho = tk != null ? tk.SoLuongTon : 0,
                                ToiThieu = tk != null ? tk.SoLuongToiThieu : 5,
                                GiaNhap = tk != null ? tk.GiaNhapGanNhat : 0
                            }).ToList();

                using (XLWorkbook wb = new XLWorkbook())
                {
                    var ws = wb.Worksheets.Add("TonKho");
                    ws.Cell(1, 1).InsertTable(data);
                    wb.SaveAs(save.FileName);
                }

                MessageBox.Show("Xuất thành công!");
            }
        }
    }
}