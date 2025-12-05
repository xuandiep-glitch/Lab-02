using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab_03_03
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button16_Click(object sender, EventArgs e)
        {

        }

        private void btn_chon_Click(object sender, EventArgs e)
        {

        }

        private void btn_huy_Click(object sender, EventArgs e)
        {

        }

        private void btn_KT_Click(object sender, EventArgs e)
        {

        }
        const int GIA_VE = 50000;
        private void Form1_Load(object sender, EventArgs e)
        {
            TaoGheTuDong(5, 5); // Tạo 5 hàng, 5 cột (25 ghế)
            CapNhatTongTien();  // Reset tiền về 0
        }
        private void TaoGheTuDong(int dong, int cot)
        {
            pnlGhe.Controls.Clear(); // Xóa cũ nếu có
            int x = 10, y = 10;     // Vị trí bắt đầu
            int width = 50, height = 50; // Kích thước nút
            int gap = 5;            // Khoảng cách giữa các ghế

            for (int i = 0; i < dong; i++)
            {
                for (int j = 0; j < cot; j++)
                {
                    Button btn = new Button();
                    btn.Text = $"{i + 1}-{j + 1}"; // Tên ghế (ví dụ 1-1)
                    btn.Size = new Size(width, height);
                    btn.Location = new Point(x, y);
                    btn.BackColor = Color.White; // Màu mặc định (Trống)

                    // Giả sử ghế hàng 2, cột 2 đã bán (để test màu vàng)
                    if (i == 1 && j == 1)
                    {
                        btn.BackColor = Color.Yellow;
                    }

                    // QUAN TRỌNG: Gắn sự kiện click vào nút
                    btn.Click += new EventHandler(btnSeat_Click);

                    pnlGhe.Controls.Add(btn); // Thêm nút vào Panel
                    x += width + gap; // Dịch sang phải
                }
                x = 10; // Reset về đầu dòng
                y += height + gap; // Xuống dòng
            }
        }
        private void btnSeat_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button; // Lấy cái nút vừa nhấn

            // Trường hợp 1: Ghế đã bán (Màu vàng)
            if (btn.BackColor == Color.Yellow)
            {
                MessageBox.Show("Ghế này đã có người mua rồi!");
                return;
            }

            // Trường hợp 2: Ghế đang trống (Trắng) -> Chọn (Xanh)
            if (btn.BackColor == Color.White)
            {
                btn.BackColor = Color.Blue;
            }
            // Trường hợp 3: Ghế đang chọn (Xanh) -> Hủy chọn (Trắng)
            else if (btn.BackColor == Color.Blue)
            {
                btn.BackColor = Color.White;
            }

            // Sau khi đổi màu xong thì tính lại tiền
            CapNhatTongTien();
        }
        private void CapNhatTongTien()
        {
            int tongTien = 0;

            // Duyệt qua tất cả các nút trong Panel ghế
            foreach (Control c in pnlGhe.Controls)
            {
                if (c is Button) // Chắc chắn nó là nút
                {
                    Button btn = (Button)c;
                    if (btn.BackColor == Color.Blue) // Nếu là màu xanh (đang chọn)
                    {
                        tongTien += GIA_VE;
                    }
                }
            }
            lblThanhTien.Text = "Thành tiền: " + tongTien.ToString("#,##0") + " VNĐ";
        }
    }
}
