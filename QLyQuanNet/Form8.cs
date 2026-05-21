using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace QLyQuanNet
{
    public partial class Form8 : Form
    {
        // ⚠️ Thay thế tên Server SQL của bạn vào đây
        string connStr = @"Data Source=.\SQLEXPRESS;
Initial Catalog=QuanLyQuanNet;
Integrated Security=True;
Encrypt=True;
TrustServerCertificate=True;";
        private SqlConnection conn = null;

        public Form8()
        {
            InitializeComponent();
        }

        private void Form8_Load(object sender, EventArgs e)
        {
            // Thiết lập giá trị Chức vụ đúng theo điều kiện CHECK trong SQL của bạn
            cboChucVu.Items.Clear();
            cboChucVu.Items.Add("Admin");
            cboChucVu.Items.Add("Nhân viên");

            txtMaNV.Enabled = false; // Mã tự tăng nên khóa lại không cho nhập

            LoadData();
        }

        // TẢI DỮ LIỆU TỪ SQL
        private void LoadData()
        {
            try
            {
                using (conn = new SqlConnection(connStr))
                {
                    string query = "SELECT MaNhanVien AS [Mã NV], TenNhanVien AS [Tên NV], TenDangNhap AS [Tên Đăng Nhập], MatKhau AS [Mật Khẩu], ChucVu AS [Chức Vụ], TrangThai AS [Trạng Thái] FROM NhanVien";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvNhanVien.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // CHỨC NĂNG THÊM (Không thêm MaNhanVien vì là cột IDENTITY)
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenNV.Text) || string.IsNullOrWhiteSpace(txtSDT.Text) || string.IsNullOrWhiteSpace(txtDiaChi.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ: Tên NV, Tên Đăng Nhập và Mật Khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    // txtSDT đóng vai trò là Tên đăng nhập, txtDiaChi là Mật khẩu theo thứ tự giao diện của bạn
                    string query = "INSERT INTO NhanVien (TenNhanVien, TenDangNhap, MatKhau, ChucVu) VALUES (@TenNV, @TenDN, @MatKhau, @ChucVu)";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@TenNV", txtTenNV.Text.Trim());
                    cmd.Parameters.AddWithValue("@TenDN", txtSDT.Text.Trim()); // Ô số 3 làm Tên Đăng Nhập
                    cmd.Parameters.AddWithValue("@MatKhau", txtDiaChi.Text.Trim()); // Ô số 4 làm Mật Khẩu
                    cmd.Parameters.AddWithValue("@ChucVu", string.IsNullOrEmpty(cboChucVu.Text) ? "Nhân viên" : cboChucVu.Text);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Thêm nhân viên thành công!", "Thông báo");

                    LoadData();
                    ClearData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm nhân viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // CLICK DÒNG HIỂN THỊ LÊN TEXTBOX
        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvNhanVien.Rows[e.RowIndex];

                txtMaNV.Text = row.Cells["Mã NV"].Value?.ToString() ?? "";
                txtTenNV.Text = row.Cells["Tên NV"].Value?.ToString() ?? "";
                txtSDT.Text = row.Cells["Tên Đăng Nhập"].Value?.ToString() ?? "";
                txtDiaChi.Text = row.Cells["Mật Khẩu"].Value?.ToString() ?? "";
                cboChucVu.Text = row.Cells["Chức Vụ"].Value?.ToString() ?? "";
            }
        }

        // CHỨC NĂNG SỬA
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaNV.Text))
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa từ bảng!", "Thông báo");
                return;
            }

            try
            {
                using (conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    string query = "UPDATE NhanVien SET TenNhanVien=@TenNV, TenDangNhap=@TenDN, MatKhau=@MatKhau, ChucVu=@ChucVu WHERE MaNhanVien=@MaNV";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@MaNV", Convert.ToInt32(txtMaNV.Text));
                    cmd.Parameters.AddWithValue("@TenNV", txtTenNV.Text.Trim());
                    cmd.Parameters.AddWithValue("@TenDN", txtSDT.Text.Trim());
                    cmd.Parameters.AddWithValue("@MatKhau", txtDiaChi.Text.Trim());
                    cmd.Parameters.AddWithValue("@ChucVu", cboChucVu.Text);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo");

                    LoadData();
                    ClearData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi chỉnh sửa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // CHỨC NĂNG XÓA
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaNV.Text))
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa!", "Thông báo");
                return;
            }

            DialogResult confirm = MessageBox.Show("Bạn có chắc chắn muốn xóa nhân viên này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.No) return;

            try
            {
                using (conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    string query = "DELETE FROM NhanVien WHERE MaNhanVien=@MaNV";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaNV", Convert.ToInt32(txtMaNV.Text));

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Xóa nhân viên thành công!", "Thông báo");

                    LoadData();
                    ClearData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ClearData();
        }

        private void ClearData()
        {
            txtMaNV.Clear();
            txtTenNV.Clear();
            txtSDT.Clear();   // Đóng vai trò ô Tên đăng nhập
            txtDiaChi.Clear(); // Đóng vai trò ô Mật khẩu
            cboChucVu.SelectedIndex = -1;

            txtTenNV.Focus(); // Con trỏ chuột nhảy vào ô tên NV để nhập tiếp
        }
    }
}
