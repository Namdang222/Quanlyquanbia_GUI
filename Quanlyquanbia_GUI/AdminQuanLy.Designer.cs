namespace Quanlyquanbia_GUI
{
    partial class AdminQuanLy
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.topBar = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.tabPage_Quanlydichvu = new System.Windows.Forms.TabPage();
            this.tabPage_QuanlyHD = new System.Windows.Forms.TabPage();
            this.tabPage_QuanLyKH = new System.Windows.Forms.TabPage();
            this.tabPage_BanBia = new System.Windows.Forms.TabPage();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage_QuanLyTK = new System.Windows.Forms.TabPage();
            this.Tabpage_Thongkedt = new System.Windows.Forms.TabPage();
            this.topBar.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.SuspendLayout();
            // 
            // topBar
            // 
            this.topBar.BackColor = System.Drawing.Color.DarkSlateGray;
            this.topBar.Controls.Add(this.lblTitle);
            this.topBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.topBar.Location = new System.Drawing.Point(0, 0);
            this.topBar.Name = "topBar";
            this.topBar.Size = new System.Drawing.Size(1200, 60);
            this.topBar.TabIndex = 2;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(411, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(362, 37);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "ADMIN QUẢN LÝ BILLIARD";
            // 
            // tabPage_Quanlydichvu
            // 
            this.tabPage_Quanlydichvu.BackColor = System.Drawing.Color.Gray;
            this.tabPage_Quanlydichvu.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.tabPage_Quanlydichvu.Location = new System.Drawing.Point(4, 39);
            this.tabPage_Quanlydichvu.Name = "tabPage_Quanlydichvu";
            this.tabPage_Quanlydichvu.Size = new System.Drawing.Size(1192, 613);
            this.tabPage_Quanlydichvu.TabIndex = 3;
            this.tabPage_Quanlydichvu.Text = "Quản lý dịch vụ";
            // 
            // tabPage_QuanlyHD
            // 
            this.tabPage_QuanlyHD.BackColor = System.Drawing.Color.NavajoWhite;
            this.tabPage_QuanlyHD.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.tabPage_QuanlyHD.Location = new System.Drawing.Point(4, 39);
            this.tabPage_QuanlyHD.Name = "tabPage_QuanlyHD";
            this.tabPage_QuanlyHD.Size = new System.Drawing.Size(1192, 613);
            this.tabPage_QuanlyHD.TabIndex = 2;
            this.tabPage_QuanlyHD.Text = "Quản lý hóa đơn";
            // 
            // tabPage_QuanLyKH
            // 
            this.tabPage_QuanLyKH.BackColor = System.Drawing.Color.Tomato;
            this.tabPage_QuanLyKH.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.tabPage_QuanLyKH.Location = new System.Drawing.Point(4, 39);
            this.tabPage_QuanLyKH.Name = "tabPage_QuanLyKH";
            this.tabPage_QuanLyKH.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_QuanLyKH.Size = new System.Drawing.Size(1192, 613);
            this.tabPage_QuanLyKH.TabIndex = 1;
            this.tabPage_QuanLyKH.Text = "Quản lý khách hàng";
            // 
            // tabPage_BanBia
            // 
            this.tabPage_BanBia.AllowDrop = true;
            this.tabPage_BanBia.BackColor = System.Drawing.Color.Turquoise;
            this.tabPage_BanBia.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.tabPage_BanBia.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabPage_BanBia.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.tabPage_BanBia.Location = new System.Drawing.Point(4, 39);
            this.tabPage_BanBia.Name = "tabPage_BanBia";
            this.tabPage_BanBia.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_BanBia.Size = new System.Drawing.Size(1192, 613);
            this.tabPage_BanBia.TabIndex = 0;
            this.tabPage_BanBia.Text = "Bàn billiard";
            this.tabPage_BanBia.UseWaitCursor = true;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage_BanBia);
            this.tabControl1.Controls.Add(this.tabPage_QuanLyKH);
            this.tabControl1.Controls.Add(this.tabPage_QuanlyHD);
            this.tabControl1.Controls.Add(this.tabPage_Quanlydichvu);
            this.tabControl1.Controls.Add(this.tabPage_QuanLyTK);
            this.tabControl1.Controls.Add(this.Tabpage_Thongkedt);
            this.tabControl1.ItemSize = new System.Drawing.Size(50, 35);
            this.tabControl1.Location = new System.Drawing.Point(0, 66);
            this.tabControl1.Multiline = true;
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1200, 656);
            this.tabControl1.TabIndex = 1;
            // 
            // tabPage_QuanLyTK
            // 
            this.tabPage_QuanLyTK.BackColor = System.Drawing.Color.RosyBrown;
            this.tabPage_QuanLyTK.Location = new System.Drawing.Point(4, 39);
            this.tabPage_QuanLyTK.Name = "tabPage_QuanLyTK";
            this.tabPage_QuanLyTK.Size = new System.Drawing.Size(1192, 613);
            this.tabPage_QuanLyTK.TabIndex = 4;
            this.tabPage_QuanLyTK.Text = "Quản lý tài khoản";
            // 
            // Tabpage_Thongkedt
            // 
            this.Tabpage_Thongkedt.Location = new System.Drawing.Point(4, 39);
            this.Tabpage_Thongkedt.Name = "Tabpage_Thongkedt";
            this.Tabpage_Thongkedt.Size = new System.Drawing.Size(1192, 613);
            this.Tabpage_Thongkedt.TabIndex = 5;
            this.Tabpage_Thongkedt.Text = "Thống kê doanh thu";
            this.Tabpage_Thongkedt.UseVisualStyleBackColor = true;
            // 
            // AdminQuanLy
            // 
            this.ClientSize = new System.Drawing.Size(1200, 720);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.topBar);
            this.Name = "AdminQuanLy";
            this.Text = "Admin Quản Lý";
            this.topBar.ResumeLayout(false);
            this.topBar.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private void ConfigureMenuButton(Bunifu.UI.WinForms.BunifuButton.BunifuButton btn, string text)
        {
            btn.ButtonText = text;
            btn.Width = 180;
            btn.Height = 50;
            btn.Margin = new System.Windows.Forms.Padding(10, 10, 10, 5);
            btn.IdleFillColor = System.Drawing.Color.FromArgb(55, 55, 75);
            btn.IdleBorderColor = System.Drawing.Color.Transparent;
            btn.ForeColor = System.Drawing.Color.White;
            btn.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        }

        #endregion
        private System.Windows.Forms.Panel topBar;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TabPage tabPage_Quanlydichvu;
        private System.Windows.Forms.TabPage tabPage_QuanlyHD;
        private System.Windows.Forms.TabPage tabPage_QuanLyKH;
        private System.Windows.Forms.TabPage tabPage_BanBia;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage_QuanLyTK;
        private System.Windows.Forms.TabPage Tabpage_Thongkedt;
    }
}
