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
    public partial class Bai7 : Form
    {
        public Bai7()
        {
            InitializeComponent();
        }

        private void XuLyButton_Click(object sender, EventArgs e)
        {
            string Ten_DSDiemSV = NhapDSDiemSinhVienBox.Text;
            if (string.IsNullOrEmpty(Ten_DSDiemSV))
            {
                MessageBox.Show("Vui lòng nhập dữ liệu!", "Lỗi");
                return;
            }
            string[] parts = Ten_DSDiemSV.Split(',');

            if (parts.Length < 2 || string.IsNullOrWhiteSpace(parts[1]))
            {
                MessageBox.Show("Sai định dạng! Phải có họ tên và ít nhất 1 điểm.");
                return;
            }
            string HoTen = parts[0];
            List<double> Diem = new List<double>();
            for (int i = 1; i < parts.Length; i++)
            {
                if (!double.TryParse(parts[i], out double diem))
                {
                    MessageBox.Show($"Sai định dạng ở điểm thứ {i}: '{parts[i]}'");
                    return;
                }
                if (diem < 0 || diem > 10)
                {
                    MessageBox.Show($"Điểm phải từ 0 đến 10 ở điểm thứ {i}: '{diem}'");
                    return;
                }
                Diem.Add(diem);
            }
            MessageBox.Show("Nhập dữ liệu thành công");

            double DiemTB = Diem.Average();
            double DiemMax = Diem.Max();
            double DiemMin = Diem.Min();
            int SoMonDau = Diem.Count(d => d >= 5);
            int SoMonRot = Diem.Count(d => d < 5);
            string xepLoai;
            if (DiemTB >= 8 && Diem.All(d => d >= 6.5))
                xepLoai = "Giỏi";
            else if (DiemTB >= 6.5 && Diem.All(d => d >= 5))
                xepLoai = "Khá";
            else if (DiemTB >= 5 && Diem.All(d => d >= 3.5))
                xepLoai = "Trung bình";
            else if (DiemTB >= 3.5 && Diem.All(d => d >= 2))
                xepLoai = "Yếu";
            else
                xepLoai = "Kém";

            KetQuaBox.Items.Clear();
            KetQuaBox.Items.Add($"Họ và tên: {HoTen}");
            for (int i = 0; i < Diem.Count; i++)
            {
                KetQuaBox.Items.Add($"Môn {i + 1}: {Diem[i]}");
            }
            KetQuaBox.Items.Add($"Điểm TB: {DiemTB:F2}");
            KetQuaBox.Items.Add($"Điểm cao nhất: {DiemMax}");
            KetQuaBox.Items.Add($"Điểm thấp nhất: {DiemMin}");
            KetQuaBox.Items.Add($"Số môn đậu: {SoMonDau}");
            KetQuaBox.Items.Add($"Số môn rớt: {SoMonRot}");
            KetQuaBox.Items.Add($"Xếp loại: {xepLoai}");
        }

        private void XoaButton_Click(object sender, EventArgs e)
        {
            NhapDSDiemSinhVienBox.Text = "";
            KetQuaBox.Items.Clear();
        }

        private void ThoatButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

