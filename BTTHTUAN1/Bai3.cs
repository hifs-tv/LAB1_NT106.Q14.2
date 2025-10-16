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
    public partial class Bai3 : Form
    {
        public Bai3()
        {
            InitializeComponent();
        }

        private void Bai3_1_Click(object sender, EventArgs e)
        {
                this.Hide();
                Bai3_1 bai3_1 = new Bai3_1();
                bai3_1.ShowDialog();
                this.Show();
        }

        private void Bai3_2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Bai3_2 bai3_2 = new Bai3_2();
            bai3_2.ShowDialog();
            this.Show();
        }

    }
}
