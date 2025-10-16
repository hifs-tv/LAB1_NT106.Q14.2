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
    public partial class Bai5 : Form
    {
        public Bai5()
        {
            InitializeComponent();
            LuaChon.Items.Add("Bảng cửu chương");
            LuaChon.Items.Add("Tính toán giá trị");
            LuaChon.SelectedIndex = 0;
        }
        private void TinhGiaTriButton_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(NhapSoABox.Text, out int SoA) || !int.TryParse(NhapSoBBox.Text, out int SoB))
            {
                MessageBox.Show("Vui lòng nhập số nguyên hợp lệ!");
                return;
            }
            string LuaChonPhepTinh = LuaChon.SelectedItem.ToString();
            if (LuaChonPhepTinh == "Bảng cửu chương")
            {
                if (SoA >= SoB)
                {
                    MessageBox.Show("Vui lòng đảm bảo rằng Số A nhỏ hơn Số B!");
                    return;
                }
                int SoBtruA = SoB - SoA;
                if (SoBtruA > 9)
                {
                    MessageBox.Show("Hiệu của B và A phải nhỏ hơn 9");
                    return;
                }
                KetQuaBox.Items.Add($"Bảng cửu chương của {SoBtruA}:");
                for (int i = 1; i <= 10; i++)
                {
                    int KetQua = SoBtruA * i;
                    KetQuaBox.Items.Add($"{SoBtruA} x {i} = {KetQua}" + Environment.NewLine);
                }
            }
            else if (LuaChonPhepTinh == "Tính toán giá trị")
            {
                
                int Hieu = SoA - SoB;
                if (Hieu < 0)
                {
                    MessageBox.Show("Hiệu của A và B phải là số nguyên dương để tính giai thừa!");
                    return;
                }
                long GiaiThua = 1;
                for (int i = 1; i <= Hieu; i++)
                {
                    GiaiThua *= i;
                }
                double TongS = 0;
                for (int i = 1; i <= SoB; i++)
                {
                    TongS += Math.Pow(SoA, i);
                }
                KetQuaBox.Items.Add($"Giai thừa của {Hieu} là: {GiaiThua}");
                KetQuaBox.Items.Add($"Tổng S = A^1 + A^2 + ... + A^{SoB} = {TongS}");

            }

        }

        private void XoaButton_Click(object sender, EventArgs e)
        {
            NhapSoABox.Clear();
            NhapSoBBox.Clear();
            KetQuaBox.Items.Clear();
        }

        private void ThoatButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
