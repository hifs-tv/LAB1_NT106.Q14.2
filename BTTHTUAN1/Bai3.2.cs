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
    public partial class Bai3_2 : Form
    {
        public Bai3_2()
        {
            InitializeComponent();
        }
        string[] DSChuSo = { "Không", "Một", "Hai", "Ba", "Bốn", "Năm", "Sáu", "Bảy", "Tám", "Chín" };
        string[] DSDonVi = { "", "Nghìn", "Triệu", "Tỷ" };
        private string DocBaSo(int so,bool LaNhomGiua)
        {
            int Tram = so / 100;
            int Chuc = (so % 100) / 10;
            int DonVi = so % 10;
            string KetQua = "";

            if (LaNhomGiua && Tram == 0 && Chuc == 0 && DonVi > 0)
                return "Không Trăm Lẻ " + DSChuSo[DonVi];
            if (Tram > 0)
            {
                KetQua += DSChuSo[Tram] + " Trăm";
                if (Chuc == 0 && DonVi > 0) KetQua += " Lẻ";
            }
            else 
            if (LaNhomGiua && (Chuc > 0 || DonVi > 0))
            {
                KetQua += "Không Trăm";
            }
            if (Chuc > 1)
            {
                KetQua += " " + DSChuSo[Chuc] + " Mươi";
                if (DonVi == 1) 
                    KetQua += " Mốt";
                else if (DonVi == 5) 
                    KetQua += " Lăm";
                else if (DonVi > 0) 
                    KetQua += " " + DSChuSo[DonVi];
            }
            else if (Chuc == 1)
            {
                KetQua += " Mười";
                if (DonVi == 5) 
                    KetQua += " Lăm";
                else if (DonVi > 0) 
                    KetQua += " " + DSChuSo[DonVi];
            }
            else if (Chuc == 0 && DonVi > 0 && Tram == 0)
            {
                KetQua += DSChuSo[DonVi];
            }
            else if (Chuc == 0 && DonVi > 0)
            {
                KetQua += " " + DSChuSo[DonVi];
            }
            return KetQua;
        }
        private string DocSo(long so)
        {
            if (so == 0) 
                return "Không";
            if (so<1000)
                return DocBaSo((int)so,false);
            string KetQua = "";
            int Nhom = 0;
            long SoBanDau = so;
            while (so > 0)
            {
                int baSo = (int)(so % 1000);
                long PhanConLai = so / 1000;
                if (baSo > 0)
                {
                    bool LaNhomGiua = (PhanConLai>0&&so!=SoBanDau);
                    string DocNhom = DocBaSo(baSo,LaNhomGiua);
                    if (DSDonVi[Nhom] != "")
                        DocNhom += " " + DSDonVi[Nhom];
                    KetQua = DocNhom + " " + KetQua;
                }
                so = PhanConLai;
                Nhom++;
            }

            return KetQua.Trim();
        }

        private void DocSo_Click(object sender, EventArgs e)
        {
            string So = NhapSo.Text;
            if (So == "")
            {
                MessageBox.Show("Mời nhập số, không được bỏ trống");
                return;
            }
            if (!long.TryParse(So, out long so) || so < 0 || So.Length > 12)
            {
                MessageBox.Show("Vui lòng nhập số nguyên không âm và tối đa 12 chữ số!");
                return;
            }
            KetQuaDoc.Text = DocSo(so);
        }

        private void XoaButton_Click(object sender, EventArgs e)
        {
            NhapSo.Text = "";
            KetQuaDoc.Text = "";
        }

        private void ThoatButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
