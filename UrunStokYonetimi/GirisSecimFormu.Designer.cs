
namespace UrunStokYonetimi
{
    partial class GirisSecimFormu
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.yoneticiGirisButton = new System.Windows.Forms.Button();
            this.calisanGirisButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // yoneticiGirisButton
            // 
            this.yoneticiGirisButton.Location = new System.Drawing.Point(43, 41);
            this.yoneticiGirisButton.Name = "yoneticiGirisButton";
            this.yoneticiGirisButton.Size = new System.Drawing.Size(123, 72);
            this.yoneticiGirisButton.TabIndex = 0;
            this.yoneticiGirisButton.Text = "Yönetici";
            this.yoneticiGirisButton.UseVisualStyleBackColor = true;
            this.yoneticiGirisButton.Click += new System.EventHandler(this.YoneticiGirisButton_Click);
            // 
            // calisanGirisButton
            // 
            this.calisanGirisButton.Location = new System.Drawing.Point(172, 41);
            this.calisanGirisButton.Name = "calisanGirisButton";
            this.calisanGirisButton.Size = new System.Drawing.Size(123, 72);
            this.calisanGirisButton.TabIndex = 1;
            this.calisanGirisButton.Text = "Çalışan";
            this.calisanGirisButton.UseVisualStyleBackColor = true;
            this.calisanGirisButton.Click += new System.EventHandler(this.CalisanGirisButton_Click);
            // 
            // GirisSecimFormu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(331, 155);
            this.Controls.Add(this.calisanGirisButton);
            this.Controls.Add(this.yoneticiGirisButton);
            this.Name = "GirisSecimFormu";
            this.Text = "Giriş";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button yoneticiGirisButton;
        private System.Windows.Forms.Button calisanGirisButton;
    }
}

