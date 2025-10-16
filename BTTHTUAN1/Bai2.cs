using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTTHTUAN1
{
    public partial class Bai2 : Form
    {
        public Bai2()
        {
            InitializeComponent();
        }


        private void Tim_Click(object sender, EventArgs e)
        {
            if(double.TryParse(SoT1Box.Text,out double SoThu1) && double.TryParse(SoT2Box.Text, out double SoThu2) && double.TryParse(SoT3Box.Text, out double SoThu3))
            {
                double SoLonNhat = Math.Max(SoThu1, Math.Max(SoThu2, SoThu3));
                double SoNhoNhat = Math.Min(SoThu1, Math.Min(SoThu2, SoThu3));
                KetQuaMin.Text = SoNhoNhat.ToString();
                KetQuaMax.Text = SoLonNhat.ToString();
            }
            else
            {
                MessageBox.Show("Vui lòng nhập 3 số thực");
                return;
            }
        }

        private void Xoa_Click(object sender, EventArgs e)
        {
            SoT1Box.Text = "";
            SoT2Box.Text = ""; 
            SoT3Box.Text = "";
            KetQuaMin.Text = "";
            KetQuaMax.Text = "";
        }

        private void Thoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        
    }
}
