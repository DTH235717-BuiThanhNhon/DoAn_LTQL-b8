using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using QuanLyBanHang.Data;
using System;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using System.IO;

namespace QuanLyBanHang.Forms
{
    public partial class frmNhapHang : Form
    {
        QLBHDbContext context = new QLBHDbContext();
        bool xuLyThem = false;
        bool dangSua = false;
        int idDangSua = 0;
         // Lưu ID của PhieuNhap_ChiTiet đang được chọn
        int id = 0; // Dùng để lưu MaSanPham của dòng đang chọn trên Grid
        BindingList<ChiTietNhapVM> dsChiTiet = new BindingList<ChiTietNhapVM>();
        BindingList<ChiTietNhapVM> dsChiTietGoc = new BindingList<ChiTietNhapVM>();
        private class ChiTietNhapVM
        {
            public int ID { get; set; } // ID của chi tiết (không hiển thị trên Grid nhưng cần để thao tác sửa/xóa)
            public int MaSanPham { get; set; }
            public int MaPhieu { get; set; }
            public string TenSanPham { get; set; }
            public string TenNCC { get; set; }
            public DateTime NgayNhap { get; set; }
            public string DonViTinh { get; set; }
            public int SoLuong { get; set; }
            public decimal GiaNhap { get; set; }
            public decimal ThanhTien => GiaNhap * SoLuong; // Thuộc tính read-only tự động tính
        }

        public frmNhapHang()
        {
            InitializeComponent();
        }

        // ================= BẬT/TẮT CHỨC NĂNG =================
        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;

            // Vùng thông tin phiếu nhập
            cboNhaCungCap.Enabled = giaTri;
            dtpNgayNhap.Enabled = giaTri;

            // Vùng thông tin sản phẩm nhập (Đã sửa lại theo giao diện mới)
            cboSanPham.Enabled = giaTri;
            cboDonViTinh.Enabled = giaTri;
            nudSoLuong.Enabled = giaTri;
            nudGiaNhap.Enabled = giaTri;

            // Nút chức năng chính
            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = giaTri;

            btnTimKiem.Enabled = giaTri;
            btnNhap.Enabled = giaTri;
            btnXuat.Enabled = !giaTri;

            txtMaPhieu.Enabled = false;

            btnSua.Text = "Sửa";
            btnSua.BackColor = System.Drawing.SystemColors.Control;
        }

        // ================= ĐỔ DỮ LIỆU VÀO CÁC COMBOBOX =================
        private void LoadComboBox()
        {
            // 1. Load Nhà Cung Cấp
            var dsncc = context.NhaCungCap
                .AsNoTracking()
                .Where(n => n.TrangThai == "Đang hợp tác" || n.TrangThai == "Hoạt động")
                .ToList();

            cboNhaCungCap.DataSource = dsncc;
            cboNhaCungCap.DisplayMember = "TenNCC";
            cboNhaCungCap.ValueMember = "MaNCC";
            cboNhaCungCap.SelectedIndex = -1;

            // 2. Load Sản Phẩm vào cboSanPham (Rất quan trọng)
            var dssp = context.SanPham.AsNoTracking().ToList();
            cboSanPham.DataSource = dssp;
            cboSanPham.DisplayMember = "TenSanPham"; // Hiển thị tên
            cboSanPham.ValueMember = "ID";           // Ngầm lưu ID
            cboSanPham.SelectedIndex = -1;

            
        }

        // ================= LOAD FORM =================
        private void LoadDuLieuDaLuu()
        {
            using (var db = new QLBHDbContext())
            {
                // Lấy danh sách các chi tiết phiếu nhập (có thể lấy 100 dòng mới nhất)
                var lichSu = db.PhieuNhap_ChiTiet
                .OrderByDescending(x => x.ID)
                .Select(x => new ChiTietNhapVM
                {
                    ID = x.ID, // 🔥 QUAN TRỌNG
                    MaPhieu = x.MaPhieu,
                    TenNCC = x.PhieuNhap.NhaCungCap.TenNCC, // Hoặc Tên biến tương ứng trong Entity của bạn
                    NgayNhap = x.PhieuNhap.NgayNhap,
                    MaSanPham = x.MaSanPham,
                    TenSanPham = x.SanPham.TenSanPham,
                    DonViTinh = x.SanPham.DonViTinh,
                    SoLuong = x.SoLuong,
                    GiaNhap = x.GiaNhap
                }).ToList();

                // Đổ vào BindingList để hiển thị lên Grid
                dsChiTiet = new BindingList<ChiTietNhapVM>(lichSu);
                dsChiTietGoc = new BindingList<ChiTietNhapVM>(lichSu);

                dgvNhapHang.DataSource = dsChiTiet;
            }
        }
        private void frmNhapHang_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            context = new QLBHDbContext();

