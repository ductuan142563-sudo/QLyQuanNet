using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QLyQuanNet
{
    public partial class Form5 : Form
    {
        string connStr = @"Data Source=.\SQLEXPRESS;
Initial Catalog=QuanLyQuanNet;
Integrated Security=True;
Encrypt=True;
TrustServerCertificate=True;";

        public Form5()
        {
            InitializeComponent();

            this.Load += Form5_Load;

            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnReset.Click += btnReset_Click;

            dgvDichVu.CellClick += dgvDichVu_CellClick;
        }

        // =========================
        // LOAD FORM
        // =========================
        private void Form5_Load(object sender, EventArgs e)
        {
            try
            {
                dgvDichVu.BorderStyle = BorderStyle.None;
                dgvDichVu.BackgroundColor = Color.White;

                dgvDichVu.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                dgvDichVu.SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect;

                dgvDichVu.AllowUserToAddRows = false;

                dgvDichVu.ReadOnly = true;

                LoadDichVu();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi khởi tạo giao diện: " + ex.Message);
            }
        }

        // =========================
        // LOAD DỮ LIỆU
        // =========================
        private void LoadDichVu()
        {
            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql =
                        @"SELECT
                        MaDichVu,
                        TenDichVu,
                        GiaTien
                        FROM DichVu";

                    using (SqlDataAdapter da =
                        new SqlDataAdapter(sql, conn))
                    {
                        DataTable dt = new DataTable();

                        da.Fill(dt);

                        dgvDichVu.DataSource = dt;
                    }
                }

                dgvDichVu.Columns[0].HeaderText = "Mã DV";
                dgvDichVu.Columns[1].HeaderText = "Tên Dịch Vụ";
                dgvDichVu.Columns[2].HeaderText = "Giá";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tải danh sách dịch vụ: " + ex.Message);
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
                if (txtTenDV.Text.Trim() == "")
                {
                    MessageBox.Show("Nhập tên dịch vụ");
                    return;
                }

                decimal gia;

                if (!decimal.TryParse(txtGia.Text, out gia))
                {
                    MessageBox.Show("Giá không hợp lệ");
                    return;
                }

                using (SqlConnection conn =
                    new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql =
                        @"INSERT INTO DichVu
                        (
                            TenDichVu,
                            GiaTien
                        )
                        VALUES
                        (
                            @ten,
                            @gia
                        )";

                    using (SqlCommand cmd =
                        new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@ten",
                            txtTenDV.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@gia",
                            gia);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Thêm thành công");

                LoadDichVu();

                ResetData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi thêm dữ liệu: " + ex.Message);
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
                if (txtMaDV.Text.Trim() == "")
                {
                    MessageBox.Show("Chọn dịch vụ cần sửa");
                    return;
                }

                decimal gia;

                if (!decimal.TryParse(txtGia.Text, out gia))
                {
                    MessageBox.Show("Giá không hợp lệ");
                    return;
                }

                using (SqlConnection conn =
                    new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql =
                        @"UPDATE DichVu
                        SET
                        TenDichVu=@ten,
                        GiaTien=@gia
                        WHERE MaDichVu=@id";

                    using (SqlCommand cmd =
                        new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@id",
                            txtMaDV.Text);

                        cmd.Parameters.AddWithValue(
                            "@ten",
                            txtTenDV.Text.Trim());

                        cmd.Parameters.AddWithValue(
                            "@gia",
                            gia);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Sửa thành công");

                LoadDichVu();

                ResetData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi sửa dữ liệu: " + ex.Message);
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
                if (txtMaDV.Text.Trim() == "")
                {
                    MessageBox.Show("Chọn dịch vụ cần xóa");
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

                using (SqlConnection conn =
                    new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql =
                        "DELETE FROM DichVu WHERE MaDichVu=@id";

                    using (SqlCommand cmd =
                        new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@id",
                            txtMaDV.Text);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Xóa thành công");

                LoadDichVu();

                ResetData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể xóa: " + ex.Message);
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

        private void ResetData()
        {
            txtMaDV.Clear();
            txtTenDV.Clear();
            txtGia.Clear();

            txtTenDV.Focus();
        }

        // =========================
        // CLICK DGV
        // =========================
        private void dgvDichVu_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row =
                dgvDichVu.Rows[e.RowIndex];

            txtMaDV.Text =
                row.Cells[0].Value.ToString();

            txtTenDV.Text =
                row.Cells[1].Value.ToString();

            txtGia.Text =
                row.Cells[2].Value.ToString();
        }
    }
}