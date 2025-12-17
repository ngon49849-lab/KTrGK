namespace GUI
{
    partial class Form1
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.chucNangToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sapXepToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.nhomNguyCoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.xuatBaoCaoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.grpThongTin = new System.Windows.Forms.GroupBox();
            this.btnCapNhat = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.cmbTrangThai = new System.Windows.Forms.ComboBox();
            this.txtSoCa = new System.Windows.Forms.TextBox();
            this.txtTenDP = new System.Windows.Forms.TextBox();
            this.txtMaDP = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvDiaPhuong = new System.Windows.Forms.DataGridView();
            this.colMaDP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenDP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoCa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrangThai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTitle = new System.Windows.Forms.Label();
            this.menuStrip1.SuspendLayout();
            this.grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiaPhuong)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.chucNangToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1179, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // chucNangToolStripMenuItem
            // 
            this.chucNangToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.sapXepToolStripMenuItem,
            this.nhomNguyCoToolStripMenuItem,
            this.xuatBaoCaoToolStripMenuItem});
            this.chucNangToolStripMenuItem.Name = "chucNangToolStripMenuItem";
            this.chucNangToolStripMenuItem.Size = new System.Drawing.Size(93, 24);
            this.chucNangToolStripMenuItem.Text = "Chức năng";
            // 
            // sapXepToolStripMenuItem
            // 
            this.sapXepToolStripMenuItem.Name = "sapXepToolStripMenuItem";
            this.sapXepToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F1;
            this.sapXepToolStripMenuItem.Size = new System.Drawing.Size(319, 26);
            this.sapXepToolStripMenuItem.Text = "Sắp xếp theo số ca nhiễm";
            this.sapXepToolStripMenuItem.Click += new System.EventHandler(this.menuSapXep_Click);
            // 
            // nhomNguyCoToolStripMenuItem
            // 
            this.nhomNguyCoToolStripMenuItem.Name = "nhomNguyCoToolStripMenuItem";
            this.nhomNguyCoToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F2;
            this.nhomNguyCoToolStripMenuItem.Size = new System.Drawing.Size(319, 26);
            this.nhomNguyCoToolStripMenuItem.Text = "Các địa phương nhóm nguy cơ";
            this.nhomNguyCoToolStripMenuItem.Click += new System.EventHandler(this.menuNhomNguyCo_Click);
            // 
            // xuatBaoCaoToolStripMenuItem
            // 
            this.xuatBaoCaoToolStripMenuItem.Name = "xuatBaoCaoToolStripMenuItem";
            this.xuatBaoCaoToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.R)));
            this.xuatBaoCaoToolStripMenuItem.Size = new System.Drawing.Size(319, 26);
            this.xuatBaoCaoToolStripMenuItem.Text = "Xuất Báo cáo";
            this.xuatBaoCaoToolStripMenuItem.Click += new System.EventHandler(this.menuXuatBaoCao_Click);
            // 
            // grpThongTin
            // 
            this.grpThongTin.Controls.Add(this.btnCapNhat);
            this.grpThongTin.Controls.Add(this.btnThem);
            this.grpThongTin.Controls.Add(this.cmbTrangThai);
            this.grpThongTin.Controls.Add(this.txtSoCa);
            this.grpThongTin.Controls.Add(this.txtTenDP);
            this.grpThongTin.Controls.Add(this.txtMaDP);
            this.grpThongTin.Controls.Add(this.label4);
            this.grpThongTin.Controls.Add(this.label3);
            this.grpThongTin.Controls.Add(this.label2);
            this.grpThongTin.Controls.Add(this.label1);
            this.grpThongTin.Location = new System.Drawing.Point(16, 97);
            this.grpThongTin.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpThongTin.Name = "grpThongTin";
            this.grpThongTin.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpThongTin.Size = new System.Drawing.Size(391, 375);
            this.grpThongTin.TabIndex = 1;
            this.grpThongTin.TabStop = false;
            this.grpThongTin.Text = "Thông tin địa phương";
            // 
            // btnCapNhat
            // 
            this.btnCapNhat.Location = new System.Drawing.Point(247, 292);
            this.btnCapNhat.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnCapNhat.Name = "btnCapNhat";
            this.btnCapNhat.Size = new System.Drawing.Size(125, 39);
            this.btnCapNhat.TabIndex = 9;
            this.btnCapNhat.Text = "Cập nhật";
            this.btnCapNhat.UseVisualStyleBackColor = true;
            this.btnCapNhat.Click += new System.EventHandler(this.btnCapNhat_Click);
            // 
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(113, 292);
            this.btnThem.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(125, 39);
            this.btnThem.TabIndex = 8;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // cmbTrangThai
            // 
            this.cmbTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTrangThai.FormattingEnabled = true;
            this.cmbTrangThai.Location = new System.Drawing.Point(145, 219);
            this.cmbTrangThai.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbTrangThai.Name = "cmbTrangThai";
            this.cmbTrangThai.Size = new System.Drawing.Size(225, 24);
            this.cmbTrangThai.TabIndex = 7;
            // 
            // txtSoCa
            // 
            this.txtSoCa.Location = new System.Drawing.Point(145, 165);
            this.txtSoCa.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtSoCa.Name = "txtSoCa";
            this.txtSoCa.Size = new System.Drawing.Size(225, 22);
            this.txtSoCa.TabIndex = 6;
            // 
            // txtTenDP
            // 
            this.txtTenDP.Location = new System.Drawing.Point(145, 111);
            this.txtTenDP.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTenDP.Name = "txtTenDP";
            this.txtTenDP.Size = new System.Drawing.Size(225, 22);
            this.txtTenDP.TabIndex = 5;
            // 
            // txtMaDP
            // 
            this.txtMaDP.Location = new System.Drawing.Point(145, 54);
            this.txtMaDP.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtMaDP.Name = "txtMaDP";
            this.txtMaDP.Size = new System.Drawing.Size(155, 22);
            this.txtMaDP.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(24, 223);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(73, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "Trạng Thái";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(24, 169);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(106, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Số ca nhiễm mới";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(24, 114);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(103, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Tên Địa Phương";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(24, 58);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(98, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Mã Địa Phương";
            // 
            // dgvDiaPhuong
            // 
            this.dgvDiaPhuong.AllowUserToAddRows = false;
            this.dgvDiaPhuong.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDiaPhuong.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMaDP,
            this.colTenDP,
            this.colSoCa,
            this.colTrangThai});
            this.dgvDiaPhuong.Location = new System.Drawing.Point(455, 97);
            this.dgvDiaPhuong.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvDiaPhuong.Name = "dgvDiaPhuong";
            this.dgvDiaPhuong.ReadOnly = true;
            this.dgvDiaPhuong.RowHeadersWidth = 51;
            this.dgvDiaPhuong.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDiaPhuong.Size = new System.Drawing.Size(681, 375);
            this.dgvDiaPhuong.TabIndex = 2;
            this.dgvDiaPhuong.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDiaPhuong_CellClick);
            // 
            // colMaDP
            // 
            this.colMaDP.HeaderText = "Mã ĐP";
            this.colMaDP.MinimumWidth = 6;
            this.colMaDP.Name = "colMaDP";
            this.colMaDP.ReadOnly = true;
            this.colMaDP.Width = 125;
            // 
            // colTenDP
            // 
            this.colTenDP.HeaderText = "Tên ĐP";
            this.colTenDP.MinimumWidth = 6;
            this.colTenDP.Name = "colTenDP";
            this.colTenDP.ReadOnly = true;
            this.colTenDP.Width = 150;
            // 
            // colSoCa
            // 
            this.colSoCa.HeaderText = "Ca nhiễm";
            this.colSoCa.MinimumWidth = 6;
            this.colSoCa.Name = "colSoCa";
            this.colSoCa.ReadOnly = true;
            this.colSoCa.Width = 125;
            // 
            // colTrangThai
            // 
            this.colTrangThai.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colTrangThai.HeaderText = "Trạng Thái";
            this.colTrangThai.MinimumWidth = 6;
            this.colTrangThai.Name = "colTrangThai";
            this.colTrangThai.ReadOnly = true;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.Blue;
            this.lblTitle.Location = new System.Drawing.Point(447, 42);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(374, 39);
            this.lblTitle.TabIndex = 3;
            this.lblTitle.Text = "Tình hình dịch Covid 19";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1179, 506);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.dgvDiaPhuong);
            this.Controls.Add(this.grpThongTin);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Form1";
            this.Text = "Thông tin địa phương";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.grpThongTin.ResumeLayout(false);
            this.grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDiaPhuong)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem chucNangToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sapXepToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem nhomNguyCoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem xuatBaoCaoToolStripMenuItem;
        private System.Windows.Forms.GroupBox grpThongTin;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnCapNhat;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.ComboBox cmbTrangThai;
        private System.Windows.Forms.TextBox txtSoCa;
        private System.Windows.Forms.TextBox txtTenDP;
        private System.Windows.Forms.TextBox txtMaDP;
        private System.Windows.Forms.DataGridView dgvDiaPhuong;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaDP;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenDP;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoCa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrangThai;
    }
}