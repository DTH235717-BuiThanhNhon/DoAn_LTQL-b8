using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using QuanLyBanHang.Data;
using QuanLyBanHang.Reports;

namespace QuanLyBanHang.Forms
{
    public partial class frmHoaDon : Form
    {
        QLBHDbContext context = new QLBHDbContext();
        int selectedId = -1;

        // View Model để hiển thị lên lưới
        public class HoaDonVM
        {
            public int ID { get; set; }
            public DateTime NgayLap { get; set; }
            public string HoVaTenNhanVien { get; set; }
            public string HoVaTenKhachHang { get; set; }
            public string LoaiHoaDon { get; set; }
            public decimal TongTienHoaDon { get; set; }
            public decimal ChietKhau { get; set; }
            public decimal ThucThu { get; set; }
            public string GhiChu { get; set; }
            public string TinhTrang { get; set; } // Tính toán động, không cần cột trong DB
        }

        public frmHoaDon()
        {
            InitializeComponent();
            // Đăng ký sự kiện Click vào nội dung ô (nút Xem)
            this.dgvHoaDon.CellContentClick += dgvHoaDon_CellContentClick;
        }

        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            SetupDGV();
            LoadData();
        }

        private void SetupDGV()
        {
            dgvHoaDon.AutoGenerateColumns = false;
            // Đảm bảo các cột trong Designer có DataPropertyName khớp với các tên trong HoaDonVM
        }

        // Hàm dùng chung để lấy dữ liệu (Tránh lặp code)
        private List<HoaDonVM> GetHoaDonData(string tuKhoa = "")
        {
            using (var db = new QLBHDbContext())
            {
                var query = db.HoaDon
                    .Include(h => h.NhanVien)
                    .Include(h => h.KhachHang)
                    .AsNoTracking();

                if (!string.IsNullOrEmpty(tuKhoa))
                {
                    query = query.Where(h =>
                        (h.KhachHang != null && h.KhachHang.HoVaTen.Contains(tuKhoa)) ||
                        (h.NhanVien != null && h.NhanVien.HoVaTen.Contains(tuKhoa)) ||
                        (tuKhoa.ToLower() == "khách lẻ" && h.KhachHang == null)
                    );
                }

                return query.Select(h => new HoaDonVM
                {
                    ID = h.ID,
                    NgayLap = h.NgayLap ?? DateTime.Now,
                    HoVaTenNhanVien = h.NhanVien != null ? h.NhanVien.HoVaTen : "Admin",
                    HoVaTenKhachHang = h.KhachHang != null ? h.KhachHang.HoVaTen : "Khách lẻ",
                    LoaiHoaDon = h.LoaiHoaDon,
                    TongTienHoaDon = h.ThanhTien,
                    ChietKhau = h.ChietKhau,
                    ThucThu = h.ThucThu,
                    GhiChu = h.GhiChu,
                    // Logic tính tình trạng nợ dựa trên Thực thu và Tiền khách trả
                    TinhTrang = (h.TienKhachTra ?? 0) >= h.ThucThu ? "Đã trả đủ" : "Còn nợ"
                })
                .OrderByDescending(x => x.NgayLap)
                .ToList();
            }
        }

        private void LoadData()
        {
            try
            {
                var ds = GetHoaDonData();
                dgvHoaDon.DataSource = new BindingList<HoaDonVM>(ds);
                FormatGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi");
            }
        }

        private void FormatGrid()
        {
            // Định dạng tiền tệ cho các cột số
            string[] columnsToFormat = { "TongTienHoaDon", "ThucThu", "ChietKhau" };
            foreach (var colName in columnsToFormat)
            {
                if (dgvHoaDon.Columns[colName] != null)
                    dgvHoaDon.Columns[colName].DefaultCellStyle.Format = "N0";
            }

            if (dgvHoaDon.Columns["ID"] != null) dgvHoaDon.Columns["ID"].Visible = false;
        }

