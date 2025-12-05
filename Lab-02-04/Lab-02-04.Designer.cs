namespace Lab_02_04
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
            this.listView1 = new System.Windows.Forms.ListView();
            this.textBox_stk = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox_ten = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.textBox_sotien = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox_dc = new System.Windows.Forms.TextBox();
            this.button_Them = new System.Windows.Forms.Button();
            this.button_xoa = new System.Windows.Forms.Button();
            this.button_thoat = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.textBox_rut_nap = new System.Windows.Forms.TextBox();
            this.button_rut = new System.Windows.Forms.Button();
            this.button_nap = new System.Windows.Forms.Button();
            this.STT = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.MaKH = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.TenKhachHang = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.DiaChi = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.SoTien = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.label7 = new System.Windows.Forms.Label();
            this.textBox_tongtien = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // listView1
            // 
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.STT,
            this.MaKH,
            this.TenKhachHang,
            this.DiaChi,
            this.SoTien});
            this.listView1.FullRowSelect = true;
            this.listView1.GridLines = true;
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(12, 274);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(776, 175);
            this.listView1.TabIndex = 0;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            this.listView1.SelectedIndexChanged += new System.EventHandler(this.listView1_SelectedIndexChanged);
            // 
            // textBox_stk
            // 
            this.textBox_stk.Location = new System.Drawing.Point(124, 83);
            this.textBox_stk.Name = "textBox_stk";
            this.textBox_stk.Size = new System.Drawing.Size(332, 20);
            this.textBox_stk.TabIndex = 1;
            this.textBox_stk.TextChanged += new System.EventHandler(this.textBox_stk_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(83, 86);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(31, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "STK:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(29, 125);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(89, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Ten Khach Hang";
            // 
            // textBox_ten
            // 
            this.textBox_ten.Location = new System.Drawing.Point(124, 122);
            this.textBox_ten.Name = "textBox_ten";
            this.textBox_ten.Size = new System.Drawing.Size(332, 20);
            this.textBox_ten.TabIndex = 3;
            this.textBox_ten.TextChanged += new System.EventHandler(this.textBox_ten_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(34, 209);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(84, 13);
            this.label3.TabIndex = 8;
            this.label3.Text = "So tien trong TK";
            // 
            // textBox_sotien
            // 
            this.textBox_sotien.Location = new System.Drawing.Point(124, 206);
            this.textBox_sotien.Name = "textBox_sotien";
            this.textBox_sotien.Size = new System.Drawing.Size(332, 20);
            this.textBox_sotien.TabIndex = 7;
            this.textBox_sotien.TextChanged += new System.EventHandler(this.textBox_sotien_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(77, 170);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(41, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "Dia Chi";
            // 
            // textBox_dc
            // 
            this.textBox_dc.Location = new System.Drawing.Point(124, 167);
            this.textBox_dc.Name = "textBox_dc";
            this.textBox_dc.Size = new System.Drawing.Size(332, 20);
            this.textBox_dc.TabIndex = 5;
            this.textBox_dc.TextChanged += new System.EventHandler(this.textBox_dc_TextChanged);
            // 
            // button_Them
            // 
            this.button_Them.Location = new System.Drawing.Point(234, 245);
            this.button_Them.Name = "button_Them";
            this.button_Them.Size = new System.Drawing.Size(101, 23);
            this.button_Them.TabIndex = 9;
            this.button_Them.Text = "Them/Cap Nhat";
            this.button_Them.UseVisualStyleBackColor = true;
            this.button_Them.Click += new System.EventHandler(this.button_Them_Click);
            // 
            // button_xoa
            // 
            this.button_xoa.Location = new System.Drawing.Point(413, 245);
            this.button_xoa.Name = "button_xoa";
            this.button_xoa.Size = new System.Drawing.Size(75, 23);
            this.button_xoa.TabIndex = 10;
            this.button_xoa.Text = "Xoa";
            this.button_xoa.UseVisualStyleBackColor = true;
            this.button_xoa.Click += new System.EventHandler(this.button_xoa_Click);
            // 
            // button_thoat
            // 
            this.button_thoat.Location = new System.Drawing.Point(563, 245);
            this.button_thoat.Name = "button_thoat";
            this.button_thoat.Size = new System.Drawing.Size(75, 23);
            this.button_thoat.TabIndex = 11;
            this.button_thoat.Text = "Thoat";
            this.button_thoat.UseVisualStyleBackColor = true;
            this.button_thoat.Click += new System.EventHandler(this.button_thoat_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(230, 20);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(292, 24);
            this.label5.TabIndex = 12;
            this.label5.Text = "Quan Ly Thong Tin Tai Khoan";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(522, 86);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(78, 13);
            this.label6.TabIndex = 14;
            this.label6.Text = "So tien rut/nap";
            // 
            // textBox_rut_nap
            // 
            this.textBox_rut_nap.Location = new System.Drawing.Point(606, 83);
            this.textBox_rut_nap.Name = "textBox_rut_nap";
            this.textBox_rut_nap.Size = new System.Drawing.Size(138, 20);
            this.textBox_rut_nap.TabIndex = 13;
            this.textBox_rut_nap.TextChanged += new System.EventHandler(this.textBox5_TextChanged);
            // 
            // button_rut
            // 
            this.button_rut.Location = new System.Drawing.Point(563, 137);
            this.button_rut.Name = "button_rut";
            this.button_rut.Size = new System.Drawing.Size(75, 23);
            this.button_rut.TabIndex = 15;
            this.button_rut.Text = "Rut";
            this.button_rut.UseVisualStyleBackColor = true;
            this.button_rut.Click += new System.EventHandler(this.button_rut_Click);
            // 
            // button_nap
            // 
            this.button_nap.Location = new System.Drawing.Point(669, 137);
            this.button_nap.Name = "button_nap";
            this.button_nap.Size = new System.Drawing.Size(75, 23);
            this.button_nap.TabIndex = 16;
            this.button_nap.Text = "Nap";
            this.button_nap.UseVisualStyleBackColor = true;
            this.button_nap.Click += new System.EventHandler(this.button_nap_Click);
            // 
            // STT
            // 
            this.STT.Text = "STT";
            // 
            // MaKH
            // 
            this.MaKH.Text = "MaKH";
            // 
            // TenKhachHang
            // 
            this.TenKhachHang.Text = "TenKhachHang";
            this.TenKhachHang.Width = 200;
            // 
            // DiaChi
            // 
            this.DiaChi.Text = "DiaChi";
            this.DiaChi.Width = 300;
            // 
            // SoTien
            // 
            this.SoTien.Text = "SoTien";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(508, 473);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(56, 13);
            this.label7.TabIndex = 18;
            this.label7.Text = "Tong Tien";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // textBox_tongtien
            // 
            this.textBox_tongtien.Location = new System.Drawing.Point(592, 470);
            this.textBox_tongtien.Name = "textBox_tongtien";
            this.textBox_tongtien.Size = new System.Drawing.Size(138, 20);
            this.textBox_tongtien.TabIndex = 17;
            this.textBox_tongtien.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(800, 502);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.textBox_tongtien);
            this.Controls.Add(this.button_nap);
            this.Controls.Add(this.button_rut);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.textBox_rut_nap);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.button_thoat);
            this.Controls.Add(this.button_xoa);
            this.Controls.Add(this.button_Them);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.textBox_sotien);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.textBox_dc);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBox_ten);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBox_stk);
            this.Controls.Add(this.listView1);
            this.Name = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.TextBox textBox_stk;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox_ten;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBox_sotien;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBox_dc;
        private System.Windows.Forms.Button button_Them;
        private System.Windows.Forms.Button button_xoa;
        private System.Windows.Forms.Button button_thoat;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox textBox_rut_nap;
        private System.Windows.Forms.Button button_rut;
        private System.Windows.Forms.Button button_nap;
        private System.Windows.Forms.ColumnHeader STT;
        private System.Windows.Forms.ColumnHeader MaKH;
        private System.Windows.Forms.ColumnHeader TenKhachHang;
        private System.Windows.Forms.ColumnHeader DiaChi;
        private System.Windows.Forms.ColumnHeader SoTien;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox textBox_tongtien;
    }
}

