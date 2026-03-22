using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using QuanLyBanHang.Data;

namespace QuanLyBanHang.Forms
{
    public partial class frmCongNo : Form
    {
        QLBHDbContext context = new QLBHDbContext();
        bool xuLyThem = false;
        int id = 0;

        public class DoiTacView
        {
            public string HoVaTen { get; set; }
            public string Loai { get; set; }
        }

        public frmCongNo()
        {
            InitializeComponent();
        }

        private void frmCongNo_Load(object sender, EventArgs e)
        {
            cboLoaiNo.Items.Clear();
            cboLoaiNo.Items.AddRange(new string[] { "Tất cả", "KhachHang", "NCC" });
            cboLoaiNo.SelectedIndex = 0;

            LoadComboboxKhachHang();
            cboKhachHang.SelectedIndexChanged += CboKhachHang_SelectedIndexChanged;

            SetButtonState(false);
            LoadData();
        }

        private void LoadComboboxKhachHang()
        {
            context = new QLBHDbContext();
            var listKH = context.KhachHang.Select(k => new DoiTacView { HoVaTen = k.HoVaTen, Loai = "KhachHang" }).ToList();
            var listNCC = context.NhaCungCap.Select(n => new DoiTacView { HoVaTen = n.TenNCC, Loai = "NCC" }).ToList();

            var allDoiTac = listKH.Concat(listNCC).ToList();
            cboKhachHang.DataSource = allDoiTac;
            cboKhachHang.DisplayMember = "HoVaTen";
            cboKhachHang.ValueMember = "HoVaTen";
            cboKhachHang.SelectedIndex = -1;
        }

