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
    public partial class Bai6 : Form
    {
        public Bai6()
        {
            InitializeComponent();
            for (int i = 1; i <= 31; i++)
                NgaySinhbox.Items.Add(i.ToString("00"));
            for (int i = 1; i <= 12; i++)
                ThangSinhBox.Items.Add(i.ToString("00"));
            NgaySinhbox.SelectedIndex = 0;
            ThangSinhBox.SelectedIndex = 0;
        }
            bool KiemTraNgayThang( int ngay, int thang)
            {
            switch (thang)
            {
                case 2:
                    if (ngay > 29)
                    {
                        MessageBox.Show("Tháng 2 chỉ có tối đa 29 ngày!");
                        return false;
                    }
                    break;
                case 4:
                case 6:
                case 9:
                case 11:
                    if (ngay > 30)
                    {
                        MessageBox.Show($"Tháng {thang} chỉ có 30 ngày!");
                        return false;
                    }
                    break;
            }
            return true;
        }
        private string LayCungHoangDao(int ngay, int thang)
        {
            switch (thang)
            {
                case 1: return (ngay >= 21) ? "Bảo Bình" : "Ma Kết";
                case 2: return (ngay >= 20) ? "Song Ngư" : "Bảo Bình";
                case 3: return (ngay >= 21) ? "Bạch Dương" : "Song Ngư";
                case 4: return (ngay >= 21) ? "Kim Ngưu" : "Bạch Dương";
                case 5: return (ngay >= 22) ? "Song Tử" : "Kim Ngưu";
                case 6: return (ngay >= 22) ? "Cự Giải" : "Song Tử";
                case 7: return (ngay >= 23) ? "Sư Tử" : "Cự Giải";
                case 8: return (ngay >= 23) ? "Xử Nữ" : "Sư Tử";
                case 9: return (ngay >= 24) ? "Thiên Bình" : "Xử Nữ";
                case 10: return (ngay >= 24) ? "Thần Nông" : "Thiên Bình";
                case 11: return (ngay >= 23) ? "Nhân Mã" : "Thần Nông";
                case 12: return (ngay >= 22) ? "Ma Kết" : "Nhân Mã";
                default: return "Không rõ";
            }
        }

        private void TimCungHoangDaoButton_Click(object sender, EventArgs e)
        {
            int Ngay = int.Parse(NgaySinhbox.SelectedItem.ToString());
            int Thang = int.Parse(ThangSinhBox.SelectedItem.ToString());
            KiemTraNgayThang(Ngay,Thang);
            string CungHoangDao = LayCungHoangDao(Ngay, Thang);
            KetQua.Text="Cung hoàng đạo của bạn là: " +CungHoangDao;
        }

        
    }
}
