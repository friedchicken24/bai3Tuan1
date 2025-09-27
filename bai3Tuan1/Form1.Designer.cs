namespace bai3Tuan1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            txtNhapSo = new TextBox();
            cboso = new ComboBox();
            lstUocSo = new ListBox();
            btnCapNhat = new Button();
            btnTong = new Button();
            btnSoChan = new Button();
            btnSoNguyenTo = new Button();
            btnThoat = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
          
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cboso);
            groupBox1.Controls.Add(txtNhapSo);
            groupBox1.Controls.Add(btnCapNhat);
            groupBox1.Location = new Point(12, 15);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(390, 189);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Nhập số";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lstUocSo);
            groupBox2.Location = new Point(408, 16);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(380, 188);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách các ước số";
            // 
            // txtNhapSo
            // 
            txtNhapSo.Location = new Point(31, 45);
            txtNhapSo.Name = "txtNhapSo";
            txtNhapSo.Size = new Size(125, 27);
            txtNhapSo.TabIndex = 2;
            // 
            // cboso
            // 
            cboso.FormattingEnabled = true;
            cboso.Location = new Point(31, 117);
            cboso.Name = "cboSo";
            cboso.Size = new Size(304, 28);
            cboso.TabIndex = 3;
            // 
            // lstUocSo
            // 
            lstUocSo.FormattingEnabled = true;
            lstUocSo.Location = new Point(30, 26);
            lstUocSo.Name = "lstUocSo";
            lstUocSo.Size = new Size(323, 144);
            lstUocSo.TabIndex = 4;
            // 
            // btnCapNhat
            // 
            btnCapNhat.Location = new Point(252, 45);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(94, 29);
            btnCapNhat.TabIndex = 5;
            btnCapNhat.Text = "Cập nhật";
            btnCapNhat.UseVisualStyleBackColor = true;
            // 
            // btnTong
            // 
            btnTong.Location = new Point(450, 210);
            btnTong.Name = "btnTong";
            btnTong.Size = new Size(311, 66);
            btnTong.TabIndex = 6;
            btnTong.Text = "Tổng các ước số";
            btnTong.UseVisualStyleBackColor = true;
            
            // 
            // btnSoChan
            // 
            btnSoChan.Location = new Point(450, 282);
            btnSoChan.Name = "btnSoChan";
            btnSoChan.Size = new Size(311, 60);
            btnSoChan.TabIndex = 7;
            btnSoChan.Text = "Số lượng các ước số chẵn";
            btnSoChan.UseVisualStyleBackColor = true;
            // 
            // btnSoNguyenTo
            // 
            btnSoNguyenTo.Location = new Point(450, 348);
            btnSoNguyenTo.Name = "btnSoNguyenTo";
            btnSoNguyenTo.Size = new Size(311, 64);
            btnSoNguyenTo.TabIndex = 8;
            btnSoNguyenTo.Text = "Số lượng các ước số ngyên tố";
            btnSoNguyenTo.UseVisualStyleBackColor = true;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(253, 348);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(149, 64);
            btnThoat.TabIndex = 9;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            // 
          
        }

       
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private TextBox txtNhapSo;
        private ComboBox cboso;
        private Button btnCapNhat;
        private ListBox lstUocSo;
        private Button btnTong;
        private Button btnSoChan;
        private Button btnSoNguyenTo;
        private Button btnThoat;
    }
}
