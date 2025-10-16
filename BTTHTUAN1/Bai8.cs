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
    public partial class Bai8 : Form
    {
        public Bai8()
        {
            InitializeComponent();
        }

        private void ThemButton_Click(object sender, EventArgs e)
        {
            string MonAn = NhapMonAnBox.Text;
            if (string.IsNullOrEmpty(MonAn))
            {
                MessageBox.Show("Vui lòng nhập tên món ăn.");
                return;
            }

            for (int i = 0; i < DanhSachMonAn.Items.Count; i++)
            {
                if (string.Equals(DanhSachMonAn.Items[i].ToString(), MonAn, StringComparison.CurrentCultureIgnoreCase))
                {
                    MessageBox.Show("Món này đã có trong danh sách.", "Thông báo");
                    NhapMonAnBox.Clear();
                    NhapMonAnBox.Focus();
                    return;
                }
            }
            DanhSachMonAn.Items.Add(MonAn);
            MessageBox.Show($"{MonAn} đã được thêm vào danh sách");
            NhapMonAnBox.Clear();
            NhapMonAnBox.Focus();

        }

        private void XoaButton_Click(object sender, EventArgs e)
        {
            DanhSachMonAn.Items.Clear();
            NhapMonAnBox.Clear();
            NhapMonAnBox.Focus();
        }

        private void ThoatButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void TimMonAnButton_Click(object sender, EventArgs e)
        {
            if (DanhSachMonAn.Items.Count == 0)
            {
                MessageBox.Show("Danh sách món trống. Hãy thêm món trước.");
                return;
            }

            int ChonNgauNhien = new Random().Next(0, DanhSachMonAn.Items.Count); 
            string MonAnDcChon = DanhSachMonAn.Items[ChonNgauNhien].ToString();
            MonDcChonBox.Text = MonAnDcChon;
        }

    }
}

