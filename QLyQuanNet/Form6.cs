using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QLyQuanNet
{
    public partial class Form6 : Form
    {
        // 1. Chuỗi kết nối SQL chuẩn
        string connStr = @"Data Source=.\SQLEXPRESS;
Initial Catalog=QuanLyQuanNet;
Integrated Security=True;
Encrypt=True;
TrustServerCertificate=True;";

        // 2. Khai báo đối tượng kết nối toàn cục trong Form
        private SqlConnection conn;

        public Form6()
        {
            InitializeComponent();

            // Khởi tạo đối tượng conn
            conn = new SqlConnection(connStr);

            // Gán sự kiện cho các nút bấm và bảng
            this.Load += Form6_Load;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnReset.Click += btnReset_Click;
            dgvHoaDon.CellClick += dgvHoaDon_CellClick;
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            LoadKhachHang();
            LoadMay();
            LoadData();
        }

        // ==========================================
        // LOAD DỮ LIỆU HÓA ĐƠN (Hiển thị thông tin liên kết trực quan)
        // ==========================================
        void LoadData()
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();

                // Lấy thông tin hóa đơn kèm tên máy, tài khoản khách hàng thông qua bảng PhienDung
                string sql = @"
                    SELECT 
                        hd.MaHoaDon AS [Mã Hóa Đơn], 
                        COALESCE(kh.TenTaiKhoan, N'Khách vãng lai') AS [Tài Khoản], 
                        mt.TenMay AS [Máy], 
                        hd.TongTienThanhToan AS [Tổng Tiền Thanh Toán],
                        hd.NgayThanhToan AS [Ngày Thanh Toán],
                        hd.MaPhien AS [Mã Phiên],
                        hd.MaNhanVien AS [Mã NV]
                    FROM HoaDon hd
                    INNER JOIN PhienDung pd ON hd.MaPhien = pd.MaPhien
                    INNER JOIN MayTinh mt ON pd.MaMay = mt.MaMay
                    LEFT JOIN KhachHang kh ON pd.MaKhachHang = kh.MaKhachHang";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvHoaDon.DataSource = dt;

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load dữ liệu: " + ex.Message);
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        // ==========================================
        // LOAD COMBO KHÁCH HÀNG (Lấy TenTaiKhoan từ bảng KhachHang)
        // ==========================================
        void LoadKhachHang()
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                string sql = "SELECT TenTaiKhoan FROM KhachHang";
                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataReader dr = cmd.ExecuteReader();

                cboKhachHang.Items.Clear();
                cboKhachHang.Items.Add("Khách vãng lai"); // Thêm lựa chọn khách vãng lai

                while (dr.Read())
                {
                    cboKhachHang.Items.Add(dr["TenTaiKhoan"].ToString());
                }
                dr.Close();
                conn.Close();
            }
            catch
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        // ==========================================
        // LOAD COMBO MÁY (Lấy danh sách từ bảng MayTinh)
        // ==========================================
        void LoadMay()
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                string sql = "SELECT TenMay FROM MayTinh";
                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataReader dr = cmd.ExecuteReader();

                cboMay.Items.Clear();
                while (dr.Read())
                {
                    cboMay.Items.Add(dr["TenMay"].ToString());
                }
                dr.Close();
                conn.Close();
            }
            catch
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        // ==========================================
        // THÊM HÓA ĐƠN (Tự động sinh hoặc liên kết phiên)
        // ==========================================
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (cboMay.Text == "" || txtTongTien.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin Máy và Tổng Tiền!");
                return;
            }

            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();

                // 1. Tìm MaMay từ TenMay được chọn trong ComboBox
                string sqlGetMay = "SELECT MaMay FROM MayTinh WHERE TenMay = @tenmay";
                int maMay = 0;
                using (SqlCommand cmdMay = new SqlCommand(sqlGetMay, conn))
                {
                    cmdMay.Parameters.AddWithValue("@tenmay", cboMay.Text);
                    maMay = Convert.ToInt32(cmdMay.ExecuteScalar());
                }

                // 2. Tìm MaKhachHang từ TenTaiKhoan (nếu có)
                int? maKH = null;
                if (cboKhachHang.Text != "" && cboKhachHang.Text != "Khách vãng lai")
                {
                    string sqlKH = "SELECT MaKhachHang FROM KhachHang WHERE TenTaiKhoan = @tk";
                    using (SqlCommand cmdKH = new SqlCommand(sqlKH, conn))
                    {
                        cmdKH.Parameters.AddWithValue("@tk", cboKhachHang.Text);
                        maKH = Convert.ToInt32(cmdKH.ExecuteScalar());
                    }
                }

                // 3. Tạo một Phiên dùng kết thúc giả định để sinh ra mã liên kết khóa ngoại cho Hóa đơn
                string sqlPhien = "INSERT INTO PhienDung (MaMay, MaKhachHang, TrangThai, TongTienMay) OUTPUT INSERTED.MaPhien VALUES (@mamay, @makh, N'Đã kết thúc', @tien)";
                int maPhienMoi = 0;
                using (SqlCommand cmdPhien = new SqlCommand(sqlPhien, conn))
                {
                    cmdPhien.Parameters.AddWithValue("@mamay", maMay);
                    cmdPhien.Parameters.AddWithValue("@makh", (object)maKH ?? DBNull.Value);
                    cmdPhien.Parameters.AddWithValue("@tien", double.Parse(txtTongTien.Text));
                    maPhienMoi = (int)cmdPhien.ExecuteScalar();
                }

                // 4. Chèn dữ liệu vào bảng HoaDon (MaHoaDon tự tăng, sử dụng Nhân viên mặc định là mã 1)
                string sqlHoaDon = "INSERT INTO HoaDon (MaPhien, MaNhanVien, TongTienThanhToan) VALUES (@maphien, 1, @tongtien)";
                using (SqlCommand cmdHD = new SqlCommand(sqlHoaDon, conn))
                {
                    cmdHD.Parameters.AddWithValue("@maphien", maPhienMoi);
                    cmdHD.Parameters.AddWithValue("@tongtien", double.Parse(txtTongTien.Text));
                    cmdHD.ExecuteNonQuery();
                }

                conn.Close();
                MessageBox.Show("Thêm hóa đơn thành công!");
                LoadData();
                ResetData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm hóa đơn: " + ex.Message);
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        // ==========================================
        // SỬA HÓA ĐƠN
        // ==========================================
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaHoaDon.Text))
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần sửa từ bảng danh sách!");
                return;
            }

            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();

                // Cập nhật số tiền thanh toán của hóa đơn
                string sql = "UPDATE HoaDon SET TongTienThanhToan = @tongtien WHERE MaHoaDon = @mahd";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@mahd", int.Parse(txtMaHoaDon.Text));
                    cmd.Parameters.AddWithValue("@tongtien", double.Parse(txtTongTien.Text));
                    cmd.ExecuteNonQuery();
                }

                conn.Close();
                MessageBox.Show("Cập nhật thông tin hóa đơn thành công!");
                LoadData();
                ResetData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa hóa đơn: " + ex.Message);
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        // ==========================================
        // XÓA HÓA ĐƠN
        // ==========================================
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaHoaDon.Text))
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần xóa từ bảng danh sách!");
                return;
            }

            DialogResult rs = MessageBox.Show("Bạn có chắc chắn muốn xóa hóa đơn này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (rs == DialogResult.No) return;

            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();

                // 1. Lấy mã phiên liên kết để xóa dọn dẹp sạch sẽ cả 2 bảng tránh kẹt khóa ngoại
                string sqlGetPhien = "SELECT MaPhien FROM HoaDon WHERE MaHoaDon = @mahd";
                int maPhien = 0;
                using (SqlCommand cmdGet = new SqlCommand(sqlGetPhien, conn))
                {
                    cmdGet.Parameters.AddWithValue("@mahd", int.Parse(txtMaHoaDon.Text));
                    object res = cmdGet.ExecuteScalar();
                    if (res != null) maPhien = Convert.ToInt32(res);
                }

                // 2. Xóa chi tiết hóa đơn, hóa đơn chính và phiên sử dụng liên quan
                string sqlDelete = @"
                    DELETE FROM ChiTietDichVu WHERE MaHoaDon = @mahd;
                    DELETE FROM HoaDon WHERE MaHoaDon = @mahd;
                    DELETE FROM PhienDung WHERE MaPhien = @maphien;";

                using (SqlCommand cmdDel = new SqlCommand(sqlDelete, conn))
                {
                    cmdDel.Parameters.AddWithValue("@mahd", int.Parse(txtMaHoaDon.Text));
                    cmdDel.Parameters.AddWithValue("@maphien", maPhien);
                    cmdDel.ExecuteNonQuery();
                }

                conn.Close();
                MessageBox.Show("Xóa hóa đơn thành công!");
                LoadData();
                ResetData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa hóa đơn: " + ex.Message);
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        // ==========================================
        // CLICK DATAGRIDVIEW (Đọc dữ liệu theo tên cột tiếng Việt hiển thị)
        // ==========================================
        private void dgvHoaDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvHoaDon.Rows[e.RowIndex];

            txtMaHoaDon.Text = row.Cells["Mã Hóa Đơn"].Value?.ToString();
            cboKhachHang.Text = row.Cells["Tài Khoản"].Value?.ToString();
            cboMay.Text = row.Cells["Máy"].Value?.ToString();
            txtTongTien.Text = row.Cells["Tổng Tiền Thanh Toán"].Value?.ToString();
        }

        void ResetData()
        {
            txtMaHoaDon.Clear();
            cboKhachHang.SelectedIndex = -1;
            cboMay.SelectedIndex = -1;
            txtTongTien.Clear();
            txtTongTien.Focus();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetData();
        }
    }
}
