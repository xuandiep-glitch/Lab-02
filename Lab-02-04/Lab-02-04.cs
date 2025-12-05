using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Lab_02_04
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Cài đặt hiển thị cho ListView
            listView1.View = View.Details;  // Hiển thị dạng bảng
            listView1.GridLines = true;     // Hiện đường kẻ
            listView1.FullRowSelect = true; // Chọn cả dòng

            // Tạo các cột (Nếu chưa có bên Design)
            if (listView1.Columns.Count == 0)
            {
                listView1.Columns.Add("STT", 50);
                listView1.Columns.Add("Mã TK", 100);
                listView1.Columns.Add("Tên Khách Hàng", 150);
                listView1.Columns.Add("Địa chỉ", 200);
                listView1.Columns.Add("Số tiền", 120);
            }

            // Gọi hàm tạo dữ liệu mẫu ngay khi mở form
            TaoDuLieuMau();
            CapNhatTongTien();
        }

        private void CapNhatTongTien()
        {
            double tongTien = 0;
            // Duyệt qua từng dòng trong ListView
            foreach (ListViewItem item in listView1.Items)
            {
                // Cột số tiền là cột index 4
                double tienCuaMotNguoi;
                if (double.TryParse(item.SubItems[4].Text, out tienCuaMotNguoi))
                {
                    tongTien += tienCuaMotNguoi;
                }
            }
            // Hiển thị ra TextBox Tổng Tiền (định dạng số có dấu phẩy)
            textBox_tongtien.Text = tongTien.ToString("#,##0");
        }
        private void TaoDuLieuMau()
        {
            string[,] data = new string[,]
            {
                { "112233", "Nguyễn Văn An", "123 Lê Lợi, Q1, TP.HCM", "5000000" },
                { "223344", "Trần Thị Bích", "456 Nguyễn Trãi, Hà Nội", "12500000" },
                { "334455", "Lê Hoàng Nam", "789 Đường 3/2, Cần Thơ", "200000" },
                { "445566", "Phạm Minh Tuấn", "12 Hùng Vương, Đà Nẵng", "7800000" },
                { "556677", "Võ Thị Sáu", "34 Điện Biên Phủ, Vũng Tàu", "1000000" },
                { "667788", "Đặng Văn Lâm", "56 Hai Bà Trưng, Huế", "34000000" },
                { "778899", "Bùi Tiến Dũng", "90 Trần Phú, Nha Trang", "450000" }
            };

            for (int i = 0; i < 7; i++)
            {
                ListViewItem item = new ListViewItem((i + 1).ToString());
                item.SubItems.Add(data[i, 0]);
                item.SubItems.Add(data[i, 1]);
                item.SubItems.Add(data[i, 2]);
                item.SubItems.Add(data[i, 3]);
                listView1.Items.Add(item);
            }
        }

        private int TimKiemTK(string stk)
        {
            for (int i = 0; i < listView1.Items.Count; i++)
            {
                if (listView1.Items[i].SubItems[1].Text == stk) // Cột 1 là Mã TK
                {
                    return i;
                }
            }
            return -1;
        }

        private bool KiemTraNhapLieu()
        {
            if (string.IsNullOrWhiteSpace(textBox_stk.Text) ||
                string.IsNullOrWhiteSpace(textBox_ten.Text) ||
                string.IsNullOrWhiteSpace(textBox_sotien.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin (STK, Tên, Số tiền)!");
                return false;
            }
            return true;
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox_stk_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox_ten_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox_dc_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox_sotien_TextChanged(object sender, EventArgs e)
        {

        }

        private void button_rut_Click(object sender, EventArgs e)
        {
            int index = TimKiemTK(textBox_stk.Text);
            if (index == -1)
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần rút tiền!");
                return;
            }

            double tienRut, tienHienCo;
            // Kiểm tra số tiền nhập vào có hợp lệ không
            if (double.TryParse(textBox_rut_nap.Text, out tienRut) && double.TryParse(listView1.Items[index].SubItems[4].Text, out tienHienCo))
            {
                if (tienHienCo >= tienRut)
                {
                    // 1. Xử lý trừ tiền
                    tienHienCo -= tienRut;

                    // 2. Cập nhật dòng đó trong ListView ngay
                    listView1.Items[index].SubItems[4].Text = tienHienCo.ToString();
                    textBox_sotien.Text = tienHienCo.ToString();

                    // 3. QUAN TRỌNG: Gọi hàm tính tổng NGAY LÚC NÀY
                    CapNhatTongTien();

                    // 4. Cuối cùng mới hiện thông báo
                    MessageBox.Show("Rút tiền thành công!");
                }
                else
                {
                    MessageBox.Show("Số dư không đủ để rút!");
                }
            }
            else
            {
                MessageBox.Show("Số tiền rút không hợp lệ!");
            }
        }

        private void button_nap_Click(object sender, EventArgs e)
        {
            int index = TimKiemTK(textBox_stk.Text);
            if (index == -1)
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần nạp tiền!");
                return;
            }

            double tienNap, tienHienCo;
            if (double.TryParse(textBox_rut_nap.Text, out tienNap) && double.TryParse(listView1.Items[index].SubItems[4].Text, out tienHienCo))
            {
                // 1. Xử lý cộng tiền
                tienHienCo += tienNap;

                // 2. Cập nhật dòng đó trong ListView ngay
                listView1.Items[index].SubItems[4].Text = tienHienCo.ToString();
                textBox_sotien.Text = tienHienCo.ToString();

                // 3. QUAN TRỌNG: Gọi hàm tính tổng NGAY LÚC NÀY
                CapNhatTongTien();

                // 4. Cuối cùng mới hiện thông báo
                MessageBox.Show("Nạp tiền thành công!");
            }
            else
            {
                MessageBox.Show("Số tiền nạp không hợp lệ!");
            }
        }

        private void button_Them_Click(object sender, EventArgs e)
        {
            if (!KiemTraNhapLieu()) return;

            string stk = textBox_stk.Text;
            int index = TimKiemTK(stk);

            if (index == -1) // Chưa có -> Thêm mới
            {
                ListViewItem item = new ListViewItem((listView1.Items.Count + 1).ToString());
                item.SubItems.Add(textBox_stk.Text);
                item.SubItems.Add(textBox_ten.Text);
                item.SubItems.Add(textBox_dc.Text);
                item.SubItems.Add(textBox_sotien.Text);

                listView1.Items.Add(item);
                MessageBox.Show("Thêm mới thành công!");
            }
            else // Đã có -> Cập nhật
            {
                listView1.Items[index].SubItems[2].Text = textBox_ten.Text;
                listView1.Items[index].SubItems[3].Text = textBox_dc.Text;
                listView1.Items[index].SubItems[4].Text = textBox_sotien.Text;
                MessageBox.Show("Cập nhật thông tin thành công!");
            }

            // Xóa trắng các ô nhập
            textBox_stk.Clear(); textBox_ten.Clear(); textBox_dc.Clear(); textBox_sotien.Clear();
        }

        private void button_xoa_Click(object sender, EventArgs e)
        {
            int index = TimKiemTK(textBox_stk.Text);
            if (index != -1)
            {
                DialogResult hoi = MessageBox.Show("Bạn muốn xóa tài khoản này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (hoi == DialogResult.Yes)
                {
                    listView1.Items.RemoveAt(index);
                    MessageBox.Show("Đã xóa tài khoản!");

                    // Cập nhật lại số thứ tự (STT) cho đẹp
                    for (int i = 0; i < listView1.Items.Count; i++)
                    {
                        listView1.Items[i].Text = (i + 1).ToString();
                    }
                }
            }
            else
            {
                MessageBox.Show("Không tìm thấy số tài khoản để xóa!");
            }
        }

        private void button_thoat_Click(object sender, EventArgs e)
        {
            DialogResult hoi = MessageBox.Show("Bạn có chắc muốn thoát?", "Thông báo", MessageBoxButtons.YesNo);
            if (hoi == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                ListViewItem item = listView1.SelectedItems[0];
                textBox_stk.Text = item.SubItems[1].Text;
                textBox_ten.Text = item.SubItems[2].Text;
                textBox_dc.Text = item.SubItems[3].Text;
                textBox_sotien.Text = item.SubItems[4].Text;
            }
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
