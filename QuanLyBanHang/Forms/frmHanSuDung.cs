using ClosedXML.Excel;
using QuanLyBanHang.Data;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace QuanLyBanHang.Forms
{
    public partial class frmHanSuDung : Form
    {
        QLBHDbContext context;
        bool isInitializing = true;

        public frmHanSuDung()
        {
            InitializeComponent();
        }

        #region --- CLASS DTO ---
        public class HanSuDungDTO
        {
            public int ID { get; set; }
            public string? TenSanPham { get; set; }
            public int MaPhieu { get; set; }
            // Đã xóa NgaySanXuat ở đây
            public DateTime NgayHetHan { get; set; }
            public int SoLuongLo { get; set; }
            public string? TrangThai { get; set; }
        }
        #endregion

        #region --- LOGIC GIAO DIỆN & LOAD DỮ LIỆU ---

        private void SetViewOnlyState()
        {
            // Vô hiệu hóa các nút Thêm/Sửa/Xóa/Lưu/Hủy vì Form này chỉ để xem
            btnThem.Enabled = false;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnLuu.Enabled = false;
            btnHuyBo.Enabled = false;
            btnNhap.Enabled = false;

            // Bật chức năng Tìm kiếm và Xuất
            btnTimKiem.Enabled = true;
            btnXuat.Enabled = true;
            cboSanPham.Enabled = true;
            cboDanhMuc.Enabled = true;

            // Khóa lưới không cho chỉnh sửa
            dgvHanSuDung.ReadOnly = true;
            dgvHanSuDung.AllowUserToAddRows = false;
            dgvHanSuDung.AllowUserToDeleteRows = false;
            dgvHanSuDung.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void LoadDanhMuc()
        {
            try
            {
                context = new QLBHDbContext();
                var lstLoai = context.LoaiSanPham.ToList();
                lstLoai.Insert(0, new LoaiSanPham { ID = 0, TenLoai = "--- Tất cả danh mục ---" });

                cboDanhMuc.DataSource = lstLoai;
                cboDanhMuc.DisplayMember = "TenLoai";
                cboDanhMuc.ValueMember = "ID";
                cboDanhMuc.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh mục: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSanPham()
        {
            try
            {
                context = new QLBHDbContext();
                var lstSP = context.SanPham.ToList();
                lstSP.Insert(0, new SanPham { ID = 0, TenSanPham = "--- Tất cả sản phẩm ---" });

                cboSanPham.DataSource = lstSP;
                cboSanPham.DisplayMember = "TenSanPham";
                cboSanPham.ValueMember = "ID";
                cboSanPham.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadData()
        {
            if (isInitializing) return;

            try
            {
                context = new QLBHDbContext();

                // 1. Thay đổi lớn nhất: Lấy dữ liệu từ bảng SanPham thay vì HanSuDung
                var query = context.SanPham.AsQueryable();

                // 2. Sửa lại logic lọc danh mục
                if (cboDanhMuc.SelectedValue != null && int.TryParse(cboDanhMuc.SelectedValue.ToString(), out int maLoai) && maLoai > 0)
                {
                    query = query.Where(x => x.MaLoai == maLoai);
                }

                // 3. Sửa lại logic lọc sản phẩm
                if (cboSanPham.SelectedValue != null && int.TryParse(cboSanPham.SelectedValue.ToString(), out int maSP) && maSP > 0)
                {
                    query = query.Where(x => x.ID == maSP);
                }

                var dataTuDB = query.ToList();

                // 4. Map dữ liệu từ bảng SanPham sang HanSuDungDTO
                var ds = dataTuDB.Select(x => new HanSuDungDTO
                {
                    ID = x.ID,
                    TenSanPham = x.TenSanPham ?? "Không xác định",

                    // Do bảng Sản Phẩm không lưu Mã Phiếu Nhập, ta tạm gán bằng 0
                    MaPhieu = 0,

                    // Lấy Hạn sử dụng bên bảng Sản phẩm (nếu null thì tự lấy ngày hiện tại)
                    NgayHetHan = x.HanSuDung ?? DateTime.Now,

                    SoLuongLo = x.SoLuong,

                    // Xử lý Hạn sử dụng: Chỉ kiểm tra khi Sản phẩm có nhập ngày HSD
                    TrangThai = (x.HanSuDung.HasValue && x.HanSuDung.Value.Date < DateTime.Now.Date) ? "Hết hạn" : "Còn hạn"

                }).OrderBy(x => x.NgayHetHan).ToList();

                // Ép làm mới lưới
                dgvHanSuDung.DataSource = null;
                dgvHanSuDung.DataSource = ds;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatDGV()
        {
            dgvHanSuDung.Columns.Clear();
            dgvHanSuDung.AutoGenerateColumns = false;

            dgvHanSuDung.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ID", HeaderText = "Mã lô", Name = "ID", Width = 60 });
            dgvHanSuDung.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MaPhieu", HeaderText = "Phiếu nhập", Name = "MaPhieu", Width = 100 });
            dgvHanSuDung.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TenSanPham", HeaderText = "Tên sản phẩm", Name = "TenSanPham" });

            dgvHanSuDung.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "NgayHetHan", HeaderText = "Hạn sử dụng", Name = "NgayHetHan", DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" } });
            dgvHanSuDung.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SoLuongLo", HeaderText = "Số lượng", Name = "SoLuongLo" });
            dgvHanSuDung.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TrangThai", HeaderText = "Trạng thái", Name = "TrangThai", Width = 100 });

            dgvHanSuDung.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        #endregion

        #region --- SỰ KIỆN CHÍNH ---

        private void frmHanSuDung_Load(object sender, EventArgs e)
        {
            SetViewOnlyState();
            FormatDGV();

            LoadDanhMuc();
            LoadSanPham();

            btnTimKiem.Click -= btnTimKiem_Click;
            btnTimKiem.Click += btnTimKiem_Click;

            btnXuat.Click -= btnXuat_Click;
            btnXuat.Click += btnXuat_Click;

            btnThoat.Click -= btnThoat_Click;
            btnThoat.Click += btnThoat_Click;

            isInitializing = false;

            LoadData();

            dgvHanSuDung.CellFormatting += dgvHanSuDung_CellFormatting;
        }

        private void dgvHanSuDung_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvHanSuDung.Columns.Contains("TrangThai"))
            {
                string trangThai = dgvHanSuDung.Rows[e.RowIndex].Cells["TrangThai"].Value?.ToString();
                if (trangThai == "Hết hạn")
                {
                    dgvHanSuDung.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Red;
                    dgvHanSuDung.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.White;
                }
                else
                {
                    dgvHanSuDung.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.White;
                    dgvHanSuDung.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Black;
                }
            }
        }

        #endregion

        #region --- TÌM KIẾM & EXCEL ---

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            if (dgvHanSuDung.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog { Filter = "Excel|*.xlsx", FileName = "BaoCaoHanSuDung_" + DateTime.Now.ToString("dd_MM_yyyy") };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable dt = new DataTable();
                    dt.Columns.Add("Mã Lô");
                    dt.Columns.Add("Tên Sản Phẩm");
                    dt.Columns.Add("Mã Phiếu", typeof(int));
                    // Xóa cột Ngày Sản Xuất ở đây để Excel không bị lệch
                    dt.Columns.Add("Hạn Sử Dụng");
                    dt.Columns.Add("Số Lượng", typeof(int));
                    dt.Columns.Add("Trạng Thái");

                    foreach (DataGridViewRow row in dgvHanSuDung.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            dt.Rows.Add(
                                row.Cells["ID"].Value,
                                row.Cells["TenSanPham"].Value,
                                row.Cells["MaPhieu"].Value,
                                // Sửa lại logic nạp dòng bỏ đi NgaySanXuat
                                Convert.ToDateTime(row.Cells["NgayHetHan"].Value).ToString("dd/MM/yyyy"),
                                row.Cells["SoLuongLo"].Value,
                                row.Cells["TrangThai"].Value
                            );
                        }
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var ws = wb.Worksheets.Add(dt, "HanSuDung");
                        ws.Columns().AdjustToContents();
                        wb.SaveAs(sfd.FileName);
                    }
                    MessageBox.Show("Xuất Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xuất file: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnThoat_Click(object sender, EventArgs e) => this.Close();

        #endregion
    }
}