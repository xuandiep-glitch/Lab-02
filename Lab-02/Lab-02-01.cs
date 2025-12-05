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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            try
            {
                float number1 = float.Parse(txt1.Text);
                float number2 = float.Parse(txt2.Text);
                float result = number1 - number2;
                txtA.Text = result.ToString();
            }
            catch (Exception)
            {
                MessageBox.Show("Vui lòng nhập đúng định dạng số!");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                float number1 = float.Parse(txt1.Text);
                float number2 = float.Parse(txt2.Text);
                float result = number1 * number2;
                txtA.Text = result.ToString();
            }
            catch (Exception)
            {
                MessageBox.Show("Vui lòng nhập đúng định dạng số!");
            }
        }

        private void txt1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn1_Click(object sender, EventArgs e)
        {
            try
            {
                float number1 = float.Parse(txt1.Text);
                float number2 = float.Parse(txt2.Text);
                float result = number1 + number2;
                txtA.Text = result.ToString();
            }
            catch (Exception)
            {
                MessageBox.Show("Vui lòng nhập đúng định dạng số!");
            }
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            try
            {
                float number1 = float.Parse(txt1.Text);
                float number2 = float.Parse(txt2.Text);

                // Kiểm tra chia cho 0
                if (number2 == 0)
                {
                    MessageBox.Show("Không thể chia cho 0!");
                    txtA.Text = "";
                }
                else
                {
                    float result = number1 / number2;
                    txtA.Text = result.ToString();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Vui lòng nhập đúng định dạng số!");
            }
        }

        private void txtA_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
