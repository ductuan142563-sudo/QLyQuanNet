// using Microsoft.Data.SqlClient; (removed to use System.Data.SqlClient for .NET Framework)
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
// Charting removed to avoid needing extra project reference. A placeholder panel is used instead.

namespace QLyQuanNet
{
    public partial class FormThongKe : Form
    {
        string connStr = @"Data Source=.\SQLEXPRESS;Initial Catalog=TenDatabase;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";

        public FormThongKe()
        {
            InitializeComponent();
        }

        // ================= FORM LOAD =================
        private void FormThongKe_Load(object sender, EventArgs e)
        {
            LoadThongKe();

            LoadChart();

            StyleDataGridView();

            StyleButton();

            LoadTongDoanhThu();

            LoadTongKhachHang();

            LoadTongHoaDon();

            LoadTongMay();
        }

        // ================= STYLE GRIDVIEW =================
        void StyleDataGridView()
        {
            dgvThongKe.BorderStyle = BorderStyle.None;

            dgvThongKe.AlternatingRowsDefaultCellStyle.BackColor =
                Color.LightBlue;

            dgvThongKe.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            dgvThongKe.DefaultCellStyle.SelectionBackColor =
                Color.RoyalBlue;

            dgvThongKe.DefaultCellStyle.SelectionForeColor =
                Color.White;

            dgvThongKe.BackgroundColor = Color.White;

            dgvThongKe.EnableHeadersVisualStyles = false;

            dgvThongKe.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.None;

            dgvThongKe.ColumnHeadersDefaultCellStyle.BackColor =
                Color.RoyalBlue;

            dgvThongKe.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvThongKe.ColumnHeadersHeight = 40;

            dgvThongKe.RowTemplate.Height = 35;

            dgvThongKe.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvThongKe.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvThongKe.AllowUserToAddRows = false;
        }

        // ================= STYLE BUTTON =================
        void StyleButton()
        {
            btnNgay.FlatStyle = FlatStyle.Flat;
            btnThang.FlatStyle = FlatStyle.Flat;
            btnNam.FlatStyle = FlatStyle.Flat;

            btnNgay.FlatAppearance.BorderSize = 0;
            btnThang.FlatAppearance.BorderSize = 0;
            btnNam.FlatAppearance.BorderSize = 0;
        }

        // ================= LOAD DATAGRIDVIEW =================
        void LoadThongKe()
        {
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT * FROM HoaDon",
                connStr);

            DataTable dt = new DataTable();

            da.Fill(dt);

            dgvThongKe.DataSource = dt;
        }

        // ================= LOAD CHART =================
        void LoadChart()
        {
            // Charting control removed to avoid external assembly dependency.
            // Use a simple placeholder panel with a label for now.
            if (chartDoanhThu != null)
            {
                chartDoanhThu.Controls.Clear();

                Label placeholder = new Label();
                placeholder.Text = "Biểu đồ doanh thu (yêu cầu System.Windows.Forms.DataVisualization.Charting)";
                placeholder.AutoSize = true;
                placeholder.Location = new Point(10, 10);

                chartDoanhThu.Controls.Add(placeholder);
            }
        }

        // ================= TỔNG DOANH THU =================
        void LoadTongDoanhThu()
        {
            SqlConnection conn = new SqlConnection(connStr);
            conn.Open();

            SqlCommand cmd = new SqlCommand(
                "SELECT SUM(TongTien) FROM HoaDon",
                conn);

            object result = cmd.ExecuteScalar();

            if (result != DBNull.Value)
            {
                lblDoanhThu.Text =
                    Convert.ToDouble(result).ToString("N0") + " VNĐ";
            }

            conn.Close();
        }

        // ================= TỔNG KHÁCH =================
        void LoadTongKhachHang()
        {
            SqlConnection conn = new SqlConnection(connStr);
            conn.Open();

            SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM KhachHang",
                conn);

            int count = (int)cmd.ExecuteScalar();

            lblKhachHang.Text = count.ToString();

            conn.Close();
        }

        // ================= TỔNG HÓA ĐƠN =================
        void LoadTongHoaDon()
        {
            SqlConnection conn = new SqlConnection(connStr);
            conn.Open();

            SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM HoaDon",
                conn);

            int count = (int)cmd.ExecuteScalar();

            lblHoaDon.Text = count.ToString();

            conn.Close();
        }

        // ================= TỔNG MÁY =================
        void LoadTongMay()
        {
            SqlConnection conn = new SqlConnection(connStr);
            conn.Open();

            SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM MayTinh",
                conn);

            int count = (int)cmd.ExecuteScalar();

            lblMay.Text = count.ToString();

            conn.Close();
        }

        // ================= THỐNG KÊ NGÀY =================
        private void btnNgay_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Thống kê theo ngày");
        }

        // ================= THỐNG KÊ THÁNG =================
        private void btnThang_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Thống kê theo tháng");
        }

        // ================= THỐNG KÊ NĂM =================
        private void btnNam_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Thống kê theo năm");
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}