using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QLyQuanNet
{
    public partial class Form1 : Form
    {
        string connStr = @"Data Source=.\SQLEXPRESS;
Initial Catalog=QuanLyQuanNet;
Integrated Security=True;
Encrypt=True;
TrustServerCertificate=True;";

        private System.Data.SqlClient.SqlDataAdapter da;
        private DataTable dt;

        public Form1()
        {
            InitializeComponent();

            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnReset.Click += btnReset_Click;
            btnDangXuat.Click += btnDangXuat_Click;

            btnThongKe.Click += btnThongKe_Click;
            btnMayTinh.Click += btnMayTinh_Click;
            btnKhachHang.Click += btnKhachHang_Click;
            btnPhienDung.Click += btnPhienDung_Click;
            btnHoaDon.Click += btnHoaDon_Click;
            btnNhanVien.Click += btnNhanVien_Click;
            btnDichVu.Click += btnDichVu_Click;

            dgvMayTinh.CellClick += dgvMayTinh_CellClick;
            Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cbTrangThai.Items.Clear();

            cbTrangThai.Items.AddRange(
                new object[]
                {
                    "Trống",
                    "Đang dùng",
                    "Hỏng"
                });

            LoadData();
            LoadThongKe();
        }

        // =========================
        // LOAD DỮ LIỆU
        // =========================
        void LoadData()
        {
            try
            {
                using (System.Data.SqlClient.SqlConnection conn = new System.Data.SqlClient.SqlConnection(connStr))
                {
                    string sql = "SELECT * FROM MayTinh";

                    da = new System.Data.SqlClient.SqlDataAdapter(sql, conn);

                    dt = new DataTable();

                    da.Fill(dt);

                    dgvMayTinh.DataSource = dt;
                }

                dgvMayTinh.Columns[0].HeaderText = "Mã Máy";
                dgvMayTinh.Columns[1].HeaderText = "Tên Máy";
                dgvMayTinh.Columns[2].HeaderText = "Trạng Thái";
                dgvMayTinh.Columns[3].HeaderText = "Giá Theo Giờ";

                dgvMayTinh.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        // =========================
        // LOAD THỐNG KÊ
        // =========================
        void LoadThongKe()
        {
            try
            {
                using (System.Data.SqlClient.SqlConnection conn = new System.Data.SqlClient.SqlConnection(connStr))
                {
                    conn.Open();

                    System.Data.SqlClient.SqlCommand cmdTong =
                        new System.Data.SqlClient.SqlCommand(
                            "SELECT COUNT(*) FROM MayTinh",
                            conn);

                    lblTongMay.Text =
                        cmdTong.ExecuteScalar().ToString();

                    System.Data.SqlClient.SqlCommand cmdDangDung =
                        new System.Data.SqlClient.SqlCommand(
                            "SELECT COUNT(*) FROM MayTinh WHERE TrangThai=N'Đang dùng'",
                            conn);

                    lblDangDung.Text =
                        cmdDangDung.ExecuteScalar().ToString();

                    System.Data.SqlClient.SqlCommand cmdTrong =
                        new System.Data.SqlClient.SqlCommand(
                            "SELECT COUNT(*) FROM MayTinh WHERE TrangThai=N'Trống'",
                            conn);

                    lblMayTrong.Text =
                        cmdTrong.ExecuteScalar().ToString();

                    System.Data.SqlClient.SqlCommand cmdDoanhThu =
                        new System.Data.SqlClient.SqlCommand(
                            "SELECT ISNULL(SUM(TongTienThanhToan),0) FROM HoaDon",
                            conn);

                    decimal doanhThu =
                        Convert.ToDecimal(cmdDoanhThu.ExecuteScalar());

                    lblDoanhThu.Text =
                        doanhThu.ToString("#,##0") + " VNĐ";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thống kê: " + ex.Message);
            }
        }

        // =========================
        // RESET
        // =========================
        void ResetData()
        {
            txtTenMay.Clear();
            txtGia.Clear();

            cbTrangThai.SelectedIndex = -1;

            txtTenMay.Focus();
        }

        // =========================
        // CLICK DGV
        // =========================
        private void dgvMayTinh_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row =
                    dgvMayTinh.Rows[e.RowIndex];

                txtTenMay.Text =
                    row.Cells["TenMay"].Value.ToString();

                cbTrangThai.Text =
                    row.Cells["TrangThai"].Value.ToString();

                txtGia.Text =
                    row.Cells["GiaTheoGio"].Value.ToString();
            }
        }

        // =========================
        // THÊM
        // =========================
        private void btnThem_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                if (txtTenMay.Text.Trim() == "")
                {
                    MessageBox.Show("Nhập tên máy");
                    return;
                }

                if (cbTrangThai.Text.Trim() == "")
                {
                    MessageBox.Show("Chọn trạng thái");
                    return;
                }

                decimal gia;

                if (!decimal.TryParse(txtGia.Text, out gia))
                {
                    MessageBox.Show("Giá không hợp lệ");
                    return;
                }

                using (System.Data.SqlClient.SqlConnection conn =
                    new System.Data.SqlClient.SqlConnection(connStr))
                {
                    conn.Open();

                    string sql =
                        @"INSERT INTO MayTinh
                        (TenMay, TrangThai, GiaTheoGio)
                        VALUES
                        (@ten, @tt, @gia)";

                    using (System.Data.SqlClient.SqlCommand cmd =
                        new System.Data.SqlClient.SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@ten",
                            txtTenMay.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@tt",
                            cbTrangThai.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@gia",
                            gia);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Thêm thành công");

                LoadData();
                LoadThongKe();
                ResetData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm: " + ex.Message);
            }
        }

        // =========================
        // SỬA
        // =========================
        private void btnSua_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                if (dgvMayTinh.CurrentRow == null)
                {
                    MessageBox.Show("Chọn máy cần sửa");
                    return;
                }

                int maMay =
                    Convert.ToInt32(
                        dgvMayTinh.CurrentRow.Cells["MaMay"].Value);

                decimal gia;

                if (!decimal.TryParse(txtGia.Text, out gia))
                {
                    MessageBox.Show("Giá không hợp lệ");
                    return;
                }

                using (System.Data.SqlClient.SqlConnection conn =
                    new System.Data.SqlClient.SqlConnection(connStr))
                {
                    conn.Open();

                    string sql =
                        @"UPDATE MayTinh
                        SET
                        TenMay=@ten,
                        TrangThai=@tt,
                        GiaTheoGio=@gia
                        WHERE MaMay=@id";

                    using (System.Data.SqlClient.SqlCommand cmd =
                        new System.Data.SqlClient.SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@id",
                            maMay);

                        cmd.Parameters.AddWithValue(
                            "@ten",
                            txtTenMay.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@tt",
                            cbTrangThai.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@gia",
                            gia);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Sửa thành công");

                LoadData();
                LoadThongKe();
                ResetData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa: " + ex.Message);
            }
        }

        // =========================
        // XÓA
        // =========================
        private void btnXoa_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                if (dgvMayTinh.CurrentRow == null)
                {
                    MessageBox.Show("Chọn máy cần xóa");
                    return;
                }

                DialogResult rs =
                    MessageBox.Show(
                        "Bạn có chắc muốn xóa?",
                        "Thông báo",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                if (rs != DialogResult.Yes)
                    return;

                int maMay =
                    Convert.ToInt32(
                        dgvMayTinh.CurrentRow.Cells["MaMay"].Value);

                using (System.Data.SqlClient.SqlConnection conn =
                    new System.Data.SqlClient.SqlConnection(connStr))
                {
                    conn.Open();

                    System.Data.SqlClient.SqlTransaction trans =
                        conn.BeginTransaction();

                    try
                    {
                        string sql1 =
                            "DELETE FROM PhienDung WHERE MaMay=@id";

                        using (System.Data.SqlClient.SqlCommand cmd1 =
                            new System.Data.SqlClient.SqlCommand(sql1, conn, trans))
                        {
                            cmd1.Parameters.AddWithValue(
                                "@id",
                                maMay);

                            cmd1.ExecuteNonQuery();
                        }

                        string sql2 =
                            "DELETE FROM MayTinh WHERE MaMay=@id";

                        using (System.Data.SqlClient.SqlCommand cmd2 =
                            new System.Data.SqlClient.SqlCommand(sql2, conn, trans))
                        {
                            cmd2.Parameters.AddWithValue(
                                "@id",
                                maMay);

                            cmd2.ExecuteNonQuery();
                        }

                        trans.Commit();

                        MessageBox.Show("Xóa thành công");
                    }
                    catch (Exception ex2)
                    {
                        trans.Rollback();

                        MessageBox.Show(
                            "Lỗi transaction: " + ex2.Message);
                    }
                }

                LoadData();
                LoadThongKe();
                ResetData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa: " + ex.Message);
            }
        }

        // =========================
        // RESET
        // =========================
        private void btnReset_Click(
            object sender,
            EventArgs e)
        {
            ResetData();
        }

        // =========================
        // ĐĂNG XUẤT
        // =========================
        private void btnDangXuat_Click(
            object sender,
            EventArgs e)
        {
            DialogResult rs =
                MessageBox.Show(
                    "Bạn muốn thoát?",
                    "Thông báo",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (rs == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        // =========================
        // MỞ FORM
        // =========================
        private void btnThongKe_Click(
            object sender,
            EventArgs e)
        {
            Form1 f = new Form1();
            f.ShowDialog();
        }

        private void btnMayTinh_Click(
            object sender,
            EventArgs e)
        {
            MessageBox.Show("Đang ở form Máy Tính");
        }

        private void btnKhachHang_Click(
            object sender,
            EventArgs e)
        {
            Form3 f = new Form3();
            f.ShowDialog();
        }

        private void btnPhienDung_Click(
            object sender,
            EventArgs e)
        {
            Form4 f = new Form4();
            f.ShowDialog();
        }

        private void btnDichVu_Click(
            object sender,
            EventArgs e)
        {
            Form5 f = new Form5();
            f.ShowDialog();
        }

        private void btnHoaDon_Click(
            object sender,
            EventArgs e)
        {
            Form6 f = new Form6();
            f.ShowDialog();
        }

        private void btnNhanVien_Click(
            object sender,
            EventArgs e)
        {
            Form8 f = new Form8();
            f.ShowDialog();
        }
    }
}