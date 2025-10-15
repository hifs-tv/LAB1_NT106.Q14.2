namespace BTTHTUAN1
{
    partial class Bai3_2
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
            this.NhapSo = new System.Windows.Forms.TextBox();
            this.KetQuaDoc = new System.Windows.Forms.TextBox();
            this.Nhapsolabel = new System.Windows.Forms.Label();
            this.DocSoButton = new System.Windows.Forms.Button();
            this.XoaButton = new System.Windows.Forms.Button();
            this.ThoatButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // NhapSo
            // 
            this.NhapSo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NhapSo.Location = new System.Drawing.Point(190, 139);
            this.NhapSo.Name = "NhapSo";
            this.NhapSo.Size = new System.Drawing.Size(438, 30);
            this.NhapSo.TabIndex = 0;
            // 
            // KetQuaDoc
            // 
            this.KetQuaDoc.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.KetQuaDoc.Location = new System.Drawing.Point(12, 366);
            this.KetQuaDoc.Multiline = true;
            this.KetQuaDoc.Name = "KetQuaDoc";
            this.KetQuaDoc.ReadOnly = true;
            this.KetQuaDoc.Size = new System.Drawing.Size(776, 82);
            this.KetQuaDoc.TabIndex = 1;
            // 
            // Nhapsolabel
            // 
            this.Nhapsolabel.AutoSize = true;
            this.Nhapsolabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Nhapsolabel.Location = new System.Drawing.Point(270, 59);
            this.Nhapsolabel.Name = "Nhapsolabel";
            this.Nhapsolabel.Size = new System.Drawing.Size(272, 39);
            this.Nhapsolabel.TabIndex = 2;
            this.Nhapsolabel.Text = "Nhập số cần đọc";
            // 
            // DocSoButton
            // 
            this.DocSoButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DocSoButton.Location = new System.Drawing.Point(339, 228);
            this.DocSoButton.Name = "DocSoButton";
            this.DocSoButton.Size = new System.Drawing.Size(137, 52);
            this.DocSoButton.TabIndex = 4;
            this.DocSoButton.Text = "Đọc số";
            this.DocSoButton.UseVisualStyleBackColor = true;
            this.DocSoButton.Click += new System.EventHandler(this.DocSo_Click);
            // 
            // XoaButton
            // 
            this.XoaButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.XoaButton.Location = new System.Drawing.Point(116, 228);
            this.XoaButton.Name = "XoaButton";
            this.XoaButton.Size = new System.Drawing.Size(137, 52);
            this.XoaButton.TabIndex = 5;
            this.XoaButton.Text = "Xóa ";
            this.XoaButton.UseVisualStyleBackColor = true;
            this.XoaButton.Click += new System.EventHandler(this.XoaButton_Click);
            // 
            // ThoatButton
            // 
            this.ThoatButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ThoatButton.Location = new System.Drawing.Point(547, 228);
            this.ThoatButton.Name = "ThoatButton";
            this.ThoatButton.Size = new System.Drawing.Size(137, 52);
            this.ThoatButton.TabIndex = 6;
            this.ThoatButton.Text = "Thoát";
            this.ThoatButton.UseVisualStyleBackColor = true;
            this.ThoatButton.Click += new System.EventHandler(this.ThoatButton_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(342, 314);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(134, 39);
            this.label1.TabIndex = 7;
            this.label1.Text = "Kết quả";
            // 
            // Bai3_2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ThoatButton);
            this.Controls.Add(this.XoaButton);
            this.Controls.Add(this.DocSoButton);
            this.Controls.Add(this.Nhapsolabel);
            this.Controls.Add(this.KetQuaDoc);
            this.Controls.Add(this.NhapSo);
            this.Name = "Bai3_2";
            this.Text = "Bài 4";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox NhapSo;
        private System.Windows.Forms.TextBox KetQuaDoc;
        private System.Windows.Forms.Label Nhapsolabel;
        private System.Windows.Forms.Button DocSoButton;
        private System.Windows.Forms.Button XoaButton;
        private System.Windows.Forms.Button ThoatButton;
        private System.Windows.Forms.Label label1;
    }
}