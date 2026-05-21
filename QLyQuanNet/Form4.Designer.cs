namespace QLyQuanNet
{
    partial class Form4
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.cboMay = new System.Windows.Forms.ComboBox();
            this.cboKhach = new System.Windows.Forms.ComboBox();
            this.txtSoGio = new System.Windows.Forms.TextBox();
            this.dgvSD = new System.Windows.Forms.DataGridView();
            this.dtpBatDau = new System.Windows.Forms.DateTimePicker();
            this.btnBatDau = new System.Windows.Forms.Button();
            this.btnKetThuc = new System.Windows.Forms.Button();
            this.btnThanhToan = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSD)).BeginInit();
            this.SuspendLayout();
            // 
            // cboMay
            // 
            this.cboMay.Location = new System.Drawing.Point(12, 12);
            this.cboMay.Name = "cboMay";
            this.cboMay.Size = new System.Drawing.Size(200, 24);
            this.cboMay.TabIndex = 7;
            this.cboMay.SelectedIndexChanged += new System.EventHandler(this.cboMay_SelectedIndexChanged);
            // 
            // cboKhach
            // 
            this.cboKhach.Location = new System.Drawing.Point(220, 12);
            this.cboKhach.Name = "cboKhach";
            this.cboKhach.Size = new System.Drawing.Size(200, 24);
            this.cboKhach.TabIndex = 6;
            this.cboKhach.SelectedIndexChanged += new System.EventHandler(this.cboKhach_SelectedIndexChanged);
            // 
            // txtSoGio
            // 
            this.txtSoGio.Location = new System.Drawing.Point(430, 12);
            this.txtSoGio.Name = "txtSoGio";
            this.txtSoGio.Size = new System.Drawing.Size(100, 22);
            this.txtSoGio.TabIndex = 5;
            // 
            // dgvSD
            // 
            this.dgvSD.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSD.ColumnHeadersHeight = 29;
            this.dgvSD.Location = new System.Drawing.Point(12, 90);
            this.dgvSD.Name = "dgvSD";
            this.dgvSD.RowHeadersWidth = 51;
            this.dgvSD.Size = new System.Drawing.Size(760, 340);
            this.dgvSD.TabIndex = 0;
            this.dgvSD.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSD_CellClick);
            // 
            // dtpBatDau
            // 
            this.dtpBatDau.Location = new System.Drawing.Point(12, 45);
            this.dtpBatDau.Name = "dtpBatDau";
            this.dtpBatDau.Size = new System.Drawing.Size(200, 22);
            this.dtpBatDau.TabIndex = 4;
            // 
            // btnBatDau
            // 
            this.btnBatDau.Location = new System.Drawing.Point(220, 45);
            this.btnBatDau.Name = "btnBatDau";
            this.btnBatDau.Size = new System.Drawing.Size(90, 30);
            this.btnBatDau.TabIndex = 3;
            this.btnBatDau.Text = "Bắt đầu";
            this.btnBatDau.Click += new System.EventHandler(this.btnBatDau_Click);
            // 
            // btnKetThuc
            // 
            this.btnKetThuc.Location = new System.Drawing.Point(316, 45);
            this.btnKetThuc.Name = "btnKetThuc";
            this.btnKetThuc.Size = new System.Drawing.Size(90, 30);
            this.btnKetThuc.TabIndex = 2;
            this.btnKetThuc.Text = "Kết thúc";
            this.btnKetThuc.Click += new System.EventHandler(this.btnKetThuc_Click);
            // 
            // btnThanhToan
            // 
            this.btnThanhToan.Location = new System.Drawing.Point(412, 45);
            this.btnThanhToan.Name = "btnThanhToan";
            this.btnThanhToan.Size = new System.Drawing.Size(90, 30);
            this.btnThanhToan.TabIndex = 1;
            this.btnThanhToan.Text = "Thanh toán";
            this.btnThanhToan.Click += new System.EventHandler(this.btnThanhToan_Click);
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvSD);
            this.Controls.Add(this.btnThanhToan);
            this.Controls.Add(this.btnKetThuc);
            this.Controls.Add(this.btnBatDau);
            this.Controls.Add(this.dtpBatDau);
            this.Controls.Add(this.txtSoGio);
            this.Controls.Add(this.cboKhach);
            this.Controls.Add(this.cboMay);
            this.Name = "Form4";
            this.Text = "Phiên sử dụng";
            this.Load += new System.EventHandler(this.Form4_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSD)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.ComboBox cboMay;
        private System.Windows.Forms.ComboBox cboKhach;
        private System.Windows.Forms.TextBox txtSoGio;
        private System.Windows.Forms.DataGridView dgvSD;
        private System.Windows.Forms.DateTimePicker dtpBatDau;
        private System.Windows.Forms.Button btnBatDau;
        private System.Windows.Forms.Button btnKetThuc;
        private System.Windows.Forms.Button btnThanhToan;

        #endregion
    }
}