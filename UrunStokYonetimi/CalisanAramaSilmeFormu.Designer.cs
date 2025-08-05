
namespace UrunStokYonetimi
{
    partial class CalisanAramaSilmeFormu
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
            this.calisanTcLabel = new System.Windows.Forms.Label();
            this.calisanTcAramaTextBox = new System.Windows.Forms.TextBox();
            this.calisanAraButton = new System.Windows.Forms.Button();
            this.calisanSilButton = new System.Windows.Forms.Button();
            this.calisanlarDataGridView = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.calisanlarDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // calisanTcLabel
            // 
            this.calisanTcLabel.AutoSize = true;
            this.calisanTcLabel.Location = new System.Drawing.Point(202, 40);
            this.calisanTcLabel.Name = "calisanTcLabel";
            this.calisanTcLabel.Size = new System.Drawing.Size(106, 17);
            this.calisanTcLabel.TabIndex = 0;
            this.calisanTcLabel.Text = "Çalışan TC_No:";
            // 
            // calisanTcAramaTextBox
            // 
            this.calisanTcAramaTextBox.Location = new System.Drawing.Point(326, 40);
            this.calisanTcAramaTextBox.Name = "calisanTcAramaTextBox";
            this.calisanTcAramaTextBox.Size = new System.Drawing.Size(286, 22);
            this.calisanTcAramaTextBox.TabIndex = 1;
            // 
            // calisanAraButton
            // 
            this.calisanAraButton.Location = new System.Drawing.Point(528, 83);
            this.calisanAraButton.Name = "calisanAraButton";
            this.calisanAraButton.Size = new System.Drawing.Size(84, 30);
            this.calisanAraButton.TabIndex = 2;
            this.calisanAraButton.Text = "Ara";
            this.calisanAraButton.UseVisualStyleBackColor = true;
            this.calisanAraButton.Click += new System.EventHandler(this.CalisanAraButton_Click);
            // 
            // calisanSilButton
            // 
            this.calisanSilButton.Location = new System.Drawing.Point(732, 383);
            this.calisanSilButton.Name = "calisanSilButton";
            this.calisanSilButton.Size = new System.Drawing.Size(113, 33);
            this.calisanSilButton.TabIndex = 3;
            this.calisanSilButton.Text = "Çalışan Çıkar";
            this.calisanSilButton.UseVisualStyleBackColor = true;
            this.calisanSilButton.Click += new System.EventHandler(this.CalisanSilButton_Click);
            // 
            // calisanlarDataGridView
            // 
            this.calisanlarDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.calisanlarDataGridView.Location = new System.Drawing.Point(12, 123);
            this.calisanlarDataGridView.Name = "calisanlarDataGridView";
            this.calisanlarDataGridView.RowHeadersWidth = 51;
            this.calisanlarDataGridView.RowTemplate.Height = 24;
            this.calisanlarDataGridView.Size = new System.Drawing.Size(833, 254);
            this.calisanlarDataGridView.TabIndex = 4;
            // 
            // CalisanAramaSilmeFormu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(857, 450);
            this.Controls.Add(this.calisanlarDataGridView);
            this.Controls.Add(this.calisanSilButton);
            this.Controls.Add(this.calisanAraButton);
            this.Controls.Add(this.calisanTcAramaTextBox);
            this.Controls.Add(this.calisanTcLabel);
            this.Name = "CalisanAramaSilmeFormu";
            this.Text = "Çalışan Çıkarma";
            this.Load += new System.EventHandler(this.CalisanAramaSilmeFormu_Load);
            ((System.ComponentModel.ISupportInitialize)(this.calisanlarDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label calisanTcLabel;
        private System.Windows.Forms.TextBox calisanTcAramaTextBox;
        private System.Windows.Forms.Button calisanAraButton;
        private System.Windows.Forms.Button calisanSilButton;
        private System.Windows.Forms.DataGridView calisanlarDataGridView;
    }
}