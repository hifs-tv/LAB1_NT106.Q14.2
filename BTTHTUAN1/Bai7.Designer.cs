namespace BTTHTUAN1
{
    partial class Bai7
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
            this.label1 = new System.Windows.Forms.Label();
            this.NhapDSDiemSinhVienBox = new System.Windows.Forms.TextBox();
            this.KetQuaBox = new System.Windows.Forms.ListBox();
            this.XuLyButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(188, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(193, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nhập danh sách điểm sinh viên";
            // 
            // NhapDSDiemSinhVienBox
            // 
            this.NhapDSDiemSinhVienBox.Location = new System.Drawing.Point(135, 40);
            this.NhapDSDiemSinhVienBox.Name = "NhapDSDiemSinhVienBox";
            this.NhapDSDiemSinhVienBox.Size = new System.Drawing.Size(300, 22);
            this.NhapDSDiemSinhVienBox.TabIndex = 1;
            // 
            // KetQuaBox
            // 
            this.KetQuaBox.FormattingEnabled = true;
            this.KetQuaBox.ItemHeight = 16;
            this.KetQuaBox.Location = new System.Drawing.Point(20, 280);
            this.KetQuaBox.Name = "KetQuaBox";
            this.KetQuaBox.Size = new System.Drawing.Size(535, 164);
            this.KetQuaBox.TabIndex = 2;
            // 
            // XuLyButton
            // 
            this.XuLyButton.Location = new System.Drawing.Point(191, 156);
            this.XuLyButton.Name = "XuLyButton";
            this.XuLyButton.Size = new System.Drawing.Size(181, 62);
            this.XuLyButton.TabIndex = 3;
            this.XuLyButton.Text = "Bắt đầu xử lý ";
            this.XuLyButton.UseVisualStyleBackColor = true;
            this.XuLyButton.Click += new System.EventHandler(this.XuLyButton_Click);
            // 
            // Bai7
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.XuLyButton);
            this.Controls.Add(this.KetQuaBox);
            this.Controls.Add(this.NhapDSDiemSinhVienBox);
            this.Controls.Add(this.label1);
            this.Name = "Bai7";
            this.Text = "Form2";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox NhapDSDiemSinhVienBox;
        private System.Windows.Forms.ListBox KetQuaBox;
        private System.Windows.Forms.Button XuLyButton;
    }
}