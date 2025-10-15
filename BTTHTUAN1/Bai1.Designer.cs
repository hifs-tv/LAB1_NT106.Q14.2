namespace BTTHTUAN1
{
    partial class Bai1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label2 = new System.Windows.Forms.Label();
            this.SoThuNhat = new System.Windows.Forms.TextBox();
            this.SoThuHai = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.TinhTong = new System.Windows.Forms.Button();
            this.KetQua = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(122, 43);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(85, 25);
            this.label2.TabIndex = 0;
            this.label2.Text = "Số thứ 1";
            // 
            // SoThuNhat
            // 
            this.SoThuNhat.Location = new System.Drawing.Point(227, 46);
            this.SoThuNhat.Name = "SoThuNhat";
            this.SoThuNhat.Size = new System.Drawing.Size(278, 22);
            this.SoThuNhat.TabIndex = 1;
            // 
            // SoThuHai
            // 
            this.SoThuHai.Location = new System.Drawing.Point(227, 124);
            this.SoThuHai.Name = "SoThuHai";
            this.SoThuHai.Size = new System.Drawing.Size(278, 22);
            this.SoThuHai.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(122, 120);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(85, 25);
            this.label3.TabIndex = 3;
            this.label3.Text = "Số thứ 2";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(122, 286);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(80, 25);
            this.label4.TabIndex = 4;
            this.label4.Text = "Kết quả";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(97, 178);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(0, 16);
            this.label5.TabIndex = 5;
            // 
            // TinhTong
            // 
            this.TinhTong.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TinhTong.Location = new System.Drawing.Point(127, 203);
            this.TinhTong.Name = "TinhTong";
            this.TinhTong.Size = new System.Drawing.Size(378, 39);
            this.TinhTong.TabIndex = 6;
            this.TinhTong.Text = "Tính tổng 2 số ";
            this.TinhTong.UseVisualStyleBackColor = true;
            this.TinhTong.Click += new System.EventHandler(this.Tinh_Click);
            // 
            // KetQua
            // 
            this.KetQua.Location = new System.Drawing.Point(227, 290);
            this.KetQua.Name = "KetQua";
            this.KetQua.ReadOnly = true;
            this.KetQua.Size = new System.Drawing.Size(278, 22);
            this.KetQua.TabIndex = 7;
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(584, 368);
            this.Controls.Add(this.KetQua);
            this.Controls.Add(this.TinhTong);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.SoThuHai);
            this.Controls.Add(this.SoThuNhat);
            this.Controls.Add(this.label2);
            this.Name = "Bai3_2";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox SoThuNhat;
        private System.Windows.Forms.TextBox SoThuHai;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button TinhTong;
        private System.Windows.Forms.TextBox KetQua;
    }
}

