using QuanLyBanHang.Data;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ClosedXML.Excel;
using System.IO;
using Microsoft.EntityFrameworkCore;

namespace QuanLyBanHang.Forms
{
    public partial class frmSanPham : Form
    {
        QLBHDbContext context = new QLBHDbContext();
        bool xuLyThem = false;
        int id = 0;
        string duongDanAnhGoc = "";

        public frmSanPham()
        {
            InitializeComponent();
        }

        // ================= BẬT/TẮT =================
        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;

            txtTenSanPham.Enabled = giaTri;
            // Nên khóa (ReadOnly) txtMaLoai và txtMaSanPham vì ID là tự tăng và Mã loại lấy từ ComboBox
            txtMaLoai.Enabled = false;

            cboPhanLoai.Enabled = giaTri;
            cboDonViTinh.Enabled = giaTri;

            numSoLuong.Enabled = giaTri;
            numGiaNhap.Enabled = giaTri;
            numDonGia.Enabled = giaTri;

            dtpHanSuDung.Enabled = giaTri;
            btnDoiAnh.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }

        // ================= LOAD COMBO =================
        private void LoadComboBox()
        {
            cboPhanLoai.DataSource = context.LoaiSanPham.ToList();
            cboPhanLoai.DisplayMember = "TenLoai";
            cboPhanLoai.ValueMember = "ID";

            if (cboDonViTinh.Items.Count == 0)
            {
                cboDonViTinh.Items.AddRange(new string[]
                {
                    "Cái","Hộp","Thùng","Lốc","Chai","Lon","Gói"
                });
            }
        }

        // ================= LOAD FORM =================
        private void frmSanPham_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            context = new QLBHDbContext();

            LoadComboBox();

            var ds = context.SanPham
                .Include(x => x.LoaiSanPham)
                .Select(sp => new
                {
                    sp.ID,
                    PhanLoai = sp.LoaiSanPham.TenLoai,
                    sp.MaLoai,
                    sp.TenSanPham,
                    sp.GiaNhap,
                    sp.SoLuong,
                    sp.DonGia,
                    sp.DonViTinh,
                    sp.HanSuDung,
                    sp.HinhAnh
                }).ToList();

