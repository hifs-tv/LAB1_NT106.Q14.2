namespace BTTHTUAN1
{
    partial class Bai3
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
            this.Bai3_1 = new System.Windows.Forms.Button();
            this.Bai3_2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Bai3_1
            // 
            this.Bai3_1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Bai3_1.Location = new System.Drawing.Point(149, 118);
            this.Bai3_1.Name = "Bai3_1";
            this.Bai3_1.Size = new System.Drawing.Size(222, 223);
            this.Bai3_1.TabIndex = 0;
            this.Bai3_1.Text = "Bài 3.1";
            this.Bai3_1.UseVisualStyleBackColor = true;
            this.Bai3_1.Click += new System.EventHandler(this.Bai3_1_Click);
            // 
            // Bai3_2
            // 
            this.Bai3_2.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Bai3_2.Location = new System.Drawing.Point(472, 118);
            this.Bai3_2.Name = "Bai3_2";
            this.Bai3_2.Size = new System.Drawing.Size(222, 223);
            this.Bai3_2.TabIndex = 1;
            this.Bai3_2.Text = "Bài 3.2";
            this.Bai3_2.UseVisualStyleBackColor = true;
            this.Bai3_2.Click += new System.EventHandler(this.Bai3_2_Click);
            // 
            // Bai3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Bai3_2);
            this.Controls.Add(this.Bai3_1);
            this.Name = "Bai3";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button Bai3_1;
        private System.Windows.Forms.Button Bai3_2;
    }
}