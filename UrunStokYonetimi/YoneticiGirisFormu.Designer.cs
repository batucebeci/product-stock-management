
namespace UrunStokYonetimi
{
    partial class YoneticiGirisFormu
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
            this.yoneticiBilgileriGroupBox = new System.Windows.Forms.GroupBox();
            this.yoneticiSifreTextBox = new System.Windows.Forms.TextBox();
            this.yoneticiTcTextBox = new System.Windows.Forms.TextBox();
            this.sifreLabel = new System.Windows.Forms.Label();
            this.yoneticiTcLabel = new System.Windows.Forms.Label();
            this.girisButton = new System.Windows.Forms.Button();
            this.yoneticiBilgileriGroupBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // yoneticiBilgileriGroupBox
            // 
            this.yoneticiBilgileriGroupBox.Controls.Add(this.yoneticiSifreTextBox);
            this.yoneticiBilgileriGroupBox.Controls.Add(this.yoneticiTcTextBox);
            this.yoneticiBilgileriGroupBox.Controls.Add(this.sifreLabel);
            this.yoneticiBilgileriGroupBox.Controls.Add(this.yoneticiTcLabel);
            this.yoneticiBilgileriGroupBox.Location = new System.Drawing.Point(32, 23);
            this.yoneticiBilgileriGroupBox.Name = "yoneticiBilgileriGroupBox";
            this.yoneticiBilgileriGroupBox.Size = new System.Drawing.Size(323, 155);
            this.yoneticiBilgileriGroupBox.TabIndex = 0;
            this.yoneticiBilgileriGroupBox.TabStop = false;
            this.yoneticiBilgileriGroupBox.Text = "Yönetici Bilgileri";
            // 
            // yoneticiSifreTextBox
            // 
            this.yoneticiSifreTextBox.Location = new System.Drawing.Point(156, 84);
            this.yoneticiSifreTextBox.Name = "yoneticiSifreTextBox";
            this.yoneticiSifreTextBox.Size = new System.Drawing.Size(129, 22);
            this.yoneticiSifreTextBox.TabIndex = 3;
            // 
            // yoneticiTcTextBox
            // 
            this.yoneticiTcTextBox.Location = new System.Drawing.Point(156, 47);
            this.yoneticiTcTextBox.Name = "yoneticiTcTextBox";
            this.yoneticiTcTextBox.Size = new System.Drawing.Size(129, 22);
            this.yoneticiTcTextBox.TabIndex = 2;
            // 
            // sifreLabel
            // 
            this.sifreLabel.AutoSize = true;
            this.sifreLabel.Location = new System.Drawing.Point(18, 84);
            this.sifreLabel.Name = "sifreLabel";
            this.sifreLabel.Size = new System.Drawing.Size(41, 17);
            this.sifreLabel.TabIndex = 1;
            this.sifreLabel.Text = "Şifre:";
            // 
            // yoneticiTcLabel
            // 
            this.yoneticiTcLabel.AutoSize = true;
            this.yoneticiTcLabel.Location = new System.Drawing.Point(18, 47);
            this.yoneticiTcLabel.Name = "yoneticiTcLabel";
            this.yoneticiTcLabel.Size = new System.Drawing.Size(110, 17);
            this.yoneticiTcLabel.TabIndex = 0;
            this.yoneticiTcLabel.Text = "Yönetici TC_No:";
            // 
            // girisButton
            // 
            this.girisButton.Location = new System.Drawing.Point(188, 184);
            this.girisButton.Name = "girisButton";
            this.girisButton.Size = new System.Drawing.Size(129, 30);
            this.girisButton.TabIndex = 1;
            this.girisButton.Text = "Giriş";
            this.girisButton.UseVisualStyleBackColor = true;
            this.girisButton.Click += new System.EventHandler(this.YoneticiGirisButton_Click);
            // 
            // YoneticiGirisFormu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(395, 248);
            this.Controls.Add(this.girisButton);
            this.Controls.Add(this.yoneticiBilgileriGroupBox);
            this.Name = "YoneticiGirisFormu";
            this.Text = "Yönetici Giriş Ekranı";
            this.Load += new System.EventHandler(this.YoneticiGirisFormu_Load);
            this.yoneticiBilgileriGroupBox.ResumeLayout(false);
            this.yoneticiBilgileriGroupBox.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox yoneticiBilgileriGroupBox;
        private System.Windows.Forms.TextBox yoneticiSifreTextBox;
        private System.Windows.Forms.TextBox yoneticiTcTextBox;
        private System.Windows.Forms.Label sifreLabel;
        private System.Windows.Forms.Label yoneticiTcLabel;
        private System.Windows.Forms.Button girisButton;
    }
}