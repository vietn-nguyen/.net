namespace NguyenQuocViet_A1
{
    partial class FrmSinhVien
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
            this.lblTtsv = new System.Windows.Forms.Label();
            this.lbMsv = new System.Windows.Forms.Label();
            this.lbHoten = new System.Windows.Forms.Label();
            this.lbNgaysinh = new System.Windows.Forms.Label();
            this.lbMalop = new System.Windows.Forms.Label();
            this.grbGioitinh = new System.Windows.Forms.GroupBox();
            this.optKhac = new System.Windows.Forms.RadioButton();
            this.optNu = new System.Windows.Forms.RadioButton();
            this.optNam = new System.Windows.Forms.RadioButton();
            this.btnTaoMoi = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.txtMSV = new System.Windows.Forms.TextBox();
            this.txtHoten = new System.Windows.Forms.TextBox();
            this.dateNgaysinh = new System.Windows.Forms.DateTimePicker();
            this.cboMaLop = new System.Windows.Forms.ComboBox();
            this.dataSV = new System.Windows.Forms.DataGridView();
            this.lbNoisinh = new System.Windows.Forms.Label();
            this.txtNoisinh = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.numHocBong = new System.Windows.Forms.NumericUpDown();
            this.grbGioitinh.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataSV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numHocBong)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTtsv
            // 
            this.lblTtsv.AutoSize = true;
            this.lblTtsv.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTtsv.Location = new System.Drawing.Point(472, 79);
            this.lblTtsv.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTtsv.Name = "lblTtsv";
            this.lblTtsv.Size = new System.Drawing.Size(501, 51);
            this.lblTtsv.TabIndex = 0;
            this.lblTtsv.Text = "THONG TIN SINH VIEN";
            // 
            // lbMsv
            // 
            this.lbMsv.AutoSize = true;
            this.lbMsv.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbMsv.Location = new System.Drawing.Point(78, 206);
            this.lbMsv.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbMsv.Name = "lbMsv";
            this.lbMsv.Size = new System.Drawing.Size(122, 37);
            this.lbMsv.TabIndex = 1;
            this.lbMsv.Text = "Ma SV:";
            // 
            // lbHoten
            // 
            this.lbHoten.AutoSize = true;
            this.lbHoten.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbHoten.Location = new System.Drawing.Point(78, 290);
            this.lbHoten.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbHoten.Name = "lbHoten";
            this.lbHoten.Size = new System.Drawing.Size(131, 37);
            this.lbHoten.TabIndex = 2;
            this.lbHoten.Text = "Ho Ten:";
            // 
            // lbNgaysinh
            // 
            this.lbNgaysinh.AutoSize = true;
            this.lbNgaysinh.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbNgaysinh.Location = new System.Drawing.Point(78, 375);
            this.lbNgaysinh.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbNgaysinh.Name = "lbNgaysinh";
            this.lbNgaysinh.Size = new System.Drawing.Size(169, 37);
            this.lbNgaysinh.TabIndex = 3;
            this.lbNgaysinh.Text = "Ngay sinh:";
            // 
            // lbMalop
            // 
            this.lbMalop.AutoSize = true;
            this.lbMalop.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbMalop.Location = new System.Drawing.Point(78, 523);
            this.lbMalop.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbMalop.Name = "lbMalop";
            this.lbMalop.Size = new System.Drawing.Size(133, 37);
            this.lbMalop.TabIndex = 5;
            this.lbMalop.Text = "Ma Lop:";
            // 
            // grbGioitinh
            // 
            this.grbGioitinh.Controls.Add(this.optKhac);
            this.grbGioitinh.Controls.Add(this.optNu);
            this.grbGioitinh.Controls.Add(this.optNam);
            this.grbGioitinh.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grbGioitinh.Location = new System.Drawing.Point(902, 206);
            this.grbGioitinh.Margin = new System.Windows.Forms.Padding(4);
            this.grbGioitinh.Name = "grbGioitinh";
            this.grbGioitinh.Padding = new System.Windows.Forms.Padding(4);
            this.grbGioitinh.Size = new System.Drawing.Size(200, 208);
            this.grbGioitinh.TabIndex = 8;
            this.grbGioitinh.TabStop = false;
            this.grbGioitinh.Text = "Gioi tinh:";
            // 
            // optKhac
            // 
            this.optKhac.AutoSize = true;
            this.optKhac.Location = new System.Drawing.Point(26, 144);
            this.optKhac.Margin = new System.Windows.Forms.Padding(4);
            this.optKhac.Name = "optKhac";
            this.optKhac.Size = new System.Drawing.Size(121, 41);
            this.optKhac.TabIndex = 9;
            this.optKhac.TabStop = true;
            this.optKhac.Text = "Khac";
            this.optKhac.UseVisualStyleBackColor = true;
            // 
            // optNu
            // 
            this.optNu.AutoSize = true;
            this.optNu.Location = new System.Drawing.Point(26, 90);
            this.optNu.Margin = new System.Windows.Forms.Padding(4);
            this.optNu.Name = "optNu";
            this.optNu.Size = new System.Drawing.Size(90, 41);
            this.optNu.TabIndex = 8;
            this.optNu.TabStop = true;
            this.optNu.Text = "Nu";
            this.optNu.UseVisualStyleBackColor = true;
            // 
            // optNam
            // 
            this.optNam.AutoSize = true;
            this.optNam.Location = new System.Drawing.Point(26, 42);
            this.optNam.Margin = new System.Windows.Forms.Padding(4);
            this.optNam.Name = "optNam";
            this.optNam.Size = new System.Drawing.Size(117, 41);
            this.optNam.TabIndex = 7;
            this.optNam.TabStop = true;
            this.optNam.Text = "Nam";
            this.optNam.UseVisualStyleBackColor = true;
            // 
            // btnTaoMoi
            // 
            this.btnTaoMoi.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTaoMoi.Location = new System.Drawing.Point(1138, 206);
            this.btnTaoMoi.Margin = new System.Windows.Forms.Padding(4);
            this.btnTaoMoi.Name = "btnTaoMoi";
            this.btnTaoMoi.Size = new System.Drawing.Size(228, 60);
            this.btnTaoMoi.TabIndex = 10;
            this.btnTaoMoi.Text = "Tao Moi";
            this.btnTaoMoi.UseVisualStyleBackColor = true;
            this.btnTaoMoi.Click += new System.EventHandler(this.btnTaoMoi_Click);
            // 
            // btnLuu
            // 
            this.btnLuu.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLuu.Location = new System.Drawing.Point(1138, 288);
            this.btnLuu.Margin = new System.Windows.Forms.Padding(4);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(228, 60);
            this.btnLuu.TabIndex = 11;
            this.btnLuu.Text = "Luu";
            this.btnLuu.UseVisualStyleBackColor = true;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnSua
            // 
            this.btnSua.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSua.Location = new System.Drawing.Point(1138, 371);
            this.btnSua.Margin = new System.Windows.Forms.Padding(4);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(228, 60);
            this.btnSua.TabIndex = 12;
            this.btnSua.Text = "Sua";
            this.btnSua.UseVisualStyleBackColor = true;
            // 
            // btnXoa
            // 
            this.btnXoa.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoa.Location = new System.Drawing.Point(1138, 454);
            this.btnXoa.Margin = new System.Windows.Forms.Padding(4);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(228, 60);
            this.btnXoa.TabIndex = 13;
            this.btnXoa.Text = "Xoa";
            this.btnXoa.UseVisualStyleBackColor = true;
            // 
            // btnThoat
            // 
            this.btnThoat.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThoat.Location = new System.Drawing.Point(1138, 540);
            this.btnThoat.Margin = new System.Windows.Forms.Padding(4);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(228, 60);
            this.btnThoat.TabIndex = 14;
            this.btnThoat.Text = "Thoat";
            this.btnThoat.UseVisualStyleBackColor = true;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // txtMSV
            // 
            this.txtMSV.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMSV.Location = new System.Drawing.Point(256, 204);
            this.txtMSV.Margin = new System.Windows.Forms.Padding(4);
            this.txtMSV.Name = "txtMSV";
            this.txtMSV.Size = new System.Drawing.Size(592, 44);
            this.txtMSV.TabIndex = 0;
            // 
            // txtHoten
            // 
            this.txtHoten.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtHoten.Location = new System.Drawing.Point(256, 288);
            this.txtHoten.Margin = new System.Windows.Forms.Padding(4);
            this.txtHoten.Name = "txtHoten";
            this.txtHoten.Size = new System.Drawing.Size(592, 44);
            this.txtHoten.TabIndex = 1;
            // 
            // dateNgaysinh
            // 
            this.dateNgaysinh.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateNgaysinh.Location = new System.Drawing.Point(256, 369);
            this.dateNgaysinh.Margin = new System.Windows.Forms.Padding(4);
            this.dateNgaysinh.Name = "dateNgaysinh";
            this.dateNgaysinh.Size = new System.Drawing.Size(592, 44);
            this.dateNgaysinh.TabIndex = 2;
            // 
            // cboMaLop
            // 
            this.cboMaLop.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboMaLop.FormattingEnabled = true;
            this.cboMaLop.Location = new System.Drawing.Point(256, 519);
            this.cboMaLop.Margin = new System.Windows.Forms.Padding(4);
            this.cboMaLop.Name = "cboMaLop";
            this.cboMaLop.Size = new System.Drawing.Size(592, 45);
            this.cboMaLop.TabIndex = 4;
            // 
            // dataSV
            // 
            this.dataSV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataSV.Location = new System.Drawing.Point(85, 778);
            this.dataSV.Name = "dataSV";
            this.dataSV.RowHeadersWidth = 82;
            this.dataSV.RowTemplate.Height = 33;
            this.dataSV.Size = new System.Drawing.Size(1054, 396);
            this.dataSV.TabIndex = 15;
            // 
            // lbNoisinh
            // 
            this.lbNoisinh.AutoSize = true;
            this.lbNoisinh.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbNoisinh.Location = new System.Drawing.Point(78, 450);
            this.lbNoisinh.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbNoisinh.Name = "lbNoisinh";
            this.lbNoisinh.Size = new System.Drawing.Size(143, 37);
            this.lbNoisinh.TabIndex = 4;
            this.lbNoisinh.Text = "Noi sinh:";
            // 
            // txtNoisinh
            // 
            this.txtNoisinh.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNoisinh.Location = new System.Drawing.Point(256, 446);
            this.txtNoisinh.Margin = new System.Windows.Forms.Padding(4);
            this.txtNoisinh.Name = "txtNoisinh";
            this.txtNoisinh.Size = new System.Drawing.Size(592, 44);
            this.txtNoisinh.TabIndex = 3;
            this.txtNoisinh.TextChanged += new System.EventHandler(this.txtNoisinh_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(78, 599);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(164, 37);
            this.label1.TabIndex = 16;
            this.label1.Text = "Hoc bong:";
            // 
            // numHocBong
            // 
            this.numHocBong.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.numHocBong.Location = new System.Drawing.Point(256, 597);
            this.numHocBong.Name = "numHocBong";
            this.numHocBong.Size = new System.Drawing.Size(592, 44);
            this.numHocBong.TabIndex = 17;
            // 
            // FrmSinhVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1444, 1211);
            this.Controls.Add(this.numHocBong);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataSV);
            this.Controls.Add(this.cboMaLop);
            this.Controls.Add(this.txtNoisinh);
            this.Controls.Add(this.dateNgaysinh);
            this.Controls.Add(this.txtHoten);
            this.Controls.Add(this.txtMSV);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnTaoMoi);
            this.Controls.Add(this.grbGioitinh);
            this.Controls.Add(this.lbMalop);
            this.Controls.Add(this.lbNoisinh);
            this.Controls.Add(this.lbNgaysinh);
            this.Controls.Add(this.lbHoten);
            this.Controls.Add(this.lbMsv);
            this.Controls.Add(this.lblTtsv);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FrmSinhVien";
            this.Text = "FrmSinhVien";
            this.grbGioitinh.ResumeLayout(false);
            this.grbGioitinh.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataSV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numHocBong)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTtsv;
        private System.Windows.Forms.Label lbMsv;
        private System.Windows.Forms.Label lbHoten;
        private System.Windows.Forms.Label lbNgaysinh;
        private System.Windows.Forms.Label lbMalop;
        private System.Windows.Forms.GroupBox grbGioitinh;
        private System.Windows.Forms.RadioButton optKhac;
        private System.Windows.Forms.RadioButton optNu;
        private System.Windows.Forms.RadioButton optNam;
        private System.Windows.Forms.Button btnTaoMoi;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.TextBox txtMSV;
        private System.Windows.Forms.TextBox txtHoten;
        private System.Windows.Forms.DateTimePicker dateNgaysinh;
        private System.Windows.Forms.ComboBox cboMaLop;
        private System.Windows.Forms.DataGridView dataSV;
        private System.Windows.Forms.Label lbNoisinh;
        private System.Windows.Forms.TextBox txtNoisinh;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown numHocBong;
    }
}