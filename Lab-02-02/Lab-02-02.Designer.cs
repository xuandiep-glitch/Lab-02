namespace Lab_02
{
    partial class Lab_02_02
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
            this.lbl_Nu = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lbl_Nam = new System.Windows.Forms.Label();
            this.lbl_Tong = new System.Windows.Forms.Label();
            this.btn_edit = new System.Windows.Forms.Button();
            this.btn_delete = new System.Windows.Forms.Button();
            this.dataGrv = new System.Windows.Forms.DataGridView();
            this.Mssv = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.hoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gioiTinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.diemTB = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.khoa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GRB_TT = new System.Windows.Forms.GroupBox();
            this.txt_DiemTB = new System.Windows.Forms.TextBox();
            this.rdo_Nu = new System.Windows.Forms.RadioButton();
            this.rdo_Nam = new System.Windows.Forms.RadioButton();
            this.txt_HoTen = new System.Windows.Forms.TextBox();
            this.txt_msv = new System.Windows.Forms.TextBox();
            this.cbb_ChuyenNganh = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txt_search = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGrv)).BeginInit();
            this.GRB_TT.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbl_Nu
            // 
            this.lbl_Nu.Location = new System.Drawing.Point(913, 292);
            this.lbl_Nu.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Nu.Name = "lbl_Nu";
            this.lbl_Nu.Size = new System.Drawing.Size(14, 19);
            this.lbl_Nu.TabIndex = 18;
            this.lbl_Nu.Text = "0";
            this.lbl_Nu.Click += new System.EventHandler(this.lbl_Nu_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(884, 292);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(21, 13);
            this.label8.TabIndex = 17;
            this.label8.Text = "Nữ";
            // 
            // lbl_Nam
            // 
            this.lbl_Nam.Location = new System.Drawing.Point(913, 279);
            this.lbl_Nam.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Nam.Name = "lbl_Nam";
            this.lbl_Nam.Size = new System.Drawing.Size(14, 19);
            this.lbl_Nam.TabIndex = 16;
            this.lbl_Nam.Text = "0";
            this.lbl_Nam.Click += new System.EventHandler(this.lbl_Nam_Click);
            // 
            // lbl_Tong
            // 
            this.lbl_Tong.AutoSize = true;
            this.lbl_Tong.Location = new System.Drawing.Point(811, 279);
            this.lbl_Tong.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Tong.Name = "lbl_Tong";
            this.lbl_Tong.Size = new System.Drawing.Size(105, 13);
            this.lbl_Tong.TabIndex = 15;
            this.lbl_Tong.Text = "Tổng Sinh Viên Nam";
            // 
            // btn_edit
            // 
            this.btn_edit.Location = new System.Drawing.Point(122, 259);
            this.btn_edit.Margin = new System.Windows.Forms.Padding(2);
            this.btn_edit.Name = "btn_edit";
            this.btn_edit.Size = new System.Drawing.Size(71, 19);
            this.btn_edit.TabIndex = 14;
            this.btn_edit.Text = "Thêm/Sửa";
            this.btn_edit.UseVisualStyleBackColor = true;
            this.btn_edit.Click += new System.EventHandler(this.btn_edit_Click);
            // 
            // btn_delete
            // 
            this.btn_delete.Location = new System.Drawing.Point(198, 258);
            this.btn_delete.Margin = new System.Windows.Forms.Padding(2);
            this.btn_delete.Name = "btn_delete";
            this.btn_delete.Size = new System.Drawing.Size(56, 19);
            this.btn_delete.TabIndex = 13;
            this.btn_delete.Text = "Xoá";
            this.btn_delete.UseVisualStyleBackColor = true;
            this.btn_delete.Click += new System.EventHandler(this.btn_delete_Click);
            // 
            // dataGrv
            // 
            this.dataGrv.ColumnHeadersHeight = 29;
            this.dataGrv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGrv.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Mssv,
            this.hoTen,
            this.gioiTinh,
            this.diemTB,
            this.khoa});
            this.dataGrv.Location = new System.Drawing.Point(315, 95);
            this.dataGrv.Margin = new System.Windows.Forms.Padding(2);
            this.dataGrv.Name = "dataGrv";
            this.dataGrv.RowHeadersWidth = 51;
            this.dataGrv.RowTemplate.Height = 24;
            this.dataGrv.Size = new System.Drawing.Size(668, 181);
            this.dataGrv.TabIndex = 12;
            this.dataGrv.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGrv_CellContentClick);
            // 
            // Mssv
            // 
            this.Mssv.HeaderText = "MSSV";
            this.Mssv.MinimumWidth = 6;
            this.Mssv.Name = "Mssv";
            this.Mssv.Width = 125;
            // 
            // hoTen
            // 
            this.hoTen.HeaderText = "Họ Tên";
            this.hoTen.MinimumWidth = 6;
            this.hoTen.Name = "hoTen";
            this.hoTen.Width = 125;
            // 
            // gioiTinh
            // 
            this.gioiTinh.HeaderText = "Giớ Tính";
            this.gioiTinh.MinimumWidth = 6;
            this.gioiTinh.Name = "gioiTinh";
            this.gioiTinh.Width = 125;
            // 
            // diemTB
            // 
            this.diemTB.HeaderText = "điểm TB";
            this.diemTB.MinimumWidth = 6;
            this.diemTB.Name = "diemTB";
            this.diemTB.Width = 125;
            // 
            // khoa
            // 
            this.khoa.HeaderText = "Khoa";
            this.khoa.MinimumWidth = 6;
            this.khoa.Name = "khoa";
            this.khoa.Width = 125;
            // 
            // GRB_TT
            // 
            this.GRB_TT.Controls.Add(this.txt_DiemTB);
            this.GRB_TT.Controls.Add(this.rdo_Nu);
            this.GRB_TT.Controls.Add(this.rdo_Nam);
            this.GRB_TT.Controls.Add(this.txt_HoTen);
            this.GRB_TT.Controls.Add(this.txt_msv);
            this.GRB_TT.Controls.Add(this.cbb_ChuyenNganh);
            this.GRB_TT.Controls.Add(this.label7);
            this.GRB_TT.Controls.Add(this.label6);
            this.GRB_TT.Controls.Add(this.label5);
            this.GRB_TT.Controls.Add(this.label4);
            this.GRB_TT.Controls.Add(this.label3);
            this.GRB_TT.Controls.Add(this.label2);
            this.GRB_TT.Location = new System.Drawing.Point(17, 88);
            this.GRB_TT.Margin = new System.Windows.Forms.Padding(2);
            this.GRB_TT.Name = "GRB_TT";
            this.GRB_TT.Padding = new System.Windows.Forms.Padding(2);
            this.GRB_TT.Size = new System.Drawing.Size(293, 166);
            this.GRB_TT.TabIndex = 11;
            this.GRB_TT.TabStop = false;
            this.GRB_TT.Text = "Thông Tin Sinh Viên";
            // 
            // txt_DiemTB
            // 
            this.txt_DiemTB.Location = new System.Drawing.Point(105, 102);
            this.txt_DiemTB.Margin = new System.Windows.Forms.Padding(2);
            this.txt_DiemTB.Name = "txt_DiemTB";
            this.txt_DiemTB.Size = new System.Drawing.Size(176, 20);
            this.txt_DiemTB.TabIndex = 11;
            this.txt_DiemTB.TextChanged += new System.EventHandler(this.txt_DiemTB_TextChanged);
            // 
            // rdo_Nu
            // 
            this.rdo_Nu.AutoSize = true;
            this.rdo_Nu.Location = new System.Drawing.Point(159, 72);
            this.rdo_Nu.Margin = new System.Windows.Forms.Padding(2);
            this.rdo_Nu.Name = "rdo_Nu";
            this.rdo_Nu.Size = new System.Drawing.Size(39, 17);
            this.rdo_Nu.TabIndex = 10;
            this.rdo_Nu.TabStop = true;
            this.rdo_Nu.Text = "Nữ";
            this.rdo_Nu.UseVisualStyleBackColor = true;
            this.rdo_Nu.CheckedChanged += new System.EventHandler(this.rdo_Nu_CheckedChanged);
            // 
            // rdo_Nam
            // 
            this.rdo_Nam.AutoSize = true;
            this.rdo_Nam.Location = new System.Drawing.Point(105, 72);
            this.rdo_Nam.Margin = new System.Windows.Forms.Padding(2);
            this.rdo_Nam.Name = "rdo_Nam";
            this.rdo_Nam.Size = new System.Drawing.Size(47, 17);
            this.rdo_Nam.TabIndex = 9;
            this.rdo_Nam.TabStop = true;
            this.rdo_Nam.Text = "Nam";
            this.rdo_Nam.UseVisualStyleBackColor = true;
            this.rdo_Nam.CheckedChanged += new System.EventHandler(this.rdo_Nam_CheckedChanged);
            // 
            // txt_HoTen
            // 
            this.txt_HoTen.Location = new System.Drawing.Point(105, 46);
            this.txt_HoTen.Margin = new System.Windows.Forms.Padding(2);
            this.txt_HoTen.Name = "txt_HoTen";
            this.txt_HoTen.Size = new System.Drawing.Size(176, 20);
            this.txt_HoTen.TabIndex = 8;
            this.txt_HoTen.TextChanged += new System.EventHandler(this.txt_HoTen_TextChanged);
            // 
            // txt_msv
            // 
            this.txt_msv.Location = new System.Drawing.Point(105, 23);
            this.txt_msv.Margin = new System.Windows.Forms.Padding(2);
            this.txt_msv.Name = "txt_msv";
            this.txt_msv.Size = new System.Drawing.Size(176, 20);
            this.txt_msv.TabIndex = 7;
            this.txt_msv.TextChanged += new System.EventHandler(this.txt_msv_TextChanged);
            // 
            // cbb_ChuyenNganh
            // 
            this.cbb_ChuyenNganh.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.cbb_ChuyenNganh.ForeColor = System.Drawing.SystemColors.InactiveBorder;
            this.cbb_ChuyenNganh.Items.AddRange(new object[] {
            "Công Nghệ Thông Tin",
            "Cơ Khí",
            "Quản trị kinh doanh",
            "Kế Toán"});
            this.cbb_ChuyenNganh.Location = new System.Drawing.Point(105, 130);
            this.cbb_ChuyenNganh.Margin = new System.Windows.Forms.Padding(2);
            this.cbb_ChuyenNganh.Name = "cbb_ChuyenNganh";
            this.cbb_ChuyenNganh.Size = new System.Drawing.Size(176, 21);
            this.cbb_ChuyenNganh.TabIndex = 6;
            this.cbb_ChuyenNganh.SelectedIndexChanged += new System.EventHandler(this.cbb_ChuyenNganh_SelectedIndexChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(19, 132);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(32, 13);
            this.label7.TabIndex = 5;
            this.label7.Text = "Khoa";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(18, 102);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(48, 13);
            this.label6.TabIndex = 4;
            this.label6.Text = "Điểm TB";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(18, 73);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(51, 13);
            this.label5.TabIndex = 3;
            this.label5.Text = "Giới Tính";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(18, 46);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(43, 13);
            this.label4.TabIndex = 2;
            this.label4.Text = "Họ Tên";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(18, 46);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(0, 13);
            this.label3.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(18, 23);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(70, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "Mã Sinh Viên";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label1.Location = new System.Drawing.Point(295, 9);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(295, 26);
            this.label1.TabIndex = 10;
            this.label1.Text = "Quản Lý Thông Tin Sinh Viên";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(504, 59);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(61, 13);
            this.label9.TabIndex = 19;
            this.label9.Text = "Search SV:";
            this.label9.Click += new System.EventHandler(this.label9_Click);
            // 
            // txt_search
            // 
            this.txt_search.Location = new System.Drawing.Point(571, 56);
            this.txt_search.Name = "txt_search";
            this.txt_search.Size = new System.Drawing.Size(264, 20);
            this.txt_search.TabIndex = 20;
            this.txt_search.TextChanged += new System.EventHandler(this.txt_search_TextChanged);
            // 
            // Lab_02_02
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(994, 319);
            this.Controls.Add(this.txt_search);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.lbl_Nu);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.lbl_Nam);
            this.Controls.Add(this.lbl_Tong);
            this.Controls.Add(this.btn_edit);
            this.Controls.Add(this.btn_delete);
            this.Controls.Add(this.dataGrv);
            this.Controls.Add(this.GRB_TT);
            this.Controls.Add(this.label1);
            this.Name = "Lab_02_02";
            this.Text = "Lab_02_02";
            this.Load += new System.EventHandler(this.Lab_02_02_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGrv)).EndInit();
            this.GRB_TT.ResumeLayout(false);
            this.GRB_TT.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_Nu;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lbl_Nam;
        private System.Windows.Forms.Label lbl_Tong;
        private System.Windows.Forms.Button btn_edit;
        private System.Windows.Forms.Button btn_delete;
        private System.Windows.Forms.DataGridView dataGrv;
        private System.Windows.Forms.DataGridViewTextBoxColumn Mssv;
        private System.Windows.Forms.DataGridViewTextBoxColumn hoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn gioiTinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn diemTB;
        private System.Windows.Forms.DataGridViewTextBoxColumn khoa;
        private System.Windows.Forms.GroupBox GRB_TT;
        private System.Windows.Forms.TextBox txt_DiemTB;
        private System.Windows.Forms.RadioButton rdo_Nu;
        private System.Windows.Forms.RadioButton rdo_Nam;
        private System.Windows.Forms.TextBox txt_HoTen;
        private System.Windows.Forms.TextBox txt_msv;
        private System.Windows.Forms.ComboBox cbb_ChuyenNganh;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txt_search;
    }
}