using BUS;
using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace GUI // Hoặc namespace Project của bạn
{
    public partial class Form1 : Form
    {
        // Biến cờ để kiểm tra sắp xếp tăng/giảm (Yêu cầu 5.1)
        private bool isAscending = true;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            FillTrangThaiCombobox();
            BindGrid(DiaPhuongService.gI.GetAll());
            ResetForm();
        }

        // Hàm đổ dữ liệu vào ComboBox
        private void FillTrangThaiCombobox()
        {
            var listTT = TrangThaiService.gI.GetAll();
            cmbTrangThai.DataSource = listTT;
            cmbTrangThai.DisplayMember = "TenTT";
            cmbTrangThai.ValueMember = "MaTT";
        }

        private void BindGrid(List<DiaPhuong> listDP)
        {
            dgvDiaPhuong.Rows.Clear();
            foreach (var item in listDP)
            {
                int index = dgvDiaPhuong.Rows.Add();
                dgvDiaPhuong.Rows[index].Cells[0].Value = item.MaDP; // Cột 0: Mã
                dgvDiaPhuong.Rows[index].Cells[1].Value = item.TenDP; // Cột 1: Tên
                dgvDiaPhuong.Rows[index].Cells[2].Value = item.SoCaNhiemMoi; // Cột 2: Số ca
                // Cột 3: Tên Trạng thái (Lấy từ navigation property hoặc query)
                dgvDiaPhuong.Rows[index].Cells[3].Value = item.TrangThai != null ? item.TrangThai.TenTT : "";
            }
        }

        private void dgvDiaPhuong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvDiaPhuong.Rows[e.RowIndex];
                txtMaDP.Text = row.Cells[0].Value.ToString();
                txtTenDP.Text = row.Cells[1].Value.ToString();
                txtSoCa.Text = row.Cells[2].Value.ToString();

                // Chọn lại Combobox dựa trên tên hiển thị trên Grid
                string tenTT = row.Cells[3].Value.ToString();
                cmbTrangThai.SelectedIndex = cmbTrangThai.FindStringExact(tenTT);

                // Khóa Mã ĐP khi sửa (tùy chọn, để tránh lỗi sửa khóa chính)
                txtMaDP.Enabled = false;
            }
        }

        // Hàm Reset form về mặc định
        private void ResetForm()
        {
            txtMaDP.Text = "";
            txtTenDP.Text = "";
            txtSoCa.Text = "";
            if (cmbTrangThai.Items.Count > 0) cmbTrangThai.SelectedIndex = 0;
            txtMaDP.Enabled = true;
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtMaDP.Text) || string.IsNullOrWhiteSpace(txtTenDP.Text) || string.IsNullOrWhiteSpace(txtSoCa.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (txtMaDP.Text.Length > 3) // Đề bài yêu cầu đúng 3 kí tự hoặc tối đa 3 kí tự (SQL nvarchar(3))
            {
                MessageBox.Show("Mã địa phương tối đa 3 kí tự!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (!int.TryParse(txtSoCa.Text, out int soCa) || soCa < 0)
            {
                MessageBox.Show("Số ca nhiễm phải là số và >= 0!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            // Kiểm tra trùng mã
            if (txtMaDP.Text.Length != 3)
            {
                MessageBox.Show("Mã địa phương phải là 3 kí tự!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (DiaPhuongService.gI.FindById(txtMaDP.Text) != null)
            {
                MessageBox.Show("Mã địa phương đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DiaPhuong dp = new DiaPhuong()
            {
                MaDP = txtMaDP.Text,
                TenDP = txtTenDP.Text,
                SoCaNhiemMoi = int.Parse(txtSoCa.Text),
                MaTT = (int)cmbTrangThai.SelectedValue
            };

            DiaPhuongService.gI.AddOrUpdate(dp);
            MessageBox.Show("Thêm mới thành công!", "Thông báo");
            BindGrid(DiaPhuongService.gI.GetAll());
            ResetForm();
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            var existingDP = DiaPhuongService.gI.FindById(txtMaDP.Text);
            if (existingDP == null)
            {
                MessageBox.Show("Không tìm thấy thông tin địa phương!", "Lỗi");
                return;
            }

            int newMaTT = (int)cmbTrangThai.SelectedValue;

            if (existingDP.MaTT != newMaTT)
            {
                // Lấy tên trạng thái cũ và mới để hiển thị thông báo
                string oldStatusName = existingDP.TrangThai.TenTT;
                string newStatusName = (cmbTrangThai.SelectedItem as TrangThai).TenTT;

                DialogResult result = MessageBox.Show(
                    $"Địa phương có sự thay đổi từ {oldStatusName} -> {newStatusName}?",
                    "Cảnh báo",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.No)
                {
                    return; // Nếu chọn No thì dừng, không cập nhật
                }
            }

            // Thực hiện cập nhật
            existingDP.TenDP = txtTenDP.Text;
            existingDP.SoCaNhiemMoi = int.Parse(txtSoCa.Text);
            existingDP.MaTT = newMaTT;

            DiaPhuongService.gI.AddOrUpdate(existingDP);
            MessageBox.Show("Cập nhật thành công!", "Thông báo");
            BindGrid(DiaPhuongService.gI.GetAll());
            ResetForm();
        }

        // Sự kiện Click cho menu item "Sắp xếp theo số ca nhiễm"
        private void menuSapXep_Click(object sender, EventArgs e)
        {
            var list = DiaPhuongService.gI.GetAll();

            if (isAscending)
            {
                list = list.OrderBy(x => x.SoCaNhiemMoi).ToList(); // Tăng dần
            }
            else
            {
                list = list.OrderByDescending(x => x.SoCaNhiemMoi).ToList(); // Giảm dần
            }

            BindGrid(list);
            isAscending = !isAscending; // Đảo cờ cho lần bấm tiếp theo
        }

        // "Các địa phương ở trạng thái không phải Bình thường"
        private void menuNhomNguyCo_Click(object sender, EventArgs e)
        {
            var list = DiaPhuongService.gI.GetAll();

            // Giả sử "Bình thường" có tên là "Bình thường" (hoặc ID = 1 tùy dữ liệu). 
            // Ở đây lọc theo tên như đề bài gợi ý
            var filteredList = list.Where(x => x.TrangThai.TenTT != "Bình thường").ToList();

            BindGrid(filteredList);
        }

        // 5.3 Xuất báo cáo (Ctrl+R)
        private void menuXuatBaoCao_Click(object sender, EventArgs e)
        {
        }

        // Bắt sự kiện phím tắt (nếu menu không tự bắt)
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F1)
            {
                menuSapXep_Click(null, null);
                return true;
            }
            if (keyData == Keys.F2)
            {
                menuNhomNguyCo_Click(null, null);
                return true;
            }
            if (keyData == (Keys.Control | Keys.R))
            {
                menuXuatBaoCao_Click(null, null);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}