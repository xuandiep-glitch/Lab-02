using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab_02
{
    public partial class Lab_02_02 : Form
    {
        public Lab_02_02()
        {
            InitializeComponent();
        }

        private void InputSampleData()
        {
            // Xóa sạch dữ liệu cũ nếu có
            dataGrv.Rows.Clear();

            // Thêm dữ liệu mẫu: MSSV, Họ Tên, Giới Tính, Điểm TB, Khoa
            dataGrv.Rows.Add("221001", "Nguyễn Văn An", "Nam", "8.5", "Công Nghệ Thông Tin");
            dataGrv.Rows.Add("221002", "Trần Thị Bích", "Nữ", "7.0", "Ngôn Ngữ Anh");
            dataGrv.Rows.Add("221003", "Lê Hoàng Cường", "Nam", "6.5", "Quản Trị Kinh Doanh");
            dataGrv.Rows.Add("221004", "Phạm Thị Dung", "Nữ", "9.0", "Công Nghệ Thông Tin");
            dataGrv.Rows.Add("221005", "Võ Văn Em", "Nam", "5.5", "Quản Trị Kinh Doanh");

            UpdateStudentCount(); // Cập nhật số lượng ngay
        }

        private int GetSelectedRow(string studentID)
        {
            for (int i = 0; i < dataGrv.Rows.Count; i++)
            {
                if (dataGrv.Rows[i].Cells[0].Value != null &&
                    dataGrv.Rows[i].Cells[0].Value.ToString() == studentID)
                {
                    return i;
                }
            }
            return -1; // Không tìm thấy
        }

        private void UpdateStudentCount()
        {
            int nam = 0, nu = 0;
            foreach (DataGridViewRow row in dataGrv.Rows)
            {
                if (row.Cells[2].Value != null) // Cột Giới Tính (Index = 2)
                {
                    if (row.Cells[2].Value.ToString() == "Nam") nam++;
                    else if (row.Cells[2].Value.ToString() == "Nữ") nu++;
                }
            }
            lbl_Nam.Text = nam.ToString();
            lbl_Nu.Text = nu.ToString();
        }

        private void ResetForm()
        {
            txt_msv.Text = "";
            txt_HoTen.Text = "";
            txt_DiemTB.Text = "";
            rdo_Nam.Checked = true;
            cbb_ChuyenNganh.SelectedIndex = 0;
            txt_msv.Focus();
        }

        private void InsertUpdate(int selectedRow, string mssv, string hoten, string gioitinh, float diemtb, string khoa)
        {
            dataGrv.Rows[selectedRow].Cells[0].Value = mssv;
            dataGrv.Rows[selectedRow].Cells[1].Value = hoten;
            dataGrv.Rows[selectedRow].Cells[2].Value = gioitinh;
            dataGrv.Rows[selectedRow].Cells[3].Value = diemtb;
            dataGrv.Rows[selectedRow].Cells[4].Value = khoa;
        }
        private void Lab_02_02_Load(object sender, EventArgs e)
        {
            cbb_ChuyenNganh.Items.Add("Công Nghệ Thông Tin");
            cbb_ChuyenNganh.Items.Add("Ngôn Ngữ Anh");
            cbb_ChuyenNganh.Items.Add("Quản Trị Kinh Doanh");
            cbb_ChuyenNganh.SelectedIndex = 0;
            InputSampleData();
        }


        private void txt_msv_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_HoTen_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGrv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dataGrv.Rows[e.RowIndex].Cells[0].Value != null)
            {
                DataGridViewRow row = dataGrv.Rows[e.RowIndex];

                txt_msv.Text = row.Cells[0].Value.ToString();
                txt_HoTen.Text = row.Cells[1].Value.ToString();

                string gioitinh = row.Cells[2].Value.ToString();
                if (gioitinh == "Nam") rdo_Nam.Checked = true;
                else rdo_Nu.Checked = true;

                txt_DiemTB.Text = row.Cells[3].Value.ToString();
                cbb_ChuyenNganh.Text = row.Cells[4].Value.ToString();
            }
        }

        private void rdo_Nam_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rdo_Nu_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void txt_DiemTB_TextChanged(object sender, EventArgs e)
        {

        }

        private void cbb_ChuyenNganh_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btn_edit_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Kiểm tra dữ liệu đầu vào
                if (txt_msv.Text == "" || txt_HoTen.Text == "" || txt_DiemTB.Text == "")
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo");
                    return;
                }

                if (!float.TryParse(txt_DiemTB.Text, out float diemTB))
                {
                    MessageBox.Show("Điểm trung bình phải là số!", "Thông báo");
                    return;
                }

                // 2. Lấy thông tin từ form
                string mssv = txt_msv.Text;
                string hoten = txt_HoTen.Text;
                string gioitinh = rdo_Nam.Checked ? "Nam" : "Nữ";
                string khoa = cbb_ChuyenNganh.Text;

                // 3. Kiểm tra xem MSSV đã tồn tại chưa
                int selectedRow = GetSelectedRow(mssv);

                if (selectedRow == -1) // Chưa có -> THÊM MỚI
                {
                    selectedRow = dataGrv.Rows.Add();
                    InsertUpdate(selectedRow, mssv, hoten, gioitinh, diemTB, khoa);
                    MessageBox.Show("Thêm mới sinh viên thành công!", "Thông báo");
                }
                else // Đã có -> CẬP NHẬT (SỬA)
                {
                    InsertUpdate(selectedRow, mssv, hoten, gioitinh, diemTB, khoa);
                    MessageBox.Show("Cập nhật thông tin sinh viên thành công!", "Thông báo");
                }

                // 4. Cập nhật lại thống kê và xóa form
                UpdateStudentCount();
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            try
            {
                int selectedRow = GetSelectedRow(txt_msv.Text);
                if (selectedRow == -1)
                {
                    MessageBox.Show("Không tìm thấy sinh viên có mã " + txt_msv.Text + " để xóa!", "Thông báo");
                    return;
                }

                DialogResult dr = MessageBox.Show("Bạn có chắc muốn xóa sinh viên này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    dataGrv.Rows.RemoveAt(selectedRow);
                    MessageBox.Show("Xóa sinh viên thành công!", "Thông báo");
                    UpdateStudentCount();
                    ResetForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void lbl_Nam_Click(object sender, EventArgs e)
        {

        }

        private void lbl_Nu_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txt_search_TextChanged(object sender, EventArgs e)
        {
            string keyword = txt_search.Text.ToLower().Trim();

            foreach (DataGridViewRow row in dataGrv.Rows)
            {
                if (!row.IsNewRow && row.Cells[1].Value != null)
                {
                    // Tìm theo Tên (Cột 1)
                    string hoten = row.Cells[1].Value.ToString().ToLower();

                    if (hoten.Contains(keyword))
                    {
                        row.Visible = true;
                    }
                    else
                    {
                        row.Visible = false;
                    }
                }
            }
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }
    }
}
