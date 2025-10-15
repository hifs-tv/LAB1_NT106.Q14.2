namespace BTTHTUAN1
{
    partial class Bai3_1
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
            this.NhapSoNguyenBox = new System.Windows.Forms.TextBox();
            this.NhapSoNguyen = new System.Windows.Forms.Label();
            this.KetQua = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.KetQuaBox = new System.Windows.Forms.TextBox();
            this.DocButton = new System.Windows.Forms.Button();
            this.XoaButton = new System.Windows.Forms.Button();
            this.ThoatButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // NhapSoNguyenBox
            // 
            this.NhapSoNguyenBox.Location = new System.Drawing.Point(178, 106);
            this.NhapSoNguyenBox.Name = "NhapSoNguyenBox";
            this.NhapSoNguyenBox.Size = new System.Drawing.Size(114, 22);
            this.NhapSoNguyenBox.TabIndex = 0;
            // 
            // NhapSoNguyen
            // 
            this.NhapSoNguyen.AutoSize = true;
            this.NhapSoNguyen.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NhapSoNguyen.Location = new System.Drawing.Point(113, 53);
            this.NhapSoNguyen.Name = "NhapSoNguyen";
            this.NhapSoNguyen.Size = new System.Drawing.Size(239, 24);
            this.NhapSoNguyen.TabIndex = 1;
            this.NhapSoNguyen.Text = "Nhập số nguyên từ 0 đến 9";
            // 
            // KetQua
            // 
            this.KetQua.AutoSize = true;
            this.KetQua.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.KetQua.Location = new System.Drawing.Point(198, 317);
            this.KetQua.Name = "KetQua";
            this.KetQua.Size = new System.Drawing.Size(74, 24);
            this.KetQua.TabIndex = 2;
            this.KetQua.Text = "Kết quả";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(141, 182);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(0, 16);
            this.label4.TabIndex = 4;
            // 
            // KetQuaBox
            // 
            this.KetQuaBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 22F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.KetQuaBox.Location = new System.Drawing.Point(178, 344);
            this.KetQuaBox.Name = "KetQuaBox";
            this.KetQuaBox.ReadOnly = true;
            this.KetQuaBox.Size = new System.Drawing.Size(114, 49);
            this.KetQuaBox.TabIndex = 5;
            // 
            // DocButton
            // 
            this.DocButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DocButton.Location = new System.Drawing.Point(66, 196);
            this.DocButton.Name = "DocButton";
            this.DocButton.Size = new System.Drawing.Size(75, 40);
            this.DocButton.TabIndex = 6;
            this.DocButton.Text = "Đọc";
            this.DocButton.UseVisualStyleBackColor = true;
            this.DocButton.Click += new System.EventHandler(this.DocButton_Click);
            // 
            // XoaButton
            // 
            this.XoaButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.XoaButton.Location = new System.Drawing.Point(197, 196);
            this.XoaButton.Name = "XoaButton";
            this.XoaButton.Size = new System.Drawing.Size(75, 40);
            this.XoaButton.TabIndex = 7;
            this.XoaButton.Text = "Xóa";
            this.XoaButton.UseVisualStyleBackColor = true;
            this.XoaButton.Click += new System.EventHandler(this.XoaButton_Click);
            // 
            // ThoatButton
            // 
            this.ThoatButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ThoatButton.Location = new System.Drawing.Point(330, 196);
            this.ThoatButton.Name = "ThoatButton";
            this.ThoatButton.Size = new System.Drawing.Size(75, 40);
            this.ThoatButton.TabIndex = 8;
            this.ThoatButton.Text = "Thoát";
            this.ThoatButton.UseVisualStyleBackColor = true;
            this.ThoatButton.Click += new System.EventHandler(this.ThoatButton_Click);
            // 
            // Bai3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(490, 450);
            this.Controls.Add(this.ThoatButton);
            this.Controls.Add(this.XoaButton);
            this.Controls.Add(this.DocButton);
            this.Controls.Add(this.KetQuaBox);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.KetQua);
            this.Controls.Add(this.NhapSoNguyen);
            this.Controls.Add(this.NhapSoNguyenBox);
            this.Name = "Bai3_1";
            this.Text = "Bai3_1.1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox NhapSoNguyenBox;
        private System.Windows.Forms.Label NhapSoNguyen;
        private System.Windows.Forms.Label KetQua;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox KetQuaBox;
        private System.Windows.Forms.Button DocButton;
        private System.Windows.Forms.Button XoaButton;
        private System.Windows.Forms.Button ThoatButton;
    }
}