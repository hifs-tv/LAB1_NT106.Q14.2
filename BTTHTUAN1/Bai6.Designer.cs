namespace BTTHTUAN1
{
    partial class Bai6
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
            this.NhapNgaySinh = new System.Windows.Forms.Label();
            this.NhapThangSinh = new System.Windows.Forms.Label();
            this.TimCungHoangDaoButton = new System.Windows.Forms.Button();
            this.KetQua = new System.Windows.Forms.TextBox();
            this.NgaySinhbox = new System.Windows.Forms.ComboBox();
            this.ThangSinhBox = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // NhapNgaySinh
            // 
            this.NhapNgaySinh.AutoSize = true;
            this.NhapNgaySinh.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NhapNgaySinh.Location = new System.Drawing.Point(201, 81);
            this.NhapNgaySinh.Name = "NhapNgaySinh";
            this.NhapNgaySinh.Size = new System.Drawing.Size(188, 20);
            this.NhapNgaySinh.TabIndex = 0;
            this.NhapNgaySinh.Text = "Chọn ngày sinh của bạn";
            // 
            // NhapThangSinh
            // 
            this.NhapThangSinh.AutoSize = true;
            this.NhapThangSinh.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NhapThangSinh.Location = new System.Drawing.Point(201, 40);
            this.NhapThangSinh.Name = "NhapThangSinh";
            this.NhapThangSinh.Size = new System.Drawing.Size(194, 20);
            this.NhapThangSinh.TabIndex = 2;
            this.NhapThangSinh.Text = "Chọn tháng sinh của bạn";
            // 
            // TimCungHoangDaoButton
            // 
            this.TimCungHoangDaoButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TimCungHoangDaoButton.Location = new System.Drawing.Point(322, 186);
            this.TimCungHoangDaoButton.Name = "TimCungHoangDaoButton";
            this.TimCungHoangDaoButton.Size = new System.Drawing.Size(161, 107);
            this.TimCungHoangDaoButton.TabIndex = 4;
            this.TimCungHoangDaoButton.Text = "Xem cung hoàng đạo của bạn";
            this.TimCungHoangDaoButton.UseVisualStyleBackColor = true;
            this.TimCungHoangDaoButton.Click += new System.EventHandler(this.TimCungHoangDaoButton_Click);
            // 
            // KetQua
            // 
            this.KetQua.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.KetQua.Location = new System.Drawing.Point(144, 338);
            this.KetQua.Name = "KetQua";
            this.KetQua.ReadOnly = true;
            this.KetQua.Size = new System.Drawing.Size(529, 36);
            this.KetQua.TabIndex = 5;
            // 
            // NgaySinhbox
            // 
            this.NgaySinhbox.FormattingEnabled = true;
            this.NgaySinhbox.Location = new System.Drawing.Point(431, 81);
            this.NgaySinhbox.Name = "NgaySinhbox";
            this.NgaySinhbox.Size = new System.Drawing.Size(121, 24);
            this.NgaySinhbox.TabIndex = 6;
            // 
            // ThangSinhBox
            // 
            this.ThangSinhBox.FormattingEnabled = true;
            this.ThangSinhBox.Location = new System.Drawing.Point(431, 40);
            this.ThangSinhBox.Name = "ThangSinhBox";
            this.ThangSinhBox.Size = new System.Drawing.Size(121, 24);
            this.ThangSinhBox.TabIndex = 7;
            // 
            // Bai6
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.ThangSinhBox);
            this.Controls.Add(this.NgaySinhbox);
            this.Controls.Add(this.KetQua);
            this.Controls.Add(this.TimCungHoangDaoButton);
            this.Controls.Add(this.NhapThangSinh);
            this.Controls.Add(this.NhapNgaySinh);
            this.Name = "Bai6";
            this.Text = "Form2";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label NhapNgaySinh;
        private System.Windows.Forms.Label NhapThangSinh;
        private System.Windows.Forms.Button TimCungHoangDaoButton;
        private System.Windows.Forms.TextBox KetQua;
        private System.Windows.Forms.ComboBox NgaySinhbox;
        private System.Windows.Forms.ComboBox ThangSinhBox;
    }
}