namespace BTTHTUAN1
{
    partial class Bai8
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
            this.NhapMonAn = new System.Windows.Forms.Label();
            this.NhapMonAnBox = new System.Windows.Forms.TextBox();
            this.ThemButton = new System.Windows.Forms.Button();
            this.XoaButton = new System.Windows.Forms.Button();
            this.TimMonAnButton = new System.Windows.Forms.Button();
            this.ThoatButton = new System.Windows.Forms.Button();
            this.DanhSachMonAn = new System.Windows.Forms.ListBox();
            this.MonAnDcChon = new System.Windows.Forms.Label();
            this.MonDcChonBox = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // NhapMonAn
            // 
            this.NhapMonAn.AutoSize = true;
            this.NhapMonAn.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NhapMonAn.Location = new System.Drawing.Point(363, 9);
            this.NhapMonAn.Name = "NhapMonAn";
            this.NhapMonAn.Size = new System.Drawing.Size(162, 29);
            this.NhapMonAn.TabIndex = 0;
            this.NhapMonAn.Text = "Nhập món ăn ";
            // 
            // NhapMonAnBox
            // 
            this.NhapMonAnBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NhapMonAnBox.Location = new System.Drawing.Point(328, 48);
            this.NhapMonAnBox.Name = "NhapMonAnBox";
            this.NhapMonAnBox.Size = new System.Drawing.Size(230, 26);
            this.NhapMonAnBox.TabIndex = 1;
            // 
            // ThemButton
            // 
            this.ThemButton.Location = new System.Drawing.Point(386, 92);
            this.ThemButton.Name = "ThemButton";
            this.ThemButton.Size = new System.Drawing.Size(114, 43);
            this.ThemButton.TabIndex = 2;
            this.ThemButton.Text = "Thêm ";
            this.ThemButton.UseVisualStyleBackColor = true;
            this.ThemButton.Click += new System.EventHandler(this.ThemButton_Click);
            // 
            // XoaButton
            // 
            this.XoaButton.Location = new System.Drawing.Point(386, 181);
            this.XoaButton.Name = "XoaButton";
            this.XoaButton.Size = new System.Drawing.Size(114, 43);
            this.XoaButton.TabIndex = 3;
            this.XoaButton.Text = "Xóa ";
            this.XoaButton.UseVisualStyleBackColor = true;
            this.XoaButton.Click += new System.EventHandler(this.XoaButton_Click);
            // 
            // TimMonAnButton
            // 
            this.TimMonAnButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TimMonAnButton.Location = new System.Drawing.Point(12, 261);
            this.TimMonAnButton.Name = "TimMonAnButton";
            this.TimMonAnButton.Size = new System.Drawing.Size(299, 43);
            this.TimMonAnButton.TabIndex = 4;
            this.TimMonAnButton.Text = "Tìm món ăn";
            this.TimMonAnButton.UseVisualStyleBackColor = true;
            this.TimMonAnButton.Click += new System.EventHandler(this.TimMonAnButton_Click);
            // 
            // ThoatButton
            // 
            this.ThoatButton.Location = new System.Drawing.Point(386, 261);
            this.ThoatButton.Name = "ThoatButton";
            this.ThoatButton.Size = new System.Drawing.Size(114, 43);
            this.ThoatButton.TabIndex = 5;
            this.ThoatButton.Text = "Thoát";
            this.ThoatButton.UseVisualStyleBackColor = true;
            this.ThoatButton.Click += new System.EventHandler(this.ThoatButton_Click);
            // 
            // DanhSachMonAn
            // 
            this.DanhSachMonAn.FormattingEnabled = true;
            this.DanhSachMonAn.ItemHeight = 16;
            this.DanhSachMonAn.Location = new System.Drawing.Point(12, 12);
            this.DanhSachMonAn.Name = "DanhSachMonAn";
            this.DanhSachMonAn.Size = new System.Drawing.Size(299, 212);
            this.DanhSachMonAn.TabIndex = 6;
            // 
            // MonAnDcChon
            // 
            this.MonAnDcChon.AutoSize = true;
            this.MonAnDcChon.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MonAnDcChon.Location = new System.Drawing.Point(175, 339);
            this.MonAnDcChon.Name = "MonAnDcChon";
            this.MonAnDcChon.Size = new System.Drawing.Size(248, 29);
            this.MonAnDcChon.TabIndex = 7;
            this.MonAnDcChon.Text = "Món ăn được chọn là";
            // 
            // MonDcChonBox
            // 
            this.MonDcChonBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MonDcChonBox.Location = new System.Drawing.Point(145, 389);
            this.MonDcChonBox.Name = "MonDcChonBox";
            this.MonDcChonBox.ReadOnly = true;
            this.MonDcChonBox.Size = new System.Drawing.Size(299, 36);
            this.MonDcChonBox.TabIndex = 8;
            // 
            // Bai8
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.MonDcChonBox);
            this.Controls.Add(this.MonAnDcChon);
            this.Controls.Add(this.DanhSachMonAn);
            this.Controls.Add(this.ThoatButton);
            this.Controls.Add(this.TimMonAnButton);
            this.Controls.Add(this.XoaButton);
            this.Controls.Add(this.ThemButton);
            this.Controls.Add(this.NhapMonAnBox);
            this.Controls.Add(this.NhapMonAn);
            this.Name = "Bai8";
            this.Text = "Bài 8";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label NhapMonAn;
        private System.Windows.Forms.TextBox NhapMonAnBox;
        private System.Windows.Forms.Button ThemButton;
        private System.Windows.Forms.Button XoaButton;
        private System.Windows.Forms.Button TimMonAnButton;
        private System.Windows.Forms.Button ThoatButton;
        private System.Windows.Forms.ListBox DanhSachMonAn;
        private System.Windows.Forms.Label MonAnDcChon;
        private System.Windows.Forms.TextBox MonDcChonBox;
    }
}