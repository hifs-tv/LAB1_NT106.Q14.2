namespace BTTHTUAN1
{
    partial class Bai4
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
            this.ChonPhimBox = new System.Windows.Forms.ComboBox();
            this.ChonPhongBox = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.DanhSachChoNgoi = new System.Windows.Forms.CheckedListBox();
            this.NhapHoTenBox = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.KetQuaListBox = new System.Windows.Forms.ListBox();
            this.XacNhanButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // ChonPhimBox
            // 
            this.ChonPhimBox.FormattingEnabled = true;
            this.ChonPhimBox.Location = new System.Drawing.Point(600, 213);
            this.ChonPhimBox.Name = "ChonPhimBox";
            this.ChonPhimBox.Size = new System.Drawing.Size(188, 24);
            this.ChonPhimBox.TabIndex = 0;
            // 
            // ChonPhongBox
            // 
            this.ChonPhongBox.FormattingEnabled = true;
            this.ChonPhongBox.Location = new System.Drawing.Point(600, 103);
            this.ChonPhongBox.Name = "ChonPhongBox";
            this.ChonPhongBox.Size = new System.Drawing.Size(188, 24);
            this.ChonPhongBox.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(645, 56);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(120, 25);
            this.label1.TabIndex = 2;
            this.label1.Text = "Chọn phòng";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(645, 159);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(107, 25);
            this.label2.TabIndex = 3;
            this.label2.Text = "Chọn phim";
            // 
            // DanhSachChoNgoi
            // 
            this.DanhSachChoNgoi.FormattingEnabled = true;
            this.DanhSachChoNgoi.Location = new System.Drawing.Point(12, 12);
            this.DanhSachChoNgoi.Name = "DanhSachChoNgoi";
            this.DanhSachChoNgoi.Size = new System.Drawing.Size(559, 225);
            this.DanhSachChoNgoi.TabIndex = 4;
            // 
            // NhapHoTenBox
            // 
            this.NhapHoTenBox.Location = new System.Drawing.Point(23, 315);
            this.NhapHoTenBox.Name = "NhapHoTenBox";
            this.NhapHoTenBox.Size = new System.Drawing.Size(262, 22);
            this.NhapHoTenBox.TabIndex = 6;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(122, 275);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(79, 16);
            this.label3.TabIndex = 7;
            this.label3.Text = "Nhập họ tên";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(618, 275);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(54, 16);
            this.label4.TabIndex = 8;
            this.label4.Text = "Kết Quả";
            // 
            // KetQuaListBox
            // 
            this.KetQuaListBox.FormattingEnabled = true;
            this.KetQuaListBox.ItemHeight = 16;
            this.KetQuaListBox.Location = new System.Drawing.Point(492, 315);
            this.KetQuaListBox.Name = "KetQuaListBox";
            this.KetQuaListBox.Size = new System.Drawing.Size(296, 132);
            this.KetQuaListBox.TabIndex = 9;
            // 
            // XacNhanButton
            // 
            this.XacNhanButton.Location = new System.Drawing.Point(103, 375);
            this.XacNhanButton.Name = "XacNhanButton";
            this.XacNhanButton.Size = new System.Drawing.Size(117, 63);
            this.XacNhanButton.TabIndex = 10;
            this.XacNhanButton.Text = "Xác nhận";
            this.XacNhanButton.UseVisualStyleBackColor = true;
            this.XacNhanButton.Click += new System.EventHandler(this.XacNhanButton_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.XacNhanButton);
            this.Controls.Add(this.KetQuaListBox);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.NhapHoTenBox);
            this.Controls.Add(this.DanhSachChoNgoi);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ChonPhongBox);
            this.Controls.Add(this.ChonPhimBox);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox ChonPhimBox;
        private System.Windows.Forms.ComboBox ChonPhongBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.CheckedListBox DanhSachChoNgoi;
        private System.Windows.Forms.TextBox NhapHoTenBox;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ListBox KetQuaListBox;
        private System.Windows.Forms.Button XacNhanButton;
    }
}