
namespace UrunStokYonetimi
{
    partial class UrunYonetimFormu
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
            this.urunBilgileriGroupBox = new System.Windows.Forms.GroupBox();
            this.urunEkleButton = new System.Windows.Forms.Button();
            this.enerjiSinifiLabel = new System.Windows.Forms.Label();
            this.hacimLabel = new System.Windows.Forms.Label();
            this.urunRengiLabel = new System.Windows.Forms.Label();
            this.modelNoLabel = new System.Windows.Forms.Label();
            this.enerjiSinifiTextBox = new System.Windows.Forms.TextBox();
            this.hacimTextBox = new System.Windows.Forms.TextBox();
            this.urunRengiTextBox = new System.Windows.Forms.TextBox();
            this.modelNoTextBox = new System.Windows.Forms.TextBox();
            this.urunAraButton = new System.Windows.Forms.Button();
            this.urunGuncelleButton = new System.Windows.Forms.Button();
            this.urunSilButton = new System.Windows.Forms.Button();
            this.modelNoAramaTextBox = new System.Windows.Forms.TextBox();
            this.modelNoAramaLabel = new System.Windows.Forms.Label();
            this.urunlerDataGridView = new System.Windows.Forms.DataGridView();
            this.tumUrunleriGetirButton = new System.Windows.Forms.Button();
            this.urunBilgileriGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.urunlerDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // urunBilgileriGroupBox
            // 
            this.urunBilgileriGroupBox.Controls.Add(this.urunEkleButton);
            this.urunBilgileriGroupBox.Controls.Add(this.enerjiSinifiLabel);
            this.urunBilgileriGroupBox.Controls.Add(this.hacimLabel);
            this.urunBilgileriGroupBox.Controls.Add(this.urunRengiLabel);
            this.urunBilgileriGroupBox.Controls.Add(this.modelNoLabel);
            this.urunBilgileriGroupBox.Controls.Add(this.enerjiSinifiTextBox);
            this.urunBilgileriGroupBox.Controls.Add(this.hacimTextBox);
            this.urunBilgileriGroupBox.Controls.Add(this.urunRengiTextBox);
            this.urunBilgileriGroupBox.Controls.Add(this.modelNoTextBox);
            this.urunBilgileriGroupBox.Location = new System.Drawing.Point(26, 26);
            this.urunBilgileriGroupBox.Name = "urunBilgileriGroupBox";
            this.urunBilgileriGroupBox.Size = new System.Drawing.Size(299, 241);
            this.urunBilgileriGroupBox.TabIndex = 0;
            this.urunBilgileriGroupBox.TabStop = false;
            this.urunBilgileriGroupBox.Text = "Ürün Ekleme";
            // 
            // urunEkleButton
            // 
            this.urunEkleButton.Location = new System.Drawing.Point(149, 192);
            this.urunEkleButton.Name = "urunEkleButton";
            this.urunEkleButton.Size = new System.Drawing.Size(120, 23);
            this.urunEkleButton.TabIndex = 8;
            this.urunEkleButton.Text = "Ekle";
            this.urunEkleButton.UseVisualStyleBackColor = true;
            this.urunEkleButton.Click += new System.EventHandler(this.UrunEkleButton_Click);
            // 
            // enerjiSinifiLabel
            // 
            this.enerjiSinifiLabel.AutoSize = true;
            this.enerjiSinifiLabel.Location = new System.Drawing.Point(26, 150);
            this.enerjiSinifiLabel.Name = "enerjiSinifiLabel";
            this.enerjiSinifiLabel.Size = new System.Drawing.Size(82, 17);
            this.enerjiSinifiLabel.TabIndex = 7;
            this.enerjiSinifiLabel.Text = "Enerji Sınıfı:";
            // 
            // hacimLabel
            // 
            this.hacimLabel.AutoSize = true;
            this.hacimLabel.Location = new System.Drawing.Point(26, 111);
            this.hacimLabel.Name = "hacimLabel";
            this.hacimLabel.Size = new System.Drawing.Size(102, 17);
            this.hacimLabel.TabIndex = 6;
            this.hacimLabel.Text = "Toplam Hacim:";
            // 
            // urunRengiLabel
            // 
            this.urunRengiLabel.AutoSize = true;
            this.urunRengiLabel.Location = new System.Drawing.Point(26, 76);
            this.urunRengiLabel.Name = "urunRengiLabel";
            this.urunRengiLabel.Size = new System.Drawing.Size(84, 17);
            this.urunRengiLabel.TabIndex = 5;
            this.urunRengiLabel.Text = "Ürün Rengi:";
            // 
            // modelNoLabel
            // 
            this.modelNoLabel.AutoSize = true;
            this.modelNoLabel.Location = new System.Drawing.Point(26, 37);
            this.modelNoLabel.Name = "modelNoLabel";
            this.modelNoLabel.Size = new System.Drawing.Size(72, 17);
            this.modelNoLabel.TabIndex = 4;
            this.modelNoLabel.Text = "Model No:";
            // 
            // enerjiSinifiTextBox
            // 
            this.enerjiSinifiTextBox.Location = new System.Drawing.Point(149, 150);
            this.enerjiSinifiTextBox.Name = "enerjiSinifiTextBox";
            this.enerjiSinifiTextBox.Size = new System.Drawing.Size(120, 22);
            this.enerjiSinifiTextBox.TabIndex = 3;
            // 
            // hacimTextBox
            // 
            this.hacimTextBox.Location = new System.Drawing.Point(149, 108);
            this.hacimTextBox.Name = "hacimTextBox";
            this.hacimTextBox.Size = new System.Drawing.Size(120, 22);
            this.hacimTextBox.TabIndex = 2;
            // 
            // urunRengiTextBox
            // 
            this.urunRengiTextBox.Location = new System.Drawing.Point(149, 71);
            this.urunRengiTextBox.Name = "urunRengiTextBox";
            this.urunRengiTextBox.Size = new System.Drawing.Size(120, 22);
            this.urunRengiTextBox.TabIndex = 1;
            // 
            // modelNoTextBox
            // 
            this.modelNoTextBox.Location = new System.Drawing.Point(149, 32);
            this.modelNoTextBox.Name = "modelNoTextBox";
            this.modelNoTextBox.Size = new System.Drawing.Size(120, 22);
            this.modelNoTextBox.TabIndex = 0;
            // 
            // urunAraButton
            // 
            this.urunAraButton.Location = new System.Drawing.Point(391, 215);
            this.urunAraButton.Name = "urunAraButton";
            this.urunAraButton.Size = new System.Drawing.Size(86, 27);
            this.urunAraButton.TabIndex = 1;
            this.urunAraButton.Text = "Ara";
            this.urunAraButton.UseVisualStyleBackColor = true;
            this.urunAraButton.Click += new System.EventHandler(this.UrunAraButton_Click);
            // 
            // urunGuncelleButton
            // 
            this.urunGuncelleButton.Location = new System.Drawing.Point(480, 215);
            this.urunGuncelleButton.Name = "urunGuncelleButton";
            this.urunGuncelleButton.Size = new System.Drawing.Size(98, 27);
            this.urunGuncelleButton.TabIndex = 2;
            this.urunGuncelleButton.Text = "Güncelleme";
            this.urunGuncelleButton.UseVisualStyleBackColor = true;
            this.urunGuncelleButton.Click += new System.EventHandler(this.UrunGuncelleButton_Click);
            // 
            // urunSilButton
            // 
            this.urunSilButton.Location = new System.Drawing.Point(584, 215);
            this.urunSilButton.Name = "urunSilButton";
            this.urunSilButton.Size = new System.Drawing.Size(86, 27);
            this.urunSilButton.TabIndex = 3;
            this.urunSilButton.Text = "Sil";
            this.urunSilButton.UseVisualStyleBackColor = true;
            this.urunSilButton.Click += new System.EventHandler(this.UrunSilButton_Click);
            // 
            // modelNoAramaTextBox
            // 
            this.modelNoAramaTextBox.Location = new System.Drawing.Point(480, 176);
            this.modelNoAramaTextBox.Name = "modelNoAramaTextBox";
            this.modelNoAramaTextBox.Size = new System.Drawing.Size(190, 22);
            this.modelNoAramaTextBox.TabIndex = 4;
            // 
            // modelNoAramaLabel
            // 
            this.modelNoAramaLabel.AutoSize = true;
            this.modelNoAramaLabel.Location = new System.Drawing.Point(394, 179);
            this.modelNoAramaLabel.Name = "modelNoAramaLabel";
            this.modelNoAramaLabel.Size = new System.Drawing.Size(72, 17);
            this.modelNoAramaLabel.TabIndex = 5;
            this.modelNoAramaLabel.Text = "Model No:";
            // 
            // urunlerDataGridView
            // 
            this.urunlerDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.urunlerDataGridView.Location = new System.Drawing.Point(26, 273);
            this.urunlerDataGridView.Name = "urunlerDataGridView";
            this.urunlerDataGridView.RowHeadersWidth = 51;
            this.urunlerDataGridView.RowTemplate.Height = 24;
            this.urunlerDataGridView.Size = new System.Drawing.Size(776, 268);
            this.urunlerDataGridView.TabIndex = 6;
            this.urunlerDataGridView.SelectionChanged += new System.EventHandler(this.UrunlerDataGridView_SelectionChanged);
            // 
            // tumUrunleriGetirButton
            // 
            this.tumUrunleriGetirButton.Location = new System.Drawing.Point(623, 558);
            this.tumUrunleriGetirButton.Name = "tumUrunleriGetirButton";
            this.tumUrunleriGetirButton.Size = new System.Drawing.Size(179, 39);
            this.tumUrunleriGetirButton.TabIndex = 7;
            this.tumUrunleriGetirButton.Text = "Tüm Ürünleri Getir";
            this.tumUrunleriGetirButton.UseVisualStyleBackColor = true;
            this.tumUrunleriGetirButton.Click += new System.EventHandler(this.TumUrunleriGetirButton_Click);
            // 
            // UrunYonetimFormu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(835, 609);
            this.Controls.Add(this.tumUrunleriGetirButton);
            this.Controls.Add(this.urunlerDataGridView);
            this.Controls.Add(this.modelNoAramaLabel);
            this.Controls.Add(this.modelNoAramaTextBox);
            this.Controls.Add(this.urunSilButton);
            this.Controls.Add(this.urunGuncelleButton);
            this.Controls.Add(this.urunAraButton);
            this.Controls.Add(this.urunBilgileriGroupBox);
            this.Name = "UrunYonetimFormu";
            this.Text = "Ürün Yönetimi";
            this.urunBilgileriGroupBox.ResumeLayout(false);
            this.urunBilgileriGroupBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.urunlerDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox urunBilgileriGroupBox;
        private System.Windows.Forms.Button urunEkleButton;
        private System.Windows.Forms.Label enerjiSinifiLabel;
        private System.Windows.Forms.Label hacimLabel;
        private System.Windows.Forms.Label urunRengiLabel;
        private System.Windows.Forms.Label modelNoLabel;
        private System.Windows.Forms.TextBox enerjiSinifiTextBox;
        private System.Windows.Forms.TextBox hacimTextBox;
        private System.Windows.Forms.TextBox urunRengiTextBox;
        private System.Windows.Forms.TextBox modelNoTextBox;
        private System.Windows.Forms.Button urunAraButton;
        private System.Windows.Forms.Button urunGuncelleButton;
        private System.Windows.Forms.Button urunSilButton;
        private System.Windows.Forms.TextBox modelNoAramaTextBox;
        private System.Windows.Forms.Label modelNoAramaLabel;
        private System.Windows.Forms.DataGridView urunlerDataGridView;
        private System.Windows.Forms.Button tumUrunleriGetirButton;
    }
}