using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTTHTUAN1
{
    public partial class Bai1 : Form
    {
        public Bai1()
        {
            InitializeComponent();
        }
        private void Tinh_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SoThuNhat.Text) || string.IsNullOrWhiteSpace(SoThuHai.Text))
            {
                MessageBox.Show("Vui lòng không để trống ô nhập!");
                return;
            }
            if (int.TryParse(SoThuNhat.Text, out int Sothu1))
            {
                if (int.TryParse(SoThuHai.Text, out int Sothu2))
                {
                    int KQ = Sothu1 + Sothu2;
                    KetQua.Text = KQ.ToString();
                }
                else
                {
                    MessageBox.Show("Số thứ hai phải là số nguyên");
                }
            }
            else
            {
                MessageBox.Show("Số thứ nhất phải là số nguyên");
            }
        }
    }
}