            LoadComboBox();
            SetupDGV();

            // BỔ SUNG DÒNG NÀY:
            LoadDuLieuDaLuu();

            cboSanPham.SelectedIndexChanged += cboSanPham_SelectedIndexChanged;
        }

        private void SetupDGV()
        {
            dgvNhapHang.AutoGenerateColumns = false;
            dgvNhapHang.DataSource = dsChiTiet;

            MaPhieu.DataPropertyName = "MaPhieu";
            TenNCC.DataPropertyName = "TenNCC";
            NgayNhap.DataPropertyName = "NgayNhap";
            MaSanPham.DataPropertyName = "MaSanPham";
            TenSanPham.DataPropertyName = "TenSanPham";
            DonViTinh.DataPropertyName = "DonViTinh";
            SoLuong.DataPropertyName = "SoLuong";
            GiaNhap.DataPropertyName = "GiaNhap";
            ThanhTien.DataPropertyName = "ThanhTien";

            GiaNhap.DefaultCellStyle.Format = "N0";
            ThanhTien.DefaultCellStyle.Format = "N0";
        }



        // ================= CLICK GRID =================
        private void dgvNhapHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Bỏ qua nếu click ra ngoài
            if (dgvNhapHang.CurrentRow == null || e.RowIndex < 0 || e.RowIndex >= dsChiTiet.Count) return;

            var ct = dsChiTiet[e.RowIndex];
            idDangSua = ct.ID; // Lưu ID dòng đang chọn

            // Gán trực tiếp dữ liệu từ lưới lên các ô nhập liệu (KHÔNG DÙNG hàm DieuDuLieuLenForm nữa)
            // Tên biến cbo/nud dưới đây bạn tự đổi lại cho đúng với tên trên Form của bạn nhé
            cboSanPham.SelectedValue = ct.MaSanPham;
            nudSoLuong.Value = ct.SoLuong;
            nudGiaNhap.Value = ct.GiaNhap;

            // Đảm bảo nút Sửa sáng lên khi click vào lưới
            btnSua.Enabled = true;
        }

        // ================= THÊM PHIẾU MỚI =================
        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);

            txtMaPhieu.Text = "(Tự động)";
            cboNhaCungCap.SelectedIndex = -1;
            dtpNgayNhap.Value = DateTime.Now;
            cboDonViTinh.SelectedIndex = -1; // Hoặc cboDonViTinh.Text = "";
            // Xóa rỗng các ô nhập
            cboSanPham.SelectedIndex = -1;
            cboDonViTinh.SelectedIndex = -1;
            nudSoLuong.Value = 1;
            nudGiaNhap.Value = 0;

            id = 0;


            cboNhaCungCap.Focus();
        }

        // ================= SỬA =================
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (idDangSua == 0)
            {
                MessageBox.Show("Vui lòng click chọn một sản phẩm dưới danh sách trước khi sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            xuLyThem = false;
            BatTatChucNang(true);
            MessageBox.Show("Chế độ sửa phiếu. Vui lòng thêm/xóa/sửa sản phẩm và bấm Lưu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void GanDuLieu(PhieuNhap phieu)
        {
            if (cboNhaCungCap.SelectedValue != null)
                phieu.MaNCC = Convert.ToInt32(cboNhaCungCap.SelectedValue);

            phieu.NgayNhap = dtpNgayNhap.Value;
            phieu.TongTien = dsChiTiet.Sum(x => x.ThanhTien);
        }
        private void cboSanPham_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboSanPham.SelectedValue == null) return;

            // tránh lỗi khi đang binding
            if (!(cboSanPham.SelectedValue is int)) return;

            int maSP = (int)cboSanPham.SelectedValue;

            var sp = context.SanPham
                .AsNoTracking()
                .FirstOrDefault(s => s.ID == maSP);

            if (sp != null)
            {
                // auto fill đơn vị tính
                cboDonViTinh.Text = sp.DonViTinh ?? "Cái";

                // auto fill giá nhập
                nudGiaNhap.Value = sp.GiaNhap;

                nudSoLuong.Value = sp.SoLuong;

                // focus nhanh để nhập số lượng
                nudSoLuong.Focus();
            }
        }
        // ================= THÊM SẢN PHẨM VÀO LƯỚI (Nút Lưu) =================
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (cboSanPham.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn Sản phẩm trước khi lưu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Lệnh return giúp thoát hàm ngay, không chạy phần code lỗi bên dưới nữa
            }

            if (cboNhaCungCap.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn Nhà cung cấp trước khi lưu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                // 1. Lấy dữ liệu từ form
                int maSP = (int)cboSanPham.SelectedValue;
                int maNCC = (int)cboNhaCungCap.SelectedValue;
                int soLuong = (int)nudSoLuong.Value;
                decimal giaNhap = nudGiaNhap.Value;

                using (var db = new QLBHDbContext())
                {
                    if (idDangSua == 0)
                    {
                        // ================= TRƯỜNG HỢP THÊM MỚI =================
                        // Bước A: Lưu Phiếu Nhập trước để lấy ID
                        PhieuNhap phieu = new PhieuNhap
                        {
                            MaNCC = maNCC,
                            NgayNhap = dtpNgayNhap.Value,
                            TongTien = giaNhap * soLuong
                        };
                        db.PhieuNhap.Add(phieu);
                        db.SaveChanges(); // Lưu lần 1: Để lấy phieu.MaPhieu

                        // Bước B: Lưu Chi Tiết Phiếu
                        PhieuNhap_ChiTiet ct = new PhieuNhap_ChiTiet
                        {
                            MaPhieu = phieu.MaPhieu,
                            MaSanPham = maSP,
                            SoLuong = soLuong,
                            GiaNhap = giaNhap,
                            ThanhTien = giaNhap * soLuong
                        };
                        db.PhieuNhap_ChiTiet.Add(ct);

                        // Bước C: Cập nhật tồn kho (Chỉ cộng thêm)
                        var sp = db.SanPham.Find(maSP);
                        if (sp != null)
                        {
                            sp.DonViTinh = cboDonViTinh.Text;
                            sp.SoLuong += soLuong;
                            sp.GiaNhap = giaNhap;
                        }

                        db.SaveChanges(); // LƯU LẦN 2: Hoàn tất lưu Chi Tiết và Tồn Kho
                    }
                    else
                    {
                        // ================= TRƯỜNG HỢP SỬA =================
                        var ctSua = db.PhieuNhap_ChiTiet.Find(idDangSua);
                        if (ctSua != null)
                        {
                            // Cập nhật tồn kho
                            var sp = db.SanPham.Find(maSP);
                            if (sp != null)
                            {
                                sp.DonViTinh = cboDonViTinh.Text;
                                sp.SoLuong -= ctSua.SoLuong; // Trừ đi số lượng cũ đã nhập sai
                                sp.SoLuong += soLuong;       // Cộng lại số lượng mới
                                sp.GiaNhap = giaNhap;
                            }

                            // Cập nhật lại thông tin chi tiết phiếu
                            ctSua.MaSanPham = maSP;
                            ctSua.SoLuong = soLuong;
                            ctSua.GiaNhap = giaNhap;
                            ctSua.ThanhTien = giaNhap * soLuong;

                            db.SaveChanges(); // LƯU CẬP NHẬT
                        }
                    }
                }

                // 2. Thông báo và làm mới giao diện
                MessageBox.Show("Lưu thành công!");

                // (Mình bỏ dòng dsChiTiet.Add ở đây đi vì LoadDuLieuDaLuu đã tự làm mới toàn bộ danh sách từ DB rồi, viết cả 2 dễ bị lỗi trùng lặp dữ liệu ảo)

                BatTatChucNang(false);
                idDangSua = 0;
                LoadDuLieuDaLuu();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + (ex.InnerException?.Message ?? ex.Message));
            }// Hàm của bạn: Tải lại toàn bộ lưới cho đồng bộ với DB
        }

        // Bấm Enter ở ô Giá nhập để đẩy nhanh sản phẩm xuống lưới
        private void nudGiaNhap_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && btnLuu.Enabled)
            {
                e.SuppressKeyPress = true;
                btnLuu_Click(null, null); // Gọi chung hàm xử lý của nút Lưu
            }
        }

        // ================= TÌM KIẾM =================
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string kw = cboSanPham.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(kw))
            {
                // nếu không nhập gì → load lại full
                dgvNhapHang.DataSource = dsChiTietGoc;
                return;
            }

            var ketQua = dsChiTietGoc
                .Where(x => x.TenSanPham.ToLower().Contains(kw))
                .ToList();

            if (ketQua.Count == 0)
            {
                MessageBox.Show("Không tìm thấy!");
                return;
            }

            dgvNhapHang.DataSource = new BindingList<ChiTietNhapVM>(ketQua);
        }

        // ================= XÓA DÒNG =================
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvNhapHang.CurrentRow == null) return;

            var item = (ChiTietNhapVM)dgvNhapHang.CurrentRow.DataBoundItem;

            var dr = MessageBox.Show($"Xóa sản phẩm {item.TenSanPham}?",
                "Xác nhận", MessageBoxButtons.YesNo);

            if (dr == DialogResult.Yes)
            {
                using (var db = new QLBHDbContext())
                {
                    var ct = db.PhieuNhap_ChiTiet.Find(item.ID);

                    if (ct != null)
                    {
                        db.PhieuNhap_ChiTiet.Remove(ct);
                        db.SaveChanges();
                    }
                }

                dsChiTiet.Remove(item); // xóa trên giao diện
                dsChiTietGoc.Remove(item);
            }
        }

        // ================= HỦY BỎ =================
        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            if (dsChiTiet.Count > 0 && MessageBox.Show("Hủy phiếu nhập đang soạn? Dữ liệu chưa lưu sẽ mất.", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            frmNhapHang_Load(sender, e);
        }

        // ================= IMPORT / EXPORT EXCEL =================
        private void btnNhap_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog { Filter = "Excel|*.xlsx;*.xls", Title = "Chọn file Excel nhập hàng" };
            if (ofd.ShowDialog() != DialogResult.OK) return;
            try
            {
                using (var wb = new XLWorkbook(ofd.FileName))
                {
                    var ws = wb.Worksheet(1);
                    int count = 0;
                    using (var db = new QLBHDbContext())
                    {
                        foreach (var row in ws.RowsUsed().Skip(1))
                        {
                            int maSP = row.Cell(1).GetValue<int>();
                            int soLuong = row.Cell(2).GetValue<int>();
                            decimal giaNhap = row.Cell(3).GetValue<decimal>();

                            var sp = db.SanPham.AsNoTracking().FirstOrDefault(s => s.ID == maSP);
                            if (sp == null) continue;

                            dsChiTiet.Add(new ChiTietNhapVM
                            {
                                MaSanPham = maSP,
                                TenSanPham = sp.TenSanPham,
                                DonViTinh = sp.DonViTinh ?? "Cái",
                                SoLuong = soLuong,
                                GiaNhap = giaNhap
                            });
                            count++;
                        }
                    }

                    MessageBox.Show($"Đã nhập {count} dòng từ Excel!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đọc Excel: " + ex.Message);
            }
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            if (dsChiTiet.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu trong danh sách để xuất!", "Thông báo");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "Excel Workbook|*.xlsx",
                FileName = "BaoCaoNhapHang_" + DateTime.Now.ToString("yyyyMMdd_HHmm")
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (var wb = new XLWorkbook())
                    {
                        var ws = wb.Worksheets.Add("Danh Sách Nhập Hàng");

                        // 1. Tạo tiêu đề cột
                        ws.Cell(1, 1).Value = "STT";
                        ws.Cell(1, 2).Value = "Mã SP";
                        ws.Cell(1, 3).Value = "Tên Sản Phẩm";
                        ws.Cell(1, 4).Value = "ĐVT";
                        ws.Cell(1, 5).Value = "Số Lượng";
                        ws.Cell(1, 6).Value = "Giá Nhập";
                        ws.Cell(1, 7).Value = "Thành Tiền";

                        // Định dạng tiêu đề cho đẹp
                        var headerRange = ws.Range(1, 1, 1, 7);
                        headerRange.Style.Font.Bold = true;
                        headerRange.Style.Fill.BackgroundColor = XLColor.LightBlue;
                        headerRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                        // 2. Đổ dữ liệu từ danh sách vào Excel
                        int row = 2;
                        for (int i = 0; i < dsChiTiet.Count; i++)
                        {
                            ws.Cell(row, 1).Value = i + 1;
                            ws.Cell(row, 2).Value = dsChiTiet[i].MaSanPham;
                            ws.Cell(row, 3).Value = dsChiTiet[i].TenSanPham;
                            ws.Cell(row, 4).Value = dsChiTiet[i].DonViTinh;
                            ws.Cell(row, 5).Value = dsChiTiet[i].SoLuong;
                            ws.Cell(row, 6).Value = (double)dsChiTiet[i].GiaNhap;
                            ws.Cell(row, 7).Value = (double)dsChiTiet[i].ThanhTien;
                            row++;
                        }

                        // Tự động căn chỉnh độ rộng cột
                        ws.Columns().AdjustToContents();

                        wb.SaveAs(sfd.FileName);
                        MessageBox.Show("Xuất file Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xuất Excel: " + ex.Message);
                }
            }
        }

        private void btnThoat_Click(object sender, EventArgs e) => this.Close();
    }
}
