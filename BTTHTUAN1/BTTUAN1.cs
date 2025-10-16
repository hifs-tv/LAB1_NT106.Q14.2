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
    public partial class BTTUAN1 : Form
    {
        public BTTUAN1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
            {
                this.Hide();                
                Bai1 bai1 = new Bai1();
                bai1.ShowDialog();         
                this.Show();                
            }
        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Bai2 bai2 = new Bai2();
            bai2.ShowDialog();
            this.Show();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            Bai3 bai3 = new Bai3();
            bai3.ShowDialog();
            this.Show();

        }
        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            Bai4 bai4 = new Bai4();
            bai4.ShowDialog();
            this.Show();

        }
        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();
            Bai5 bai5 = new Bai5();
            bai5.ShowDialog();
            this.Show();

        }
        private void button6_Click(object sender, EventArgs e)

        {
            this.Hide();
            Bai6 bai6 = new Bai6();
            bai6.ShowDialog();
            this.Show();

        }
        private void button7_Click(object sender, EventArgs e)
        {
            this.Hide();
            Bai7 bai7 = new Bai7();
            bai7.ShowDialog();
            this.Show();

        }
        private void button8_Click(object sender, EventArgs e)
        {
            this.Hide();
            Bai8 bai8 = new Bai8();
            bai8.ShowDialog();
            this.Show();

        }
    }
}