            dataGridView.DataSource = ds;
        }

        // ================= CLICK GRID =================
        private void dataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView.CurrentRow == null) return;

            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value);

            var sp = context.SanPham.Find(id);
            if (sp == null) return;

            txtMaSanPham.Text = sp.ID.ToString();
            txtMaLoai.Text = sp.MaLoai.ToString();
            txtTenSanPham.Text = sp.TenSanPham;

            // Đồng bộ cboPhanLoai với MaLoai của sản phẩm
            cboPhanLoai.SelectedValue = sp.MaLoai;

            cboDonViTinh.Text = sp.DonViTinh;

            numSoLuong.Value = sp.SoLuong;
            numGiaNhap.Value = sp.GiaNhap;
            numDonGia.Value = sp.DonGia;

            if (sp.HanSuDung.HasValue)
                dtpHanSuDung.Value = sp.HanSuDung.Value;

            // Load ảnh
            if (!string.IsNullOrEmpty(sp.HinhAnh))
            {
                string path = Path.Combine(Application.StartupPath, "Images", sp.HinhAnh);
                if (File.Exists(path))
                {
                    using (FileStream fs = new FileStream(path, FileMode.Open))
                    {
                        picHinhAnh.Image = Image.FromStream(fs);
                    }
                }
            }
        }

        // ================= THÊM =================
        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);

            txtMaSanPham.Clear();
            txtMaLoai.Clear();
            txtTenSanPham.Clear();

            numSoLuong.Value = 0;
            numGiaNhap.Value = 0;
            numDonGia.Value = 0;

            picHinhAnh.Image = null;
            duongDanAnhGoc = "";

            dtpHanSuDung.Value = DateTime.Now;
        }

        // ================= SỬA =================
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null)
            {
                MessageBox.Show("Chọn sản phẩm!");
                return;
            }

            xuLyThem = false;
            BatTatChucNang(true);
        }

        // ================= ĐỔI ẢNH =================
        private void btnDoiAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Image|*.jpg;*.png;*.jpeg";

            if (open.ShowDialog() == DialogResult.OK)
            {
                duongDanAnhGoc = open.FileName;

                using (FileStream fs = new FileStream(open.FileName, FileMode.Open))
                {
                    picHinhAnh.Image = Image.FromStream(fs);
                }
            }
        }

        // ================= LƯU =================
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenSanPham.Text))
            {
                MessageBox.Show("Nhập tên sản phẩm!");
                return;
            }

            try
            {
                string tenAnh = "";

                if (!string.IsNullOrEmpty(duongDanAnhGoc))
                {
                    tenAnh = Path.GetFileName(duongDanAnhGoc);
                    string folder = Path.Combine(Application.StartupPath, "Images");

                    if (!Directory.Exists(folder))
                        Directory.CreateDirectory(folder);

                    string savePath = Path.Combine(folder, tenAnh);

                    if (!File.Exists(savePath))
                        File.Copy(duongDanAnhGoc, savePath);
                }

                if (xuLyThem)
                {
                    SanPham sp = new SanPham();
                    GanDuLieu(sp, tenAnh);
                    context.SanPham.Add(sp);
                }
                else
                {
                    SanPham sp = context.SanPham.Find(id);
                    if (sp != null)
                    {
                        GanDuLieu(sp, tenAnh);
                        context.SanPham.Update(sp);
                    }
                }

                context.SaveChanges();
                MessageBox.Show("Lưu thành công!");
                frmSanPham_Load(sender, e);
            }
            catch (Exception ex)
            {
                // Bắt lỗi chi tiết từ InnerException để dễ debug
                string errorMessage = "Lỗi khi lưu: " + ex.Message;
                if (ex.InnerException != null)
                {
                    errorMessage += "\n\nChi tiết: " + ex.InnerException.Message;
                }
                MessageBox.Show(errorMessage, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================= GÁN DỮ LIỆU =================
        private void GanDuLieu(SanPham sp, string tenAnh)
        {
            // Lấy MaLoai từ ComboBox an toàn nhất
            if (cboPhanLoai.SelectedValue != null)
            {
                sp.MaLoai = Convert.ToInt32(cboPhanLoai.SelectedValue);
            }
            else if (int.TryParse(txtMaLoai.Text, out int maLoai))
            {
                sp.MaLoai = maLoai;
            }

            sp.TenSanPham = txtTenSanPham.Text;

            sp.SoLuong = (int)numSoLuong.Value;
            sp.GiaNhap = numGiaNhap.Value;
            sp.DonGia = numDonGia.Value;

            // Đảm bảo đơn vị tính không rỗng
            sp.DonViTinh = string.IsNullOrWhiteSpace(cboDonViTinh.Text) ? "Cái" : cboDonViTinh.Text;
            sp.HanSuDung = dtpHanSuDung.Value;

            if (!string.IsNullOrEmpty(tenAnh))
                sp.HinhAnh = tenAnh;

            // FIX LỖI KHÓA NGOẠI: Gán cứng MaNCC = 1 (mã của Coca Cola)
            // Cần gán giá trị này vì database yêu cầu khóa ngoại tới bảng NhaCungCap
            sp.MaNCC = 1;
        }

        // ================= XÓA =================
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null) return;

            if (MessageBox.Show("Xóa sản phẩm?", "Xóa", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    var sp = context.SanPham.Find(id);
                    if (sp != null)
                    {
                        context.SanPham.Remove(sp);
                        context.SaveChanges();
                        frmSanPham_Load(sender, e);
                    }
                }
                catch (Exception ex)
                {
                    string errorMessage = "Không thể xóa!\n" + ex.Message;
                    if (ex.InnerException != null)
                        errorMessage += "\n" + ex.InnerException.Message;
                    MessageBox.Show(errorMessage, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ================= HỦY =================
        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmSanPham_Load(sender, e);
        }

        // ================= THOÁT =================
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
                DataTable table = new DataTable();

                table.Columns.Add("ID");
                table.Columns.Add("Tên");
                table.Columns.Add("Loại");
                table.Columns.Add("SL");
                table.Columns.Add("Giá nhập");
                table.Columns.Add("Giá bán");

                var data = context.SanPham.ToList();

                foreach (var p in data)
                {
                    table.Rows.Add(p.ID, p.TenSanPham, p.MaLoai, p.SoLuong, p.GiaNhap, p.DonGia); // Cập nhật xuất Excel cho đúng Data
                }

                using (XLWorkbook wb = new XLWorkbook())
                {
                    wb.Worksheets.Add(table, "SanPham");
                    wb.SaveAs(save.FileName);
                }

                MessageBox.Show("Xuất Excel thành công!");
            }
        }
    }
}