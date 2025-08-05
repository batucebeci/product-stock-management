
namespace UrunStokYonetimi
{
    partial class CalisanGirisFormu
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
            this.calisanBilgileriGroupBox = new System.Windows.Forms.GroupBox();
            this.calisanSifreTextBox = new System.Windows.Forms.TextBox();
            this.calisanTcTextBox = new System.Windows.Forms.TextBox();
            this.sifreLabel = new System.Windows.Forms.Label();
            this.calisanTcLabel = new System.Windows.Forms.Label();
            this.girisButton = new System.Windows.Forms.Button();
            this.calisanBilgileriGroupBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // calisanBilgileriGroupBox
            // 
            this.calisanBilgileriGroupBox.Controls.Add(this.calisanSifreTextBox);
            this.calisanBilgileriGroupBox.Controls.Add(this.calisanTcTextBox);
            this.calisanBilgileriGroupBox.Controls.Add(this.sifreLabel);
            this.calisanBilgileriGroupBox.Controls.Add(this.calisanTcLabel);
            this.calisanBilgileriGroupBox.Location = new System.Drawing.Point(42, 27);
            this.calisanBilgileriGroupBox.Name = "calisanBilgileriGroupBox";
            this.calisanBilgileriGroupBox.Size = new System.Drawing.Size(279, 141);
            this.calisanBilgileriGroupBox.TabIndex = 0;
            this.calisanBilgileriGroupBox.TabStop = false;
            this.calisanBilgileriGroupBox.Text = "Çalışan Bilgileri";
            // 
            // calisanSifreTextBox
            // 
            this.calisanSifreTextBox.Location = new System.Drawing.Point(128, 70);
            this.calisanSifreTextBox.Name = "calisanSifreTextBox";
            this.calisanSifreTextBox.Size = new System.Drawing.Size(119, 22);
            this.calisanSifreTextBox.TabIndex = 3;
            // 
            // calisanTcTextBox
            // 
            this.calisanTcTextBox.Location = new System.Drawing.Point(128, 33);
            this.calisanTcTextBox.Name = "calisanTcTextBox";
            this.calisanTcTextBox.Size = new System.Drawing.Size(119, 22);
            this.calisanTcTextBox.TabIndex = 2;
            // 
            // sifreLabel
            // 
            this.sifreLabel.AutoSize = true;
            this.sifreLabel.Location = new System.Drawing.Point(16, 70);
            this.sifreLabel.Name = "sifreLabel";
            this.sifreLabel.Size = new System.Drawing.Size(41, 17);
            this.sifreLabel.TabIndex = 1;
            this.sifreLabel.Text = "Şifre:";
            // 
            // calisanTcLabel
            // 
            this.calisanTcLabel.AutoSize = true;
            this.calisanTcLabel.Location = new System.Drawing.Point(16, 33);
            this.calisanTcLabel.Name = "calisanTcLabel";
            this.calisanTcLabel.Size = new System.Drawing.Size(106, 17);
            this.calisanTcLabel.TabIndex = 0;
            this.calisanTcLabel.Text = "Çalışan TC_No:";
            // 
            // girisButton
            // 
            this.girisButton.Location = new System.Drawing.Point(170, 174);
            this.girisButton.Name = "girisButton";
            this.girisButton.Size = new System.Drawing.Size(119, 33);
            this.girisButton.TabIndex = 4;
            this.girisButton.Text = "Giriş";
            this.girisButton.UseVisualStyleBackColor = true;
            this.girisButton.Click += new System.EventHandler(this.CalisanGirisButton_Click);
            // 
            // CalisanGirisFormu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(387, 223);
            this.Controls.Add(this.girisButton);
            this.Controls.Add(this.calisanBilgileriGroupBox);
            this.Name = "CalisanGirisFormu";
            this.Text = "Çalışan Giriş Ekranı";
            this.Load += new System.EventHandler(this.CalisanGirisFormu_Load);
            this.calisanBilgileriGroupBox.ResumeLayout(false);
            this.calisanBilgileriGroupBox.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox calisanBilgileriGroupBox;
        private System.Windows.Forms.TextBox calisanSifreTextBox;
        private System.Windows.Forms.TextBox calisanTcTextBox;
        private System.Windows.Forms.Label sifreLabel;
        private System.Windows.Forms.Label calisanTcLabel;
        private System.Windows.Forms.Button girisButton;
    }
}