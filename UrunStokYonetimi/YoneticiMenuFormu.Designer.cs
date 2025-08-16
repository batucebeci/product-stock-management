
namespace UrunStokYonetimi
{
    partial class YoneticiMenuFormu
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
            this.calisanEkleButton = new System.Windows.Forms.Button();
            this.calisanCikarButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // calisanEkleButton
            // 
            this.calisanEkleButton.Location = new System.Drawing.Point(41, 35);
            this.calisanEkleButton.Name = "calisanEkleButton";
            this.calisanEkleButton.Size = new System.Drawing.Size(125, 81);
            this.calisanEkleButton.TabIndex = 0;
            this.calisanEkleButton.Text = "Çalışan Ekle";
            this.calisanEkleButton.UseVisualStyleBackColor = true;
            this.calisanEkleButton.Click += new System.EventHandler(this.CalisanEkleButton_Click);
            // 
            // calisanCikarButton
            // 
            this.calisanCikarButton.Location = new System.Drawing.Point(181, 35);
            this.calisanCikarButton.Name = "calisanCikarButton";
            this.calisanCikarButton.Size = new System.Drawing.Size(125, 81);
            this.calisanCikarButton.TabIndex = 1;
            this.calisanCikarButton.Text = "Çalışan Çıkar";
            this.calisanCikarButton.UseVisualStyleBackColor = true;
            this.calisanCikarButton.Click += new System.EventHandler(this.CalisanCikarButton_Click);
            // 
            // YoneticiMenuFormu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(349, 153);
            this.Controls.Add(this.calisanCikarButton);
            this.Controls.Add(this.calisanEkleButton);
            this.Name = "YoneticiMenuFormu";
            this.Text = "Çalışan Ekle-Çıkar Ekranı";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button calisanEkleButton;
        private System.Windows.Forms.Button calisanCikarButton;
    }
}