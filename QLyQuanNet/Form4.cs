using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QLyQuanNet
{
    public partial class Form4 : Form
    {
        // ==========================================
        // CHUỖI KẾT NỐI DATABASE
        // ==========================================
        string connStr = @"Data Source=.\SQLEXPRESS;Initial Catalog=QuanLyQuanNet;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";

        // Các biến toàn cục lưu trữ ID đối tượng tạm thời
        int maMay = 0;
        int maKhach = 0;
        int maPhien = 0;
        decimal giaTheoGio = 0;
        DateTime gioBatDau;

        // ==========================================
        // CONSTRUCTOR
        // ==========================================
        public Form4()
        {
            InitializeComponent();
        }

        // ==========================================
        // SỰ KIỆN LOAD FORM
        // ==========================================
        private void Form4_Load(object sender, EventArgs e)
        {
            LoadMay();
            LoadKhach();
            LoadHoaDon();

            // Mặc định cho phép nhập liệu vào ô số giờ
            txtSoGio.ReadOnly = false;

            cboMay.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhach.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        // ==========================================
        // HÀM TẢI DANH SÁCH MÁY TRỐNG LÊN COMBOBOX
        // ==========================================
        private void LoadMay()
        {
            try
            {
                cboMay.Items.Clear();
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    string sql = @"SELECT TenMay FROM MayTinh WHERE TrangThai = N'Trống'";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        cboMay.Items.Add(dr["TenMay"].ToString());
                    }
                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách máy: " + ex.Message);
            }
        }

        // ==========================================
        // HÀM TẢI DANH SÁCH TÀI KHOẢN KHÁCH HÀNG
        // ==========================================
        private void LoadKhach()
        {
            try
            {
                cboKhach.Items.Clear();
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    string sql = @"SELECT TenTaiKhoan FROM KhachHang";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        cboKhach.Items.Add(dr["TenTaiKhoan"].ToString());
                    }
                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách khách: " + ex.Message);
            }
        }

        // ==========================================
        // HÀM HIỂN THỊ DANH SÁCH HÓA ĐƠN / PHIÊN LÊN GRIDVIEW
        // ==========================================
        private void LoadHoaDon()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    string sql = @"
                    SELECT
                        hd.MaHoaDon,
                        mt.TenMay,
                        kh.TenTaiKhoan,
                        pd.ThoiGianBatDau,
                        pd.ThoiGianKetThuc,
                        pd.TongTienMay,
                        hd.NgayThanhToan
                    FROM HoaDon hd
                    INNER JOIN PhienDung pd ON hd.MaPhien = pd.MaPhien
                    INNER JOIN MayTinh mt ON pd.MaMay = mt.MaMay
                    LEFT JOIN KhachHang kh ON pd.MaKhachHang = kh.MaKhachHang";

                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvSD.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách sử dụng: " + ex.Message);
            }
        }

        // ==========================================
        // SỰ KIỆN ĐỔI CHỌN MÁY TÍNH
        // ==========================================
        private void cboMay_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cboMay.SelectedIndex < 0) return;

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    string sql = @"SELECT MaMay, GiaTheoGio FROM MayTinh WHERE TenMay = @tenmay";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@tenmay", cboMay.Text);
                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        maMay = Convert.ToInt32(dr["MaMay"]);
                        giaTheoGio = Convert.ToDecimal(dr["GiaTheoGio"]);
                    }
                    dr.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // ==========================================
        // SỰ KIỆN ĐỔI CHỌN KHÁCH HÀNG
        // ==========================================
        private void cboKhach_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cboKhach.SelectedIndex < 0) return;

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    string sql = @"SELECT MaKhachHang FROM KhachHang WHERE TenTaiKhoan = @tk";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@tk", cboKhach.Text);

                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        maKhach = Convert.ToInt32(result);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // ==========================================
        // CLICK CHỌN DÒNG TRÊN DATAGRIDVIEW
        // ==========================================
        private void dgvSD_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvSD.Rows[e.RowIndex];
                if (row.Cells["MaHoaDon"].Value != DBNull.Value && row.Cells["MaHoaDon"].Value != null)
                {
                    maPhien = Convert.ToInt32(row.Cells["MaHoaDon"].Value);
                }
            }
        }

        // ==========================================
        // CHỨC NĂNG: BẮT ĐẦU MỞ MÁY
        // ==========================================
        private void btnBatDau_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(cboMay.Text))
                {
                    MessageBox.Show("Chọn máy");
                    return;
                }
                if (string.IsNullOrEmpty(cboKhach.Text))
                {
                    MessageBox.Show("Chọn khách");
                    return;
                }

                gioBatDau = DateTime.Now;
                dtpBatDau.Value = gioBatDau;

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    // 1. Lưu phiên hoạt động mới vào SQL
                    string sql = @"
                    INSERT INTO PhienDung (MaMay, MaKhachHang, ThoiGianBatDau, TongTienMay, TrangThai)
                    VALUES (@mamay, @makh, @batdau, 0, N'Đang hoạt động');
                    SELECT SCOPE_IDENTITY();";

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@mamay", maMay);
                    cmd.Parameters.AddWithValue("@makh", maKhach);
                    cmd.Parameters.AddWithValue("@batdau", gioBatDau);

                    int insertPhienId = Convert.ToInt32(cmd.ExecuteScalar());

                    // 2. ĐÃ SỬA LỖI: Điền GETDATE() thay vì NULL để không bị lỗi NOT NULL của database
                    string sqlHD = @"INSERT INTO HoaDon (MaPhien, MaNhanVien, TongTienDichVu, TongTienThanhToan, NgayThanhToan)
                                     VALUES (@maphien, 1, 0, 0, GETDATE())";
                    SqlCommand cmdHD = new SqlCommand(sqlHD, conn);
                    cmdHD.Parameters.AddWithValue("@maphien", insertPhienId);
                    cmdHD.ExecuteNonQuery();

                    // 3. Cập nhật trạng thái máy sang Đang dùng
                    string sqlUpdate = @"UPDATE MayTinh SET TrangThai = N'Đang dùng' WHERE MaMay = @mamay";
                    SqlCommand cmdUpdate = new SqlCommand(sqlUpdate, conn);
                    cmdUpdate.Parameters.AddWithValue("@mamay", maMay);
                    cmdUpdate.ExecuteNonQuery();
                }

                MessageBox.Show("Mở máy thành công");
                LoadMay();
                LoadHoaDon();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi mở máy: " + ex.Message);
            }
        }

        // ==========================================
        // CHỨC NĂNG: KẾT THÚC & TÍNH TIỀN MÁY THỦ CÔNG
        // ==========================================
        private void btnKetThuc_Click(object sender, EventArgs e)
        {
            if (dgvSD.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng click chọn dòng phiên cần kết thúc dưới bảng!");
                return;
            }

            // Kiểm tra dữ liệu ô gõ nhập số giờ chơi
            if (string.IsNullOrWhiteSpace(txtSoGio.Text) || !double.TryParse(txtSoGio.Text, out double soGio))
            {
                MessageBox.Show("Vui lòng nhập số giờ chơi hợp lệ (Ví dụ: 2 hoặc 1.5)!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoGio.Focus();
                return;
            }

            try
            {
                int targetMaHD = Convert.ToInt32(dgvSD.CurrentRow.Cells["MaHoaDon"].Value);
                DateTime start = Convert.ToDateTime(dgvSD.CurrentRow.Cells["ThoiGianBatDau"].Value);

                // Thời gian kết thúc = Thời gian bắt đầu + Số giờ vừa nhập thủ công
                DateTime gioKetThuc = start.AddHours(soGio);

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    // Lấy thông tin giá tiền và mã máy thực tế từ dòng đang chọn
                    string sqlGet = @"
                    SELECT pd.MaPhien, mt.GiaTheoGio, pd.MaMay 
                    FROM HoaDon hd
                    INNER JOIN PhienDung pd ON hd.MaPhien = pd.MaPhien
                    INNER JOIN MayTinh mt ON pd.MaMay = mt.MaMay
                    WHERE hd.MaHoaDon = @mahd AND pd.TrangThai = N'Đang hoạt động'";

                    SqlCommand cmdGet = new SqlCommand(sqlGet, conn);
                    cmdGet.Parameters.AddWithValue("@mahd", targetMaHD);

                    SqlDataReader dr = cmdGet.ExecuteReader();
                    if (!dr.Read())
                    {
                        MessageBox.Show("Phiên máy này không hoạt động hoặc đã kết thúc rồi!");
                        dr.Close();
                        return;
                    }

                    int curMaPhien = Convert.ToInt32(dr["MaPhien"]);
                    int curMaMay = Convert.ToInt32(dr["MaMay"]);
                    decimal giaGioDb = Convert.ToDecimal(dr["GiaTheoGio"]);
                    dr.Close();

                    // Công thức tính tiền: Số giờ nhập vào x Giá tiền máy của database
                    decimal tongTien = (decimal)soGio * giaGioDb;
                    tongTien = Math.Round(tongTien, 0); // Làm tròn số tiền

                    // Lưu dữ liệu đóng phiên vào SQL
                    string sql = @"
                    UPDATE PhienDung
                    SET ThoiGianKetThuc = @kt, TongTienMay = @tien, TrangThai = N'Đã kết thúc'
                    WHERE MaPhien = @maphien";

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@kt", gioKetThuc);
                    cmd.Parameters.AddWithValue("@tien", tongTien);
                    cmd.Parameters.AddWithValue("@maphien", curMaPhien);
                    cmd.ExecuteNonQuery();

                    // Giải phóng máy về trạng thái Trống
                    string sqlMay = @"UPDATE MayTinh SET TrangThai = N'Trống' WHERE MaMay = @mamay";
                    SqlCommand cmdMay = new SqlCommand(sqlMay, conn);
                    cmdMay.Parameters.AddWithValue("@mamay", curMaMay);
                    cmdMay.ExecuteNonQuery();

                    MessageBox.Show("Tính tiền thủ công hoàn tất!\nTổng tiền máy: " + tongTien.ToString("N0") + " VNĐ");
                }

                LoadMay();
                LoadHoaDon();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết thúc: " + ex.Message);
            }
        }

        // ==========================================
        // CHỨC NĂNG: THANH TOÁN (TRỪ TIỀN TÀI KHOẢN KHÁCH)
        // ==========================================
        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (dgvSD.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn dòng hóa đơn cần thanh toán dưới bảng!");
                return;
            }

            try
            {
                int targetMaHD = Convert.ToInt32(dgvSD.CurrentRow.Cells["MaHoaDon"].Value);

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    // 1. Thu thập dữ liệu doanh thu máy và món dịch vụ
                    string sqlGet = @"
                    SELECT pd.TongTienMay, hd.TongTienDichVu, pd.MaKhachHang 
                    FROM HoaDon hd
                    INNER JOIN PhienDung pd ON hd.MaPhien = pd.MaPhien
                    WHERE hd.MaHoaDon = @mahd";

                    SqlCommand cmdGet = new SqlCommand(sqlGet, conn);
                    cmdGet.Parameters.AddWithValue("@mahd", targetMaHD);

                    SqlDataReader dr = cmdGet.ExecuteReader();
                    if (!dr.Read()) { dr.Close(); return; }

                    decimal tienMay = Convert.ToDecimal(dr["TongTienMay"]);
                    decimal tienDV = Convert.ToDecimal(dr["TongTienDichVu"]);
                    int dbMaKH = Convert.ToInt32(dr["MaKhachHang"]);
                    dr.Close();

                    decimal tongTienThanhToan = tienMay + tienDV;

                    // 2. Lấy số dư hiện tại trong ví tài khoản hội viên của khách
                    string sqlWallet = "SELECT SoDuTK FROM KhachHang WHERE MaKhachHang = @makh";
                    SqlCommand cmdWallet = new SqlCommand(sqlWallet, conn);
                    cmdWallet.Parameters.AddWithValue("@makh", dbMaKH);
                    decimal soDuHienTai = Convert.ToDecimal(cmdWallet.ExecuteScalar());

                    if (soDuHienTai < tongTienThanhToan)
                    {
                        MessageBox.Show($"Tài khoản khách không đủ số dư!\nTổng tiền: {tongTienThanhToan:N0}đ\nHiện có: {soDuHienTai:N0}đ");
                        return;
                    }

                    // 3. Tiến hành trừ tiền số dư tài khoản khách
                    string sqlMinus = "UPDATE KhachHang SET SoDuTK = SoDuTK - @money WHERE MaKhachHang = @makh";
                    SqlCommand cmdMinus = new SqlCommand(sqlMinus, conn);
                    cmdMinus.Parameters.AddWithValue("@money", tongTienThanhToan);
                    cmdMinus.Parameters.AddWithValue("@makh", dbMaKH);
                    cmdMinus.ExecuteNonQuery();

                    // 4. Chốt số tiền tổng vào Hóa đơn lưu trữ và cập nhật thời điểm hiện tại
                    string sqlPay = @"UPDATE HoaDon SET TongTienThanhToan = @tong, NgayThanhToan = GETDATE() WHERE MaHoaDon = @mahd";
                    SqlCommand cmdPay = new SqlCommand(sqlPay, conn);
                    cmdPay.Parameters.AddWithValue("@tong", tongTienThanhToan);
                    cmdPay.Parameters.AddWithValue("@mahd", targetMaHD);
                    cmdPay.ExecuteNonQuery();

                    MessageBox.Show($"Thanh toán hóa đơn số {targetMaHD} thành công!\nĐã trừ: {tongTienThanhToan:N0} VNĐ vào số dư hội viên.", "Hoàn tất");
                }

                LoadHoaDon();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thực thi thanh toán: " + ex.Message);
            }
        }
    }
}
