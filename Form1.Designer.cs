namespace YMH219_ImageClassifier
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblBaslik = new Label();
            lblAltBaslik = new Label();
            lblModelDurum = new Label();
            picGoruntu = new PictureBox();
            lblDosya = new Label();
            btnGorselSec = new Button();
            btnKlasorTahmin = new Button();
            lblSonucBaslik = new Label();
            lblTahmin = new Label();
            lblGuven = new Label();
            picSkorlar = new PictureBox();
            lblGecmis = new Label();
            lvGecmis = new ListView();
            btnModelEgit = new Button();
            btnKaydet = new Button();
            ((System.ComponentModel.ISupportInitialize)picGoruntu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picSkorlar).BeginInit();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Location = new Point(30, 15);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(110, 15);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Çiçek Sınıflandırıcı";
            // 
            // lblAltBaslik
            // 
            lblAltBaslik.AutoSize = true;
            lblAltBaslik.Location = new Point(32, 60);
            lblAltBaslik.Name = "lblAltBaslik";
            lblAltBaslik.Size = new Size(190, 15);
            lblAltBaslik.TabIndex = 1;
            lblAltBaslik.Text = "ML.NET ile görüntü sınıflandırma";
            // 
            // lblModelDurum
            // 
            lblModelDurum.AutoSize = true;
            lblModelDurum.Location = new Point(570, 30);
            lblModelDurum.Name = "lblModelDurum";
            lblModelDurum.Size = new Size(120, 15);
            lblModelDurum.TabIndex = 2;
            lblModelDurum.Text = "Model yükleniyor...";
            // 
            // picGoruntu
            // 
            picGoruntu.Location = new Point(40, 110);
            picGoruntu.Name = "picGoruntu";
            picGoruntu.Size = new Size(460, 380);
            picGoruntu.TabIndex = 3;
            picGoruntu.TabStop = false;
            // 
            // lblDosya
            // 
            lblDosya.Location = new Point(40, 500);
            lblDosya.Name = "lblDosya";
            lblDosya.Size = new Size(460, 25);
            lblDosya.TabIndex = 4;
            lblDosya.Text = "Henüz görsel seçilmedi";
            // 
            // btnGorselSec
            // 
            btnGorselSec.Location = new Point(40, 535);
            btnGorselSec.Name = "btnGorselSec";
            btnGorselSec.Size = new Size(220, 40);
            btnGorselSec.TabIndex = 5;
            btnGorselSec.Text = "Görsel Seç";
            btnGorselSec.UseVisualStyleBackColor = true;
            // 
            // btnKlasorTahmin
            // 
            btnKlasorTahmin.Location = new Point(280, 535);
            btnKlasorTahmin.Name = "btnKlasorTahmin";
            btnKlasorTahmin.Size = new Size(220, 40);
            btnKlasorTahmin.TabIndex = 6;
            btnKlasorTahmin.Text = "Klasörü Tahmin Et";
            btnKlasorTahmin.UseVisualStyleBackColor = true;
            // 
            // lblSonucBaslik
            // 
            lblSonucBaslik.AutoSize = true;
            lblSonucBaslik.Location = new Point(570, 110);
            lblSonucBaslik.Name = "lblSonucBaslik";
            lblSonucBaslik.Size = new Size(50, 15);
            lblSonucBaslik.TabIndex = 7;
            lblSonucBaslik.Text = "TAHMİN";
            // 
            // lblTahmin
            // 
            lblTahmin.Location = new Point(570, 135);
            lblTahmin.Name = "lblTahmin";
            lblTahmin.Size = new Size(360, 50);
            lblTahmin.TabIndex = 8;
            lblTahmin.Text = "—";
            // 
            // lblGuven
            // 
            lblGuven.Location = new Point(570, 190);
            lblGuven.Name = "lblGuven";
            lblGuven.Size = new Size(360, 25);
            lblGuven.TabIndex = 9;
            lblGuven.Text = "Güven: —";
            // 
            // picSkorlar
            // 
            picSkorlar.Location = new Point(570, 225);
            picSkorlar.Name = "picSkorlar";
            picSkorlar.Size = new Size(360, 120);
            picSkorlar.TabIndex = 10;
            picSkorlar.TabStop = false;
            // 
            // lblGecmis
            // 
            lblGecmis.AutoSize = true;
            lblGecmis.Location = new Point(570, 360);
            lblGecmis.Name = "lblGecmis";
            lblGecmis.Size = new Size(85, 15);
            lblGecmis.TabIndex = 11;
            lblGecmis.Text = "Son tahminler";
            // 
            // lvGecmis
            // 
            lvGecmis.Location = new Point(570, 385);
            lvGecmis.Name = "lvGecmis";
            lvGecmis.Size = new Size(360, 120);
            lvGecmis.TabIndex = 12;
            lvGecmis.UseCompatibleStateImageBehavior = false;
            // 
            // btnModelEgit
            // 
            btnModelEgit.Location = new Point(570, 535);
            btnModelEgit.Name = "btnModelEgit";
            btnModelEgit.Size = new Size(175, 40);
            btnModelEgit.TabIndex = 13;
            btnModelEgit.Text = "Modeli Eğit";
            btnModelEgit.UseVisualStyleBackColor = true;
            // 
            // btnKaydet
            // 
            btnKaydet.Location = new Point(755, 535);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(175, 40);
            btnKaydet.TabIndex = 14;
            btnKaydet.Text = "Sonuçları Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 621);
            Controls.Add(lblBaslik);
            Controls.Add(lblAltBaslik);
            Controls.Add(lblModelDurum);
            Controls.Add(picGoruntu);
            Controls.Add(lblDosya);
            Controls.Add(btnGorselSec);
            Controls.Add(btnKlasorTahmin);
            Controls.Add(lblSonucBaslik);
            Controls.Add(lblTahmin);
            Controls.Add(lblGuven);
            Controls.Add(picSkorlar);
            Controls.Add(lblGecmis);
            Controls.Add(lvGecmis);
            Controls.Add(btnModelEgit);
            Controls.Add(btnKaydet);
            Name = "Form1";
            Text = "Çiçek Sınıflandırıcı";
            ((System.ComponentModel.ISupportInitialize)picGoruntu).EndInit();
            ((System.ComponentModel.ISupportInitialize)picSkorlar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Label lblAltBaslik;
        private Label lblModelDurum;
        private PictureBox picGoruntu;
        private Label lblDosya;
        private Button btnGorselSec;
        private Button btnKlasorTahmin;
        private Label lblSonucBaslik;
        private Label lblTahmin;
        private Label lblGuven;
        private PictureBox picSkorlar;
        private Label lblGecmis;
        private ListView lvGecmis;
        private Button btnModelEgit;
        private Button btnKaydet;
    }
}