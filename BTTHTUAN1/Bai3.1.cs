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
    public partial class Bai3_1 : Form
    {
        public Bai3_1()
        {
            InitializeComponent();
        }
        private void DocButton_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(NhapSoNguyenBox.Text))
            {
                MessageBox.Show("Vui lòng không để trống ô nhập!");
                return;
            }
            if (!int.TryParse(NhapSoNguyenBox.Text, out int SoNguyen))
            {
                MessageBox.Show("Vui lòng nhập số nguyên hợp lệ!", "Lỗi");
                return;
            }
            switch (SoNguyen)
            {
                case 0:
                    KetQuaBox.Text = "Không";
                    break;
                case 1:
                    KetQuaBox.Text = "Một";
                    break;
                case 2:
                    KetQuaBox.Text = "Hai";
                    break;
                case 3:
                    KetQuaBox.Text = "Ba";
                    break;
                case 4:
                    KetQuaBox.Text = "Bốn";
                    break;
                case 5:
                    KetQuaBox.Text = "Năm";
                    break;
                case 6:
                    KetQuaBox.Text = "Sáu";
                    break;
                case 7:
                    KetQuaBox.Text = "Bảy";
                    break;
                case 8:
                    KetQuaBox.Text = "Tám";
                    break;
                case 9:
                    KetQuaBox.Text = "Chín";
                    break;
                default:
                    MessageBox.Show("Vui lòng nhập số nguyên từ 0 đến 9");
                    break;
            }
        }

        private void XoaButton_Click(object sender, EventArgs e)
        {
            KetQuaBox.Text = "";
        }

        private void ThoatButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }

}