        private void CboKhachHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboKhachHang.SelectedItem is DoiTacView selected)
            {
                cboLoaiNo.Text = selected.Loai;
            }
        }

        void SetButtonState(bool editMode)
        {
            btnLuu.Enabled = editMode;
            btnHuyBo.Enabled = editMode;
            dtpNgayCapNhat.Enabled = editMode;
            cboKhachHang.Enabled = true;
            cboLoaiNo.Enabled = true;
            btnTimKiem.Enabled = true;
            btnThem.Enabled = !editMode;
            btnSua.Enabled = !editMode;
            btnXoa.Enabled = !editMode;
        }

        // ================= TRÁI TIM CỦA VIỆC ĐỒNG BỘ CÁC FORM =================
        // ================= TRÁI TIM CỦA VIỆC ĐỒNG BỘ CÁC FORM (ĐÃ SỬA CHUẨN XÁC) =================
        // ================= TRÁI TIM CỦA VIỆC ĐỒNG BỘ CÁC FORM (BẢN FIX LỖI 100%) =================
        private void LoadData(string tuKhoa = "", string loaiNo = "Tất cả")
        {
            context = new QLBHDbContext();

            // 1. TẢI TRƯỚC DỮ LIỆU LÊN RAM (Tránh lỗi SQL không hiểu Navigation Property)
            var allCongNo = context.CongNo.ToList();
            var allThuChi = context.PhieuThuChi.ToList();

            // Ghi chú: Nếu chữ "Include" bị gạch đỏ, bạn cứ xóa đoạn .Include("KhachHang") đi nhé.
            var allHoaDon = context.HoaDon.Include("KhachHang").ToList();

            foreach (var cn in allCongNo)
            {
                decimal tongNo = 0;
                decimal daThanhToan = 0;

                // BÍ QUYẾT Ở ĐÂY: Xóa khoảng trắng 2 đầu và đưa về chữ thường để so sánh không bao giờ trượt
                string tenDoiTac = cn.HoVaTen?.Trim().ToLower() ?? "";

                if (cn.LoaiNo == "KhachHang")
                {
                    // Lọc hóa đơn của khách hàng này (kiểm tra chặt chẽ)
                    var hoaDonCuaKhach = allHoaDon.Where(hd =>
                        hd.KhachHang != null &&
                        (hd.KhachHang.HoVaTen?.Trim().ToLower() == tenDoiTac)
                    ).ToList();

                    // TỔNG NỢ = Cộng các cột Thực Thu lại
                    tongNo = hoaDonCuaKhach.Sum(hd => (decimal?)hd.ThucThu) ?? 0;

                    // ĐÃ TRẢ 1: Tiền khách đưa ngay lúc lập hóa đơn (Tối đa bằng số tiền hóa đơn)
                    decimal tienTraTrucTiep = hoaDonCuaKhach.Sum(hd => {
                        decimal thucThu = (decimal?)hd.ThucThu ?? 0;
                        decimal khachTra = (decimal?)hd.TienKhachTra ?? 0;
                        return khachTra > thucThu ? thucThu : khachTra;
                    });

                    // ĐÃ TRẢ 2: Tiền khách mang tới trả nợ sau qua Phiếu Thu
                    decimal tienTraSau = allThuChi
                        .Where(tc => tc.LoaiPhieu == "Thu" && (tc.Ten?.Trim().ToLower() == tenDoiTac))
                        .Sum(tc => (decimal?)tc.SoTien) ?? 0;

                    daThanhToan = tienTraTrucTiep + tienTraSau;
                }
                else if (cn.LoaiNo == "NCC")
                {
                    // ĐÃ TRẢ: Tổng các phiếu Chi đưa cho Nhà cung cấp
                    daThanhToan = allThuChi
                        .Where(tc => tc.LoaiPhieu == "Chi" && (tc.Ten?.Trim().ToLower() == tenDoiTac))
                        .Sum(tc => (decimal?)tc.SoTien) ?? 0;
                }

                // Gán dữ liệu tính được vào bản ghi Công Nợ
                cn.TongNo = tongNo;
                cn.DaThanhToan = daThanhToan;
                cn.ConLai = tongNo - daThanhToan;
            }

            // Lệnh này bắt buộc phải chạy thành công thì CSDL mới được cập nhật số tiền
            context.SaveChanges();

            // 2. LẤY DỮ LIỆU RA LÊN GRIDVIEW
            var query = context.CongNo.AsQueryable();

            if (!string.IsNullOrEmpty(tuKhoa))
                query = query.Where(cn => cn.HoVaTen.ToLower().Contains(tuKhoa.ToLower()));
            if (loaiNo != "Tất cả")
                query = query.Where(cn => cn.LoaiNo == loaiNo);

            var dsHienThi = query.ToList().Select(cn => new
            {
                cn.ID,
                cn.LoaiNo,
                cn.HoVaTen,
                cn.DienThoai,
                TongNo = cn.TongNo,
                DaThanhToan = cn.DaThanhToan,
                ConLai = cn.ConLai,
                TrangThai = cn.ConLai > 0 ? "Còn nợ" : "Đã trả",
                cn.NgayCapNhat
            }).ToList();

            dgvCongNo.DataSource = dsHienThi;

            // Ẩn cột ID
            if (dgvCongNo.Columns["ID"] != null) dgvCongNo.Columns["ID"].Visible = false;

            // Format cột tiền tệ (VD: 10,000)
            string[] numberColumns = { "TongNo", "DaThanhToan", "ConLai" };
            foreach (var colName in numberColumns)
            {
                if (dgvCongNo.Columns[colName] != null)
                {
                    dgvCongNo.Columns[colName].DefaultCellStyle.Format = "N0";
                    dgvCongNo.Columns[colName].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }
        }

        private void frmCongNo_Activated(object sender, EventArgs e) => LoadData();

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            LoadData(cboKhachHang.Text, cboLoaiNo.Text);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            SetButtonState(true);
            cboKhachHang.Text = "";
            dtpNgayCapNhat.Value = DateTime.Now;
            cboKhachHang.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvCongNo.CurrentRow == null) { MessageBox.Show("Chọn dòng cần sửa!"); return; }
            xuLyThem = false;
            id = Convert.ToInt32(dgvCongNo.CurrentRow.Cells["ID"].Value);
            SetButtonState(true);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                string hoVaTen = cboKhachHang.Text.Trim();
                string loai = cboLoaiNo.Text;

                if (string.IsNullOrEmpty(hoVaTen)) { MessageBox.Show("Chưa chọn tên!"); return; }

                if (xuLyThem)
                {
                    // KIỂM TRA CHỐNG TRÙNG LẶP: Không cho thêm 1 khách 2 lần vào sổ nợ
                    if (context.CongNo.Any(x => x.HoVaTen.ToLower() == hoVaTen.ToLower()))
                    {
                        MessageBox.Show("Người này đã có trong sổ công nợ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string dienThoai = "";
                    if (loai == "KhachHang") dienThoai = context.KhachHang.FirstOrDefault(k => k.HoVaTen == hoVaTen)?.DienThoai ?? "";
                    else dienThoai = context.NhaCungCap.FirstOrDefault(n => n.TenNCC == hoVaTen)?.SoDienThoai ?? "";

                    CongNo cn = new CongNo
                    {
                        LoaiNo = loai,
                        HoVaTen = hoVaTen,
                        DienThoai = dienThoai,
                        NgayCapNhat = dtpNgayCapNhat.Value,
                        TongNo = 0,
                        DaThanhToan = 0,
                        ConLai = 0
                    };
                    context.CongNo.Add(cn);
                }
                else
                {
                    var cn = context.CongNo.Find(id);
                    if (cn != null)
                    {
                        cn.LoaiNo = loai;
                        cn.HoVaTen = hoVaTen;
                        cn.NgayCapNhat = dtpNgayCapNhat.Value;
                    }
                }

                context.SaveChanges();

                // LoadData sẽ tự động chạy lệnh đồng bộ và cập nhật lại luôn số tiền cho người vừa thêm
                LoadData();

                SetButtonState(false);
                MessageBox.Show("Cập nhật thành công!");
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvCongNo.CurrentRow == null) return;
            if (MessageBox.Show("Xóa mục này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dgvCongNo.CurrentRow.Cells["ID"].Value);
                var cn = context.CongNo.Find(id);
                if (cn != null) { context.CongNo.Remove(cn); context.SaveChanges(); }
                LoadData();
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e) { SetButtonState(false); LoadData(); }

        private void btnThoat_Click(object sender, EventArgs e) => this.Close();

        private void btnXuat_Click(object sender, EventArgs e)
        {
            SaveFileDialog save = new SaveFileDialog { Filter = "Excel|*.xlsx", FileName = "BaoCaoCongNo" };
            if (save.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();
                    table.Columns.Add("Loại"); table.Columns.Add("Họ Tên");
                    table.Columns.Add("Điện thoại"); table.Columns.Add("Tổng nợ");
                    table.Columns.Add("Đã trả"); table.Columns.Add("Còn lại");

                    foreach (DataGridViewRow row in dgvCongNo.Rows)
                    {
                        table.Rows.Add(row.Cells["LoaiNo"].Value, row.Cells["HoVaTen"].Value, row.Cells["DienThoai"].Value,
                                       row.Cells["TongNo"].Value, row.Cells["DaThanhToan"].Value, row.Cells["ConLai"].Value);
                    }
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        wb.Worksheets.Add(table, "CongNo");
                        wb.SaveAs(save.FileName);
                    }
                    MessageBox.Show("Xuất file thành công!");
                }
                catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
            }
        }

        private void dgvCongNo_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (e.RowIndex < 0 || dgvCongNo.Rows[e.RowIndex].Cells["ConLai"].Value == null) return;
            decimal conLai = Convert.ToDecimal(dgvCongNo.Rows[e.RowIndex].Cells["ConLai"].Value);

            dgvCongNo.Rows[e.RowIndex].DefaultCellStyle.BackColor = conLai > 0 ? System.Drawing.Color.LightPink : System.Drawing.Color.LightGreen;
        }
    }
}