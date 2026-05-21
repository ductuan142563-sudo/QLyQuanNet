using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QLyQuanNet
{
    public partial class Form3 : Form
    {
        // 1. Chuỗi kết nối SQL Server và đối tượng kết nối toàn cục
        string connStr = @"Data Source=.\SQLEXPRESS;Initial Catalog=QuanLyQuanNet;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";
        private SqlConnection conn;

        public Form3()
        {
            InitializeComponent();
            conn = new SqlConnection(connStr);

            // Đăng ký sự kiện hệ thống cho Form và Bảng
            this.Load += Form3_Load;
            dgvKH.CellClick += dgvKH_CellClick;

            // Đăng ký sự kiện cho các nút chức năng
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnNapTien.Click += btnNapTien_Click;

            // Tự động tìm nút Tìm kiếm trên giao diện để tránh lỗi cấu hình sai tên biến
            GắnSựKiệnNútTìmKiem();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            // Cấu hình giao diện DataGridView trực quan giống các form trước
            dgvKH.ColumnHeadersDefaultCellStyle.BackColor = Color.RoyalBlue;
            dgvKH.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvKH.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvKH.EnableHeadersVisualStyles = false;
            dgvKH.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKH.RowTemplate.Height = 30;

            LoadData(); // Nạp dữ liệu thực tế từ SQL Server
        }

        private void GắnSựKiệnNútTìmKiem()
        {
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Button && (ctrl.Name.Contains("Tim") || ctrl.Name.Contains("Search") || ctrl.Text.Contains("Tìm")))
                {
                    ctrl.Click += btnTim_Click;
                    break;
                }
            }
        }

        // ==========================================
        // TẢI DANH SÁCH KHÁCH HÀNG TỪ SQL SERVER
        // ==========================================
        private void LoadData()
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();

                // Đọc dữ liệu từ bảng KhachHang chuẩn hóa hiển thị tiếng Việt lên bảng
                string sql = "SELECT MaKhachHang AS [Mã KH], TenTaiKhoan AS [Tài khoản / Họ tên], SoDuTK AS [Số dư tài khoản], NgayTao AS [Ngày tạo TK] FROM KhachHang";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvKH.DataSource = dt;

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu khách hàng: " + ex.Message);
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        // ==========================================
        // CHỨC NĂNG THÊM KHÁCH HÀNG (HỘI VIÊN)
        // ==========================================
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtHoTen.Text) || string.IsNullOrEmpty(txtSoDu.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Họ tên và Số dư khởi tạo!");
                return;
            }

            try
            {
                decimal soDuKhoiTao = 0;
                if (!decimal.TryParse(txtSoDu.Text.Trim(), out soDuKhoiTao))
                {
                    MessageBox.Show("Số dư tài khoản phải là một số hợp lệ!");
                    return;
                }

                if (conn.State == ConnectionState.Closed) conn.Open();

                // Tạo câu lệnh chèn dữ liệu (Mật khẩu mặc định khởi tạo tài khoản là 123456)
                string sql = "INSERT INTO KhachHang (TenTaiKhoan, MatKhau, SoDuTK) VALUES (@tk, '123456', @sodu)";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    // Lấy giá trị Họ tên làm tên tài khoản đăng nhập máy trạm
                    cmd.Parameters.Add("@tk", SqlDbType.VarChar, 50).Value = txtHoTen.Text.Trim();

                    SqlParameter paramSodu = new SqlParameter("@sodu", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = soDuKhoiTao };
                    cmd.Parameters.Add(paramSodu);

                    cmd.ExecuteNonQuery();
                }

                conn.Close();
                MessageBox.Show("Thêm tài khoản khách hàng thành công!\nMật khẩu đăng nhập mặc định: 123456");
                LoadData();
                ResetInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm: " + ex.Message + "\n(Mẹo: Tên tài khoản không được trùng lặp)");
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        // ==========================================
        // CHỨC NĂNG XÓA TÀI KHOẢN KHÁCH HÀNG
        // ==========================================
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvKH.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một khách hàng từ danh sách để xóa!");
                return;
            }

            DialogResult rs = MessageBox.Show("Xóa khách hàng sẽ xóa toàn bộ lịch sử phiên chơi liên quan. Bạn có chắc chắn muốn xóa?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (rs == DialogResult.No) return;

            try
            {
                int maKH = Convert.ToInt32(dgvKH.CurrentRow.Cells["Mã KH"].Value);

                if (conn.State == ConnectionState.Closed) conn.Open();

                // Dọn dẹp dứt điểm các bảng phụ chứa khóa ngoại liên kết trước khi xóa bảng chính
                string sqlDelete = @"
                    DELETE FROM ChiTietDichVu WHERE MaHoaDon IN (SELECT MaHoaDon FROM HoaDon WHERE MaPhien IN (SELECT MaPhien FROM PhienDung WHERE MaKhachHang = @makh));
                    DELETE FROM HoaDon WHERE MaPhien IN (SELECT MaPhien FROM PhienDung WHERE MaKhachHang = @makh);
                    DELETE FROM PhienDung WHERE MaKhachHang = @makh;
                    DELETE FROM KhachHang WHERE MaKhachHang = @makh;";

                using (SqlCommand cmd = new SqlCommand(sqlDelete, conn))
                {
                    cmd.Parameters.AddWithValue("@makh", maKH);
                    cmd.ExecuteNonQuery();
                }

                conn.Close();
                MessageBox.Show("Xóa tài khoản khách hàng thành công!");
                LoadData();
                ResetInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa tài khoản: " + ex.Message);
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }
        // ==========================================
        // CHỨC NĂNG SỬA: ĐÃ SỬA LỖI ĐỂ CẬP NHẬT CẢ SỐ DƯ
        // ==========================================
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvKH.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng click chọn một khách hàng trên danh sách trước khi sửa!");
                return;
            }

            if (string.IsNullOrEmpty(txtHoTen.Text) || string.IsNullOrEmpty(txtSoDu.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Họ tên và Số dư để sửa!");
                return;
            }

            try
            {
                decimal soDuMoi = 0;
                if (!decimal.TryParse(txtSoDu.Text.Trim(), out soDuMoi))
                {
                    MessageBox.Show("Số dư tài khoản phải là một số hợp lệ!");
                    return;
                }

                int maKH = Convert.ToInt32(dgvKH.CurrentRow.Cells["Mã KH"].Value);

                if (conn.State == ConnectionState.Closed) conn.Open();

                // ĐÃ CẬP NHẬT: Sửa đồng thời cả tên tài khoản và số dư trong DB
                string sqlSua = "UPDATE KhachHang SET TenTaiKhoan = @tk, SoDuTK = @sodu WHERE MaKhachHang = @makh";
                using (SqlCommand cmd = new SqlCommand(sqlSua, conn))
                {
                    cmd.Parameters.Add("@makh", SqlDbType.Int).Value = maKH;
                    cmd.Parameters.Add("@tk", SqlDbType.VarChar, 50).Value = txtHoTen.Text.Trim();

                    SqlParameter paramSodu = new SqlParameter("@sodu", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = soDuMoi };
                    cmd.Parameters.Add(paramSodu);

                    cmd.ExecuteNonQuery();
                }

                conn.Close();
                MessageBox.Show("Cập nhật thông tin khách hàng và số dư thành công!");
                LoadData();
                ResetInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa thông tin: " + ex.Message);
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        // ==========================================
        // CHỨC NĂNG NẠP TIỀN ĐẶC THÙ PHÒNG NET (Cộng dồn số dư)
        // ==========================================
        private void btnNapTien_Click(object sender, EventArgs e)
        {
            if (dgvKH.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một tài khoản khách hàng trên danh sách để thực hiện nạp tiền!");
                return;
            }

            if (string.IsNullOrEmpty(txtSoDu.Text))
            {
                MessageBox.Show("Vui lòng nhập số tiền cần nạp thêm vào ô 'Số dư'!");
                return;
            }

            try
            {
                int maKH = Convert.ToInt32(dgvKH.CurrentRow.Cells["Mã KH"].Value);

                decimal tienNapThem = 0;
                if (!decimal.TryParse(txtSoDu.Text.Trim(), out tienNapThem) || tienNapThem <= 0)
                {
                    MessageBox.Show("Số tiền nạp thêm vào tài khoản phải là số dương hợp lệ!");
                    return;
                }

                if (conn.State == ConnectionState.Closed) conn.Open();

                // Lệnh SQL đặc thù: Lấy số dư hiện tại cộng dồn thêm lượng tiền nạp mới
                string sqlNap = "UPDATE KhachHang SET SoDuTK = SoDuTK + @tiennap WHERE MaKhachHang = @makh";
                using (SqlCommand cmd = new SqlCommand(sqlNap, conn))
                {
                    cmd.Parameters.Add("@makh", SqlDbType.Int).Value = maKH;

                    SqlParameter paramNap = new SqlParameter("@tiennap", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = tienNapThem };
                    cmd.Parameters.Add(paramNap);

                    cmd.ExecuteNonQuery();
                }

                conn.Close();
                MessageBox.Show("Nạp tiền vào tài khoản hội viên thành công!");
                LoadData();
                ResetInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp tiền: " + ex.Message);
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        // ==========================================
        // CHỨC NĂNG TÌM KIẾM KHÁCH HÀNG THEO TÊN TÀI KHOẢN
        // ==========================================
        private void btnTim_Click(object sender, EventArgs e)
        {
            // Thuật toán tự tìm ô TextBox tìm kiếm dựa vào vị trí thiết kế trên cùng
            string tuKhoa = "";
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is TextBox && ctrl.Name != "txtHoTen" && ctrl.Name != "txtSDT" && ctrl.Name != "txtSoDu")
                {
                    tuKhoa = ctrl.Text.Trim();
                    break;
                }
            }

            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();

                string sql = "SELECT MaKhachHang AS [Mã KH], TenTaiKhoan AS [Tài khoản / Họ tên], SoDuTK AS [Số dư tài khoản], NgayTao AS [Ngày tạo TK] FROM KhachHang WHERE TenTaiKhoan LIKE @keyword";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@keyword", "%" + tuKhoa + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvKH.DataSource = dt;

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm khách hàng: " + ex.Message);
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        // ==========================================
        // SỰ KIỆN CLICK DÒNG ĐỂ ĐỔ DỮ LIỆU LÊN TEXTBOX
        // ==========================================
        private void dgvKH_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvKH.Rows[e.RowIndex];

            txtHoTen.Text = row.Cells["Tài khoản / Họ tên"].Value?.ToString();
            txtSoDu.Text = row.Cells["Số dư tài khoản"].Value?.ToString();
            txtSDT.Text = ""; // Để trống SĐT do database chuẩn hóa dùng định danh tài khoản độc lập
        }

        // ==========================================
        // HÀM RESET CÁC Ô NHẬP LIỆU
        // ==========================================
        private void ResetInputs()
        {
            txtHoTen.Clear();
            txtSDT.Clear();
            txtSoDu.Clear();
            txtHoTen.Focus();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetInputs();
        }
    }
}
