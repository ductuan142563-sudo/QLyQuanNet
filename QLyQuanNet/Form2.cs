using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
namespace QLyQuanNet
{
    public partial class FormMayTinh : Form
    {
        string connStr = @"Data Source=.\SQLEXPRESS;Initial Catalog=TenDatabase;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";
        private SqlConnection conn;

        public FormMayTinh()
        {
            InitializeComponent();
            conn = new SqlConnection(connStr);
            this.Load += FormMayTinh_Load;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnReset.Click += btnReset_Click;
            btnTim.Click += btnTim_Click;
            button2.Click += btnRefresh_Click;
            dgvMay.CellClick += dgvMay_CellClick;
        }
        private void FormMayTinh_Load(object sender, EventArgs e)
        {
            cboTrangThai.Items.Clear();
            cboTrangThai.Items.Add("Trống");
            cboTrangThai.Items.Add("Đang dùng");
            cboTrangThai.Items.Add("Hỏng");
            LoadData();
        }
        private void LoadData()
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                string sql = "SELECT MaMay AS [Mã Máy], TenMay AS [Tên Máy], TrangThai AS [Trạng Thái], GiaTheoGio AS [Giá Giờ] FROM MayTinh";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvMay.DataSource = dt;
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTenMay.Text) || string.IsNullOrEmpty(cboTrangThai.Text) || string.IsNullOrEmpty(txtGia.Text))
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin máy tính!");
                return;
            }
            try
            {
                decimal giaGio = 0;
                if (!decimal.TryParse(txtGia.Text.Trim(), out giaGio))
                {
                    MessageBox.Show("Giá giờ phải là một số hợp lệ!");
                    return;
                }
                if (conn.State == ConnectionState.Closed) conn.Open();
                string sql = "INSERT INTO MayTinh (TenMay, TrangThai, GiaTheoGio) VALUES (@ten, @tt, @gia)";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@ten", SqlDbType.NVarChar, 50).Value = txtTenMay.Text.Trim();
                    cmd.Parameters.Add("@tt", SqlDbType.NVarChar, 50).Value = cboTrangThai.Text.Trim();
                    SqlParameter paramGia = new SqlParameter("@gia", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = giaGio };
                    cmd.Parameters.Add(paramGia);
                    cmd.ExecuteNonQuery();
                }
                conn.Close();
                MessageBox.Show("Thêm máy mới thành công!");
                LoadData();
                ResetInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm máy: " + ex.Message);
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvMay.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng click chọn một máy từ danh sách bên trên để sửa!");
                return;
            }
            try
            {
                int maMay = Convert.ToInt32(dgvMay.CurrentRow.Cells["Mã Máy"].Value);
                decimal giaGio = 0;
                if (!decimal.TryParse(txtGia.Text.Trim(), out giaGio))
                {
                    MessageBox.Show("Giá giờ phải là một số hợp lệ!");
                    return;
                }
                if (conn.State == ConnectionState.Closed) conn.Open();
                string sql = "UPDATE MayTinh SET TenMay = @ten, TrangThai = @tt, GiaTheoGio = @gia WHERE MaMay = @mamay";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@mamay", SqlDbType.Int).Value = maMay;
                    cmd.Parameters.Add("@ten", SqlDbType.NVarChar, 50).Value = txtTenMay.Text.Trim();
                    cmd.Parameters.Add("@tt", SqlDbType.NVarChar, 50).Value = cboTrangThai.Text.Trim();
                    SqlParameter paramGia = new SqlParameter("@gia", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = giaGio };
                    cmd.Parameters.Add(paramGia);
                    cmd.ExecuteNonQuery();
                }
                conn.Close();
                MessageBox.Show("Cập nhật thông tin máy thành công!");
                LoadData();
                ResetInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa thông tin: " + ex.Message);
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvMay.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một máy tính từ danh sách để xóa!");
                return;
            }
            DialogResult rs = MessageBox.Show("Xóa máy tính sẽ xóa lịch sử phiên chơi liên quan. Bạn chắc chắn muốn xóa?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (rs == DialogResult.No) return;
            try
            {
                int maMay = Convert.ToInt32(dgvMay.CurrentRow.Cells["Mã Máy"].Value);
                if (conn.State == ConnectionState.Closed) conn.Open();
                string sqlDelete = @"
                    DELETE FROM ChiTietDichVu WHERE MaHoaDon IN (SELECT MaHoaDon FROM HoaDon WHERE MaPhien IN (SELECT MaPhien FROM PhienDung WHERE MaMay = @mamay));
                    DELETE FROM HoaDon WHERE MaPhien IN (SELECT MaPhien FROM PhienDung WHERE MaMay = @mamay);
                    DELETE FROM PhienDung WHERE MaMay = @mamay;
                    DELETE FROM MayTinh WHERE MaMay = @mamay;";
                using (SqlCommand cmd = new SqlCommand(sqlDelete, conn))
                {
                    cmd.Parameters.AddWithValue("@mamay", maMay);
                    cmd.ExecuteNonQuery();
                }
                conn.Close();
                MessageBox.Show("Xóa máy tính thành công!");
                LoadData();
                ResetInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa máy: " + ex.Message);
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }
        private void btnTim_Click(object sender, EventArgs e)
        {
            string tuKhoa = "";
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is TextBox && ctrl.Name != "txtTenMay" && ctrl.Name != "txtGia")
                {
                    tuKhoa = ctrl.Text.Trim();
                    break;
                }
            }
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                string sql = "SELECT MaMay AS [Mã Máy], TenMay AS [Tên Máy], TrangThai AS [Trạng Thái], GiaTheoGio AS [Giá Giờ] FROM MayTinh WHERE TenMay LIKE @keyword";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@keyword", "%" + tuKhoa + "%");
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvMay.DataSource = dt;
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }
        private void dgvMay_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvMay.Rows[e.RowIndex];

            txtTenMay.Text = row.Cells["Tên Máy"].Value?.ToString();
            cboTrangThai.Text = row.Cells["Trạng Thái"].Value?.ToString();
            txtGia.Text = row.Cells["Giá Giờ"].Value?.ToString();
        }
        private void ResetInputs()
        {
            txtTenMay.Clear();
            txtGia.Clear();
            cboTrangThai.SelectedIndex = -1;
            txtTenMay.Focus();
        }
        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetInputs();
        }
    }
}
