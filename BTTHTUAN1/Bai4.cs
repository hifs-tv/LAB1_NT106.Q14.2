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
    public partial class Bai4 : Form
    {   
        private Dictionary<string, (int GiaVeChuan, List<int> PhongChieu)> danhSachPhim;
        private Dictionary<int, HashSet<string>> gheDaMua;

        private Dictionary<string, HashSet<int>> khachHangPhong;

        public Bai4()
        {
            InitializeComponent();
            KhoiTaoDuLieu();
        }

        private void KhoiTaoDuLieu()
        {
            khachHangPhong = new Dictionary<string, HashSet<int>>();
            danhSachPhim = new Dictionary<string, (int, List<int>)>
            {
                { "Đào, phở và piano", (45000, new List<int> { 1, 2, 3 }) },
                { "Mai", (100000, new List<int> { 2, 3 }) },
                { "Gặp lại chị bầu", (70000, new List<int> { 1 }) },
                { "Tarot", (90000, new List<int> { 3 }) }
            };
            gheDaMua = new Dictionary<int, HashSet<string>>
            {
                { 1, new HashSet<string>() },
                { 2, new HashSet<string>() },
                { 3, new HashSet<string>() }
            };
            ChonPhimBox.Items.AddRange(danhSachPhim.Keys.ToArray());
            ChonPhongBox.Items.AddRange(new string[] { "1", "2", "3" });
            DanhSachChoNgoi.Items.Clear();
            foreach (char row in new char[] { 'A', 'B', 'C' })
            {
                for (int i = 1; i <= 5; i++)
                {
                    DanhSachChoNgoi.Items.Add($"{row}{i}");
                }
            }
        }
        private double TinhGiaVe(string ghe, double giaChuan)
        {
            string[] veVot = { "A1", "A5", "C1", "C5" };
            string[] veThuong = { "A2", "A3", "A4", "C2", "C3", "C4" };
            string[] veVIP = { "B2", "B3", "B4" };

            if (veVot.Contains(ghe))
                return giaChuan * 0.25;
            else if (veThuong.Contains(ghe))
                return giaChuan;
            else if (veVIP.Contains(ghe))
                return giaChuan * 2;
            else
                return giaChuan;
        }
        private void XacNhanButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NhapHoTenBox.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên!");
                return;
            }
            if (ChonPhimBox.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn phim!");
                return;
            }
            if (ChonPhongBox.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn phòng chiếu!");
                return;
            }
            if (DanhSachChoNgoi.CheckedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất 1 ghế!");
                return;
            }

            string ten = NhapHoTenBox.Text;
            string tenPhim = ChonPhimBox.SelectedItem.ToString();
            int phong = int.Parse(ChonPhongBox.SelectedItem.ToString());

            if (!danhSachPhim[tenPhim].PhongChieu.Contains(phong))
            {
                MessageBox.Show($"Phim \"{tenPhim}\" không chiếu ở phòng {phong}!");
                return;
            }
            double giaChuan = danhSachPhim[tenPhim].GiaVeChuan;
            var gheChon = DanhSachChoNgoi.CheckedItems.Cast<string>().ToList();
            foreach (var ghe in gheChon)
            {
                if (gheDaMua[phong].Contains(ghe))
                {
                    MessageBox.Show($"Ghế {ghe} ở phòng {phong} đã được mua!");
                    return;
                }
            }

            double tongTien = 0;
            foreach (var ghe in gheChon)
            {
                tongTien += TinhGiaVe(ghe, giaChuan);
                gheDaMua[phong].Add(ghe);
            }
            string thongTin = $"{ten} | {tenPhim} | Phòng {phong} | Ghế: {string.Join(", ", gheChon)} | Tổng: {tongTien:N0}đ";
            KetQuaListBox.Items.Add(thongTin);

            foreach (int i in DanhSachChoNgoi.CheckedIndices.Cast<int>().ToList())
            {
                DanhSachChoNgoi.SetItemChecked(i, false);
            }
        }
    }
}