        private void dgvHoaDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var item = dgvHoaDon.Rows[e.RowIndex].DataBoundItem as HoaDonVM;
            if (item != null)
            {
                selectedId = item.ID;
                txtKhachHang.Text = item.HoVaTenKhachHang;
                dtpNgayLap.Value = item.NgayLap;
            }
        }

        private void dgvHoaDon_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // 1. Bỏ qua nếu click ra ngoài hoặc click vào tiêu đề cột
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            // 2. Lấy tên của cột mà bạn vừa click vào
            string tenCot = dgvHoaDon.Columns[e.ColumnIndex].Name;

            // MẸO TÌM LỖI: Bỏ dấu // ở dòng dưới đây để xem phần mềm báo tên cột là gì khi bạn click vào
            // MessageBox.Show("Tên cột bạn vừa bấm là: " + tenCot);

            // 3. THAY TÊN CỘT Ở ĐÂY: Thay chữ "XemChiTiet" bằng đúng tên cột (Name) ở Bước 1
            if (tenCot == "XemChiTiet")
            {
                try
                {
                    // 4. THAY TÊN CỘT ID Ở ĐÂY: Chữ "ID" phải đúng với tên cột chứa mã hóa đơn
                    int idHoaDon = Convert.ToInt32(dgvHoaDon.Rows[e.RowIndex].Cells["ID"].Value);

                    // Mở form chi tiết và truyền ID sang
                    using (frmHoaDon_ChiTiet frm = new frmHoaDon_ChiTiet(idHoaDon))
                    {
                        if (frm.ShowDialog() == DialogResult.OK)
                        {
                            LoadData(); // Load lại lưới bên ngoài nếu bên trong có sửa đổi
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi mở chi tiết: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLapHoaDon_Click(object sender, EventArgs e)
        {
            using (frmHoaDon_ChiTiet f = new frmHoaDon_ChiTiet())
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                }
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                string tuKhoa = txtKhachHang.Text.Trim();
                var ds = GetHoaDonData(tuKhoa);
                dgvHoaDon.DataSource = new BindingList<HoaDonVM>(ds);

                if (ds.Count == 0)
                    MessageBox.Show("Không tìm thấy hóa đơn nào!", "Thông báo");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message, "Lỗi");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần xóa!", "Thông báo");
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa hóa đơn này và toàn bộ chi tiết của nó?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (var db = new QLBHDbContext())
                    {
                        // Xóa chi tiết trước để tránh lỗi Foreign Key
                        var chiTiet = db.HoaDon_ChiTiet.Where(ct => ct.MaHoaDon == selectedId);
                        db.HoaDon_ChiTiet.RemoveRange(chiTiet);

                        var hd = db.HoaDon.Find(selectedId);
                        if (hd != null)
                        {
                            db.HoaDon.Remove(hd);
                            db.SaveChanges();
                            MessageBox.Show("Xóa thành công!", "Thông báo");
                            selectedId = -1;
                            LoadData();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message);
                }
            }
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            SaveFileDialog save = new SaveFileDialog
            {
                Filter = "Excel Workbook|*.xlsx",
                FileName = "DanhSachHoaDon_" + DateTime.Now.ToString("yyyyMMdd_HHmm")
            };

            if (save.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var data = GetHoaDonData(); // Lấy dữ liệu hiện tại
                    using (var wb = new XLWorkbook())
                    {
                        var ws = wb.Worksheets.Add("HoaDon");
                        ws.Cell(1, 1).InsertTable(data);
                        ws.Columns().AdjustToContents();
                        wb.SaveAs(save.FileName);
                    }
                    MessageBox.Show("Xuất Excel thành công!", "Thông báo");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xuất file: " + ex.Message);
                }
            }
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần in!", "Thông báo");
                return;
            }

            try
            {
                using (frmInHoaDon fIn = new frmInHoaDon(selectedId))
                {
                    fIn.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở form in hóa đơn: " + ex.Message);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e) => this.Close();

        private void btnSua_Click(object sender, EventArgs e)
        {
            
            // Kiểm tra xem người dùng đã bấm chọn dòng nào dưới DataGridView chưa
            if (selectedId == -1)
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn từ danh sách để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Mở form chi tiết và truyền ID hóa đơn vào
            using (frmHoaDon_ChiTiet fChiTiet = new frmHoaDon_ChiTiet(selectedId))
            {
                // Nếu bên form chi tiết bấm Lưu thành công thì load lại lưới ở form này
                if (fChiTiet.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                    selectedId = -1; // Reset lại ID sau khi sửa xong
                }
            }
        }
    }
}
