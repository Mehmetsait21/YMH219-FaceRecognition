namespace FaceRecognition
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
            components = new System.ComponentModel.Container();
            btnGorselSec = new Button();
            btnKamera = new Button();
            lblDurum = new Label();
            picGoruntu = new PictureBox();
            grpEgitim = new GroupBox();
            lblEtiket = new Label();
            txtEtiket = new TextBox();
            btnOrnekEkle = new Button();
            lblOrnekler = new Label();
            lstEtiketler = new ListBox();
            btnVeriKlasoru = new Button();
            grpSonuc = new GroupBox();
            lstSonuclar = new ListBox();
            lblEsik = new Label();
            nudEsik = new NumericUpDown();
            kameraTimer = new System.Windows.Forms.Timer(components);
            statusStrip1 = new StatusStrip();
            lblBilgi = new ToolStripStatusLabel();
            ((System.ComponentModel.ISupportInitialize)picGoruntu).BeginInit();
            grpEgitim.SuspendLayout();
            grpSonuc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudEsik).BeginInit();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // btnGorselSec
            btnGorselSec.Location = new Point(12, 12);
            btnGorselSec.Name = "btnGorselSec";
            btnGorselSec.Size = new Size(130, 32);
            btnGorselSec.TabIndex = 0;
            btnGorselSec.Text = "Görüntü Seç";
            btnGorselSec.UseVisualStyleBackColor = true;
            // btnKamera
            btnKamera.Location = new Point(148, 12);
            btnKamera.Name = "btnKamera";
            btnKamera.Size = new Size(140, 32);
            btnKamera.TabIndex = 1;
            btnKamera.Text = "Kamera Başlat";
            btnKamera.UseVisualStyleBackColor = true;
            // lblDurum
            lblDurum.AutoSize = true;
            lblDurum.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDurum.Location = new Point(300, 18);
            lblDurum.Name = "lblDurum";
            lblDurum.Text = "Hazır";
            // picGoruntu
            picGoruntu.BackColor = Color.Black;
            picGoruntu.BorderStyle = BorderStyle.FixedSingle;
            picGoruntu.Location = new Point(12, 55);
            picGoruntu.Name = "picGoruntu";
            picGoruntu.Size = new Size(640, 480);
            picGoruntu.SizeMode = PictureBoxSizeMode.Zoom;
            picGoruntu.TabStop = false;
            // grpEgitim
            grpEgitim.Controls.Add(lblEtiket);
            grpEgitim.Controls.Add(txtEtiket);
            grpEgitim.Controls.Add(btnOrnekEkle);
            grpEgitim.Controls.Add(lblOrnekler);
            grpEgitim.Controls.Add(lstEtiketler);
            grpEgitim.Controls.Add(btnVeriKlasoru);
            grpEgitim.Location = new Point(670, 55);
            grpEgitim.Name = "grpEgitim";
            grpEgitim.Size = new Size(318, 300);
            grpEgitim.TabIndex = 2;
            grpEgitim.TabStop = false;
            grpEgitim.Text = "Örnek Ekle (Eğitim Verisi)";
            // lblEtiket
            lblEtiket.AutoSize = true;
            lblEtiket.Location = new Point(12, 28);
            lblEtiket.Name = "lblEtiket";
            lblEtiket.Text = "Kişi adı (etiket):";
            // txtEtiket
            txtEtiket.Location = new Point(12, 48);
            txtEtiket.Name = "txtEtiket";
            txtEtiket.Size = new Size(294, 23);
            txtEtiket.TabIndex = 0;
            // btnOrnekEkle
            btnOrnekEkle.Location = new Point(12, 80);
            btnOrnekEkle.Name = "btnOrnekEkle";
            btnOrnekEkle.Size = new Size(294, 32);
            btnOrnekEkle.TabIndex = 1;
            btnOrnekEkle.Text = "Görüntüdeki Yüzü Örnek Olarak Ekle";
            btnOrnekEkle.UseVisualStyleBackColor = true;
            // lblOrnekler
            lblOrnekler.AutoSize = true;
            lblOrnekler.Location = new Point(12, 122);
            lblOrnekler.Name = "lblOrnekler";
            lblOrnekler.Text = "Kayıtlı örnekler:";
            // lstEtiketler
            lstEtiketler.IntegralHeight = false;
            lstEtiketler.Location = new Point(12, 142);
            lstEtiketler.Name = "lstEtiketler";
            lstEtiketler.Size = new Size(294, 110);
            lstEtiketler.TabIndex = 2;
            // btnVeriKlasoru
            btnVeriKlasoru.Location = new Point(12, 258);
            btnVeriKlasoru.Name = "btnVeriKlasoru";
            btnVeriKlasoru.Size = new Size(294, 30);
            btnVeriKlasoru.TabIndex = 3;
            btnVeriKlasoru.Text = "Veri Klasörünü Aç";
            btnVeriKlasoru.UseVisualStyleBackColor = true;
            // grpSonuc
            grpSonuc.Controls.Add(lstSonuclar);
            grpSonuc.Controls.Add(lblEsik);
            grpSonuc.Controls.Add(nudEsik);
            grpSonuc.Location = new Point(670, 365);
            grpSonuc.Name = "grpSonuc";
            grpSonuc.Size = new Size(318, 170);
            grpSonuc.TabIndex = 3;
            grpSonuc.TabStop = false;
            grpSonuc.Text = "Tanıma Sonuçları";
            // lstSonuclar
            lstSonuclar.IntegralHeight = false;
            lstSonuclar.Location = new Point(12, 25);
            lstSonuclar.Name = "lstSonuclar";
            lstSonuclar.Size = new Size(294, 100);
            lstSonuclar.TabIndex = 0;
            // lblEsik
            lblEsik.AutoSize = true;
            lblEsik.Location = new Point(12, 137);
            lblEsik.Name = "lblEsik";
            lblEsik.Text = "Bilinmeyen eşiği (%):";
            // nudEsik
            nudEsik.Location = new Point(160, 134);
            nudEsik.Name = "nudEsik";
            nudEsik.Size = new Size(70, 23);
            nudEsik.TabIndex = 1;
            nudEsik.Value = 50;
            // kameraTimer
            kameraTimer.Interval = 40;
            // statusStrip1
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblBilgi });
            statusStrip1.Location = new Point(0, 548);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1000, 22);
            // lblBilgi
            lblBilgi.Name = "lblBilgi";
            lblBilgi.Text = "OpenCvSharp4 | Algılama: Haar Cascade | Tanıma: LBP histogramı + en yakın komşu";
            // Form1
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 570);
            Controls.Add(btnGorselSec);
            Controls.Add(btnKamera);
            Controls.Add(lblDurum);
            Controls.Add(picGoruntu);
            Controls.Add(grpEgitim);
            Controls.Add(grpSonuc);
            Controls.Add(statusStrip1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "OpenCV ile Yüz Algılama ve Tanıma";
            ((System.ComponentModel.ISupportInitialize)picGoruntu).EndInit();
            grpEgitim.ResumeLayout(false);
            grpEgitim.PerformLayout();
            grpSonuc.ResumeLayout(false);
            grpSonuc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudEsik).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnGorselSec;
        private Button btnKamera;
        private Label lblDurum;
        private PictureBox picGoruntu;
        private GroupBox grpEgitim;
        private Label lblEtiket;
        private TextBox txtEtiket;
        private Button btnOrnekEkle;
        private Label lblOrnekler;
        private ListBox lstEtiketler;
        private Button btnVeriKlasoru;
        private GroupBox grpSonuc;
        private ListBox lstSonuclar;
        private Label lblEsik;
        private NumericUpDown nudEsik;
        private System.Windows.Forms.Timer kameraTimer;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblBilgi;
    }
}
