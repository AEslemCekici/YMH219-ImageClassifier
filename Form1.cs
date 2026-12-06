using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace YMH219_ImageClassifier
{
    public partial class Form1 : Form
    {
        // ---------- Renk paleti ----------
        private static readonly Color Arkaplan = Color.FromArgb(243, 244, 248);
        private static readonly Color Kart = Color.White;
        private static readonly Color Vurgu = Color.FromArgb(79, 70, 229);
        private static readonly Color VurguAcik = Color.FromArgb(238, 242, 255);
        private static readonly Color YaziKoyu = Color.FromArgb(17, 24, 39);
        private static readonly Color YaziGri = Color.FromArgb(107, 114, 128);
        private static readonly Color Kenar = Color.FromArgb(229, 231, 235);
        private static readonly Color Yesil = Color.FromArgb(22, 163, 74);
        private static readonly Color Turuncu = Color.FromArgb(234, 88, 12);
        private static readonly Color Kirmizi = Color.FromArgb(220, 38, 38);

        private readonly GoruntuSiniflandirici siniflandirici = new();
        private readonly List<TahminSonucu> sonuclar = new();
        private readonly System.Windows.Forms.Timer tmrEgitim = new() { Interval = 1000 };
        private TahminSonucu? gosterilenSonuc;
        private DateTime egitimBaslangic;
        private bool mesgul;

        public Form1()
        {
            InitializeComponent();
            GorunumuAyarla();

            Load += Form1_Load;
            Shown += Form1_Shown;
            Paint += Form1_Paint;
            FormClosing += Form1_FormClosing;
            FormClosed += (s, e) => siniflandirici.Dispose();

            picGoruntu.Paint += PicGoruntu_Paint;
            picSkorlar.Paint += PicSkorlar_Paint;
            btnGorselSec.Click += BtnGorselSec_Click;
            btnKlasorTahmin.Click += BtnKlasorTahmin_Click;
            btnModelEgit.Click += BtnModelEgit_Click;
            btnKaydet.Click += BtnKaydet_Click;
            lvGecmis.SelectedIndexChanged += LvGecmis_SelectedIndexChanged;
            tmrEgitim.Tick += (s, e) =>
                DurumGoster($"● Model eğitiliyor... {(int)(DateTime.Now - egitimBaslangic).TotalSeconds} sn", Vurgu);

            // Sürükle-bırak ile görsel açma
            AllowDrop = true;
            picGoruntu.AllowDrop = true;
            DragEnter += Surukle_Enter;
            DragDrop += Surukle_Birak;
            picGoruntu.DragEnter += Surukle_Enter;
            picGoruntu.DragDrop += Surukle_Birak;
        }

        // =====================================================
        //  GÖRÜNÜM
        // =====================================================
        private void GorunumuAyarla()
        {
            Text = "Çiçek Sınıflandırıcı — ML.NET";
            BackColor = Arkaplan;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            DoubleBuffered = true;

            lblBaslik.Font = new Font("Segoe UI", 22f, FontStyle.Bold);
            lblBaslik.ForeColor = YaziKoyu;
            lblAltBaslik.Font = new Font("Segoe UI", 10f);
            lblAltBaslik.ForeColor = YaziGri;
            lblModelDurum.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            lblModelDurum.BackColor = Kart;

            // Kartların üzerindeki etiketler beyaz zeminli
            foreach (var lbl in new[] { lblDosya, lblSonucBaslik, lblTahmin, lblGuven, lblGecmis })
                lbl.BackColor = Kart;

            lblDosya.Font = new Font("Segoe UI", 9.5f);
            lblDosya.ForeColor = YaziGri;
            lblDosya.AutoEllipsis = true;
            lblSonucBaslik.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            lblSonucBaslik.ForeColor = YaziGri;
            lblTahmin.Font = new Font("Segoe UI", 24f, FontStyle.Bold);
            lblTahmin.ForeColor = Vurgu;
            lblGuven.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            lblGecmis.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            lblGecmis.ForeColor = YaziKoyu;

            picGoruntu.SizeMode = PictureBoxSizeMode.Zoom;
            picGoruntu.BackColor = Color.FromArgb(249, 250, 251);
            picSkorlar.BackColor = Kart;

            lvGecmis.View = View.Details;
            lvGecmis.FullRowSelect = true;
            lvGecmis.MultiSelect = false;
            lvGecmis.BorderStyle = BorderStyle.None;
            lvGecmis.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            lvGecmis.Font = new Font("Segoe UI", 9.5f);
            lvGecmis.Columns.Add("Dosya", Olcek(170));
            lvGecmis.Columns.Add("Tahmin", Olcek(100));
            lvGecmis.Columns.Add("Güven", Olcek(70));

            ButonStili(btnGorselSec, true);
            ButonStili(btnKlasorTahmin, false);
            ButonStili(btnModelEgit, false);
            ButonStili(btnKaydet, false);
        }

        private void ButonStili(Button b, bool birincil)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.UseVisualStyleBackColor = false;
            b.FlatAppearance.BorderSize = birincil ? 0 : 1;
            b.FlatAppearance.BorderColor = Kenar;
            b.FlatAppearance.MouseOverBackColor = birincil ? Color.FromArgb(67, 56, 202) : VurguAcik;
            b.FlatAppearance.MouseDownBackColor = birincil ? Color.FromArgb(55, 48, 163) : Color.FromArgb(224, 231, 255);
            b.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            b.Cursor = Cursors.Hand;

            void Renk()
            {
                if (!b.Enabled) { b.BackColor = Kenar; b.ForeColor = YaziGri; }
                else if (birincil) { b.BackColor = Vurgu; b.ForeColor = Color.White; }
                else { b.BackColor = Kart; b.ForeColor = YaziKoyu; }
            }
            Renk();
            b.EnabledChanged += (s, e) => Renk();
        }

        private int Olcek(int px) => (int)Math.Round(px * DeviceDpi / 96f);

        private void Form1_Load(object? sender, EventArgs e)
        {
            // Ekran ölçeği (%125 vb.) ne olursa olsun pencere içeriğe göre boyutlanır
            ClientSize = new Size(lvGecmis.Right + Olcek(50), btnKaydet.Bottom + Olcek(46));
            SonucuGoster(null);
            ButonlariGuncelle();
        }

        // Pencere açıldıktan sonra kayıtlı modeli arka planda yükle
        private async void Form1_Shown(object? sender, EventArgs e)
        {
            string? yol = GoruntuSiniflandirici.ModelYolunuBul();
            if (yol == null)
            {
                ModelDurumunuYaz();
                return;
            }

            MesgulAyarla(true);
            DurumGoster("● Model yükleniyor...", Vurgu);
            try
            {
                await Task.Run(() => siniflandirici.ModeliYukle(yol));
            }
            catch (Exception ex)
            {
                Hata("Model Yüklenemedi", ex.Message + "\n\n\"Modeli Eğit\" ile yeni bir model oluşturabilirsiniz.");
            }
            finally
            {
                MesgulAyarla(false);
                ModelDurumunuYaz();
            }
        }

        // Arka plandaki beyaz kartları ve durum rozetini çiz
        private void Form1_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle sol = Birlesim(picGoruntu, lblDosya, btnGorselSec, btnKlasorTahmin);
            Rectangle sag = Birlesim(lblSonucBaslik, lblTahmin, lblGuven, picSkorlar, lblGecmis, lvGecmis, btnModelEgit, btnKaydet);
            sol.Inflate(Olcek(20), Olcek(20));
            sag.Inflate(Olcek(20), Olcek(20));
            int ust = Math.Min(sol.Top, sag.Top), alt = Math.Max(sol.Bottom, sag.Bottom);
            sol = Rectangle.FromLTRB(sol.Left, ust, sol.Right, alt);
            sag = Rectangle.FromLTRB(sag.Left, ust, sag.Right, alt);

            KartCiz(g, sol, Olcek(14));
            KartCiz(g, sag, Olcek(14));

            // Durum yazısının etrafında hap şeklinde rozet
            var rozet = lblModelDurum.Bounds;
            rozet.Inflate(Olcek(12), Olcek(7));
            KartCiz(g, rozet, rozet.Height / 2f);
        }

        private static Rectangle Birlesim(params Control[] kontroller)
        {
            Rectangle r = kontroller[0].Bounds;
            foreach (var k in kontroller) r = Rectangle.Union(r, k.Bounds);
            return r;
        }

        private void KartCiz(Graphics g, Rectangle r, float yaricap)
        {
            using (var golgeYol = YuvarlakDikdortgen(new RectangleF(r.X, r.Y + 2, r.Width, r.Height), yaricap))
            using (var golge = new SolidBrush(Color.FromArgb(14, 0, 0, 0)))
                g.FillPath(golge, golgeYol);

            using var yol = YuvarlakDikdortgen(r, yaricap);
            using var dolgu = new SolidBrush(Kart);
            using var kalem = new Pen(Kenar);
            g.FillPath(dolgu, yol);
            g.DrawPath(kalem, yol);
        }

        private static GraphicsPath YuvarlakDikdortgen(RectangleF r, float yaricap)
        {
            var yol = new GraphicsPath();
            float d = Math.Max(1f, Math.Min(yaricap * 2, Math.Min(r.Width, r.Height)));
            yol.AddArc(r.X, r.Y, d, d, 180, 90);
            yol.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            yol.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            yol.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            yol.CloseFigure();
            return yol;
        }

        // Görsel yokken kesikli çerçeve ve yönlendirme yazısı
        private void PicGoruntu_Paint(object? sender, PaintEventArgs e)
        {
            if (picGoruntu.Image != null) return;

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var r = picGoruntu.ClientRectangle;
            r.Inflate(-Olcek(10), -Olcek(10));

            using (var kalem = new Pen(Color.FromArgb(199, 210, 254), 2) { DashStyle = DashStyle.Dash })
            using (var yol = YuvarlakDikdortgen(r, Olcek(12)))
                g.DrawPath(kalem, yol);

            using var buyuk = new Font("Segoe UI", 13f, FontStyle.Bold);
            using var kucuk = new Font("Segoe UI", 9.5f);
            var ustAlan = new Rectangle(r.X, r.Y + r.Height / 2 - Olcek(36), r.Width, Olcek(34));
            var altAlan = new Rectangle(r.X, ustAlan.Bottom, r.Width, Olcek(28));
            var bicim = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter;
            TextRenderer.DrawText(g, "Görseli buraya sürükleyin", buyuk, ustAlan, Vurgu, bicim);
            TextRenderer.DrawText(g, "veya \"Görsel Seç\" butonuna tıklayın  ·  jpg, png, bmp", kucuk, altAlan, YaziGri, bicim);
        }

        // Tüm sınıfların olasılıklarını çubuk grafik olarak çiz
        private void PicSkorlar_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            var alan = picSkorlar.ClientRectangle;

            using var yazi = new Font("Segoe UI", 9.5f);
            using var kalin = new Font("Segoe UI", 9.5f, FontStyle.Bold);

            if (gosterilenSonuc == null)
            {
                TextRenderer.DrawText(g, "Tüm sınıfların olasılıkları burada görünecek", yazi, alan, YaziGri,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
                return;
            }

            var skorlar = gosterilenSonuc.TumSkorlar.Take(5).ToList();
            int satirH = Math.Min(alan.Height / Math.Max(1, skorlar.Count), Olcek(36));
            int adW = alan.Width * 28 / 100;
            int yuzdeW = alan.Width * 18 / 100;
            int cubukW = alan.Width - adW - yuzdeW;
            int cubukH = Math.Max(Olcek(8), satirH / 3);

            for (int i = 0; i < skorlar.Count; i++)
            {
                var s = skorlar[i];
                bool ilk = i == 0;
                int y = i * satirH;

                TextRenderer.DrawText(g, s.GorunenAd, ilk ? kalin : yazi, new Rectangle(0, y, adW, satirH), YaziKoyu,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

                var arka = new RectangleF(adW, y + (satirH - cubukH) / 2f, cubukW - Olcek(8), cubukH);
                using (var yol = YuvarlakDikdortgen(arka, cubukH / 2f))
                using (var f = new SolidBrush(Color.FromArgb(238, 240, 244)))
                    g.FillPath(f, yol);

                if (s.Olasilik > 0.005f)
                {
                    var dolu = new RectangleF(arka.X, arka.Y, Math.Max(cubukH, arka.Width * s.Olasilik), cubukH);
                    using var yol = YuvarlakDikdortgen(dolu, cubukH / 2f);
                    using var f = new SolidBrush(ilk ? Vurgu : Color.FromArgb(165, 180, 252));
                    g.FillPath(f, yol);
                }

                TextRenderer.DrawText(g, $"%{s.Olasilik * 100:0.0}", ilk ? kalin : yazi,
                    new Rectangle(alan.Width - yuzdeW, y, yuzdeW, satirH), ilk ? Vurgu : YaziGri,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
            }
        }

        // =====================================================
        //  DURUM VE YARDIMCILAR
        // =====================================================
        private void DurumGoster(string metin, Color renk)
        {
            lblModelDurum.Text = metin;
            lblModelDurum.ForeColor = renk;
            lblModelDurum.Left = lvGecmis.Right - lblModelDurum.Width;
            lblModelDurum.Top = lblBaslik.Top + (lblBaslik.Height - lblModelDurum.Height) / 2;
            Invalidate();
        }

        private void ModelDurumunuYaz()
        {
            if (!siniflandirici.ModelHazir)
            {
                DurumGoster("● Model yok — \"Modeli Eğit\" ile oluşturun", Turuncu);
                return;
            }
            var b = siniflandirici.Bilgi;
            DurumGoster(b != null
                ? $"● Model hazır · {b.Kategoriler.Count} kategori · doğruluk %{b.Dogruluk * 100:0.0}"
                : $"● Model hazır · {siniflandirici.Etiketler.Count} kategori", Yesil);
        }

        private void MesgulAyarla(bool durum)
        {
            mesgul = durum;
            UseWaitCursor = durum;
            ButonlariGuncelle();
        }

        private void ButonlariGuncelle()
        {
            btnGorselSec.Enabled = !mesgul;
            btnKlasorTahmin.Enabled = !mesgul;
            btnModelEgit.Enabled = !mesgul;
            btnKaydet.Enabled = !mesgul && sonuclar.Count > 0;
        }

        private void Hata(string baslik, string mesaj) =>
            MessageBox.Show(this, mesaj, baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);

        // Görseli dosyayı kilitlemeden oku; geçersizse null döner
        private static Image? GorseliOku(string yol)
        {
            try
            {
                using var akis = File.OpenRead(yol);
                using var resim = Image.FromStream(akis);
                return new Bitmap(resim);
            }
            catch
            {
                return null;
            }
        }

        private void ResmiAyarla(Image? resim)
        {
            var eski = picGoruntu.Image;
            picGoruntu.Image = resim;
            eski?.Dispose();
            picGoruntu.Invalidate();
        }

        private void SonucuGoster(TahminSonucu? s)
        {
            gosterilenSonuc = s;
            if (s == null)
            {
                lblTahmin.Text = "—";
                lblTahmin.ForeColor = YaziGri;
                lblGuven.Text = "Güven: —";
                lblGuven.ForeColor = YaziGri;
            }
            else
            {
                lblTahmin.Text = s.GorunenAd;
                lblTahmin.ForeColor = Vurgu;
                string yorum = s.Guven >= 0.85f ? "Yüksek" : s.Guven >= 0.6f ? "Orta" : "Düşük — model emin değil";
                lblGuven.Text = $"Güven: %{s.Guven * 100:0.0}  ·  {yorum}";
                lblGuven.ForeColor = s.Guven >= 0.85f ? Yesil : s.Guven >= 0.6f ? Turuncu : Kirmizi;
            }
            picSkorlar.Invalidate();
        }

        private void SonucEkle(TahminSonucu s)
        {
            sonuclar.Add(s);
            var satir = new ListViewItem(new[] { s.DosyaAdi, s.GorunenAd, $"%{s.Guven * 100:0.0}" }) { Tag = s };
            lvGecmis.Items.Insert(0, satir);
            ButonlariGuncelle();
        }

        // =====================================================
        //  TEK GÖRSEL TAHMİNİ
        // =====================================================
        private void BtnGorselSec_Click(object? sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog
            {
                Title = "Bir görsel seçin",
                Filter = "Görseller (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp|Tüm dosyalar (*.*)|*.*"
            };
            if (dlg.ShowDialog(this) == DialogResult.OK)
                GorseliTahminEt(dlg.FileName);
        }

        private void GorseliTahminEt(string yol)
        {
            if (!File.Exists(yol))
            {
                Hata("Dosya Bulunamadı", "Seçilen dosya bulunamadı:\n" + yol);
                return;
            }
            if (!GoruntuSiniflandirici.DesteklenenGorselMi(yol))
            {
                Hata("Geçersiz Dosya", "Lütfen jpg, jpeg, png veya bmp uzantılı bir görsel seçin.");
                return;
            }

            var resim = GorseliOku(yol);
            if (resim == null)
            {
                Hata("Geçersiz Görsel", "Dosya açılamadı. Bozuk ya da gerçek bir görsel olmayabilir.");
                return;
            }

            ResmiAyarla(resim);
            lblDosya.Text = "Dosya: " + Path.GetFileName(yol);

            if (!siniflandirici.ModelHazir)
            {
                SonucuGoster(null);
                Hata("Model Yok", "Tahmin yapabilmek için önce \"Modeli Eğit\" ile bir model oluşturun.");
                return;
            }

            try
            {
                Cursor = Cursors.WaitCursor;
                var sonuc = siniflandirici.Tahmin(yol);
                SonucEkle(sonuc);
                SonucuGoster(sonuc);
            }
            catch (Exception ex)
            {
                SonucuGoster(null);
                Hata("Tahmin Yapılamadı", ex.Message);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void Surukle_Enter(object? sender, DragEventArgs e)
        {
            bool dosyaVar = e.Data?.GetDataPresent(DataFormats.FileDrop) == true;
            e.Effect = dosyaVar && !mesgul ? DragDropEffects.Copy : DragDropEffects.None;
        }

        private void Surukle_Birak(object? sender, DragEventArgs e)
        {
            if (e.Data?.GetData(DataFormats.FileDrop) is string[] dosyalar && dosyalar.Length > 0)
                GorseliTahminEt(dosyalar[0]);
        }

        // Geçmişte bir satıra tıklanınca o görseli ve skorlarını tekrar göster
        private void LvGecmis_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lvGecmis.SelectedItems.Count == 0) return;
            if (lvGecmis.SelectedItems[0].Tag is not TahminSonucu s || s == gosterilenSonuc) return;

            ResmiAyarla(GorseliOku(s.DosyaYolu));
            lblDosya.Text = "Dosya: " + s.DosyaAdi;
            SonucuGoster(s);
        }

        // =====================================================
        //  KLASÖRDEKİ TÜM GÖRSELLERİ TAHMİN ETME
        // =====================================================
        private async void BtnKlasorTahmin_Click(object? sender, EventArgs e)
        {
            if (!siniflandirici.ModelHazir)
            {
                Hata("Model Yok", "Tahmin yapabilmek için önce \"Modeli Eğit\" ile bir model oluşturun.");
                return;
            }

            using var dlg = new FolderBrowserDialog
            {
                Description = "Tahmin edilecek görsellerin bulunduğu klasörü seçin",
                UseDescriptionForTitle = true
            };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            List<string> dosyalar;
            try
            {
                dosyalar = Directory.GetFiles(dlg.SelectedPath)
                    .Where(GoruntuSiniflandirici.DesteklenenGorselMi)
                    .OrderBy(d => d)
                    .ToList();
            }
            catch (Exception ex)
            {
                Hata("Klasör Okunamadı", ex.Message);
                return;
            }

            if (dosyalar.Count == 0)
            {
                Hata("Görsel Bulunamadı", "Seçilen klasörde jpg, jpeg, png veya bmp dosyası yok.");
                return;
            }

            var yeniSonuclar = new List<TahminSonucu>();
            int hataliSayisi = 0;
            IProgress<int> ilerleme = new Progress<int>(i =>
                DurumGoster($"● Toplu tahmin: {i} / {dosyalar.Count}", Vurgu));

            MesgulAyarla(true);
            try
            {
                await Task.Run(() =>
                {
                    for (int i = 0; i < dosyalar.Count; i++)
                    {
                        try { yeniSonuclar.Add(siniflandirici.Tahmin(dosyalar[i])); }
                        catch { hataliSayisi++; }
                        ilerleme.Report(i + 1);
                    }
                });
            }
            finally
            {
                MesgulAyarla(false);
                ModelDurumunuYaz();
            }

            foreach (var s in yeniSonuclar) SonucEkle(s);

            if (yeniSonuclar.Count > 0)
            {
                var son = yeniSonuclar[^1];
                ResmiAyarla(GorseliOku(son.DosyaYolu));
                lblDosya.Text = "Dosya: " + son.DosyaAdi;
                SonucuGoster(son);
            }

            string ozet = string.Join("\n", yeniSonuclar
                .GroupBy(s => s.GorunenAd)
                .OrderByDescending(g => g.Count())
                .Select(g => $"• {g.Key}: {g.Count()} görsel"));

            MessageBox.Show(this,
                $"{yeniSonuclar.Count} görsel tahmin edildi." +
                (hataliSayisi > 0 ? $"\n{hataliSayisi} dosya okunamadı." : "") +
                $"\n\n{ozet}\n\nSonuçları dosyaya yazmak için \"Sonuçları Kaydet\"e tıklayın.",
                "Toplu Tahmin Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // =====================================================
        //  MODEL EĞİTİMİ
        // =====================================================
        private async void BtnModelEgit_Click(object? sender, EventArgs e)
        {
            using var dlg = new FolderBrowserDialog
            {
                Description = "Eğitim veri klasörünü seçin (her kategori ayrı alt klasörde olmalı)",
                UseDescriptionForTitle = true
            };
            if (Directory.Exists(@"C:\Veri\cicekler")) dlg.SelectedPath = @"C:\Veri\cicekler";
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            string veriKlasoru = dlg.SelectedPath;

            Dictionary<string, List<string>> veri;
            try
            {
                veri = GoruntuSiniflandirici.VeriKlasorunuOku(veriKlasoru);
            }
            catch (Exception ex)
            {
                Hata("Klasör Okunamadı", ex.Message);
                return;
            }

            if (veri.Count < 2)
            {
                Hata("Yetersiz Veri",
                    "Seçilen klasörde en az 2 kategori alt klasörü olmalı ve her birinde görsel bulunmalı.\n\n" +
                    "Örnek düzen:\ncicekler\\papatya\\*.jpg\ncicekler\\gul\\*.jpg\ncicekler\\aycicegi\\*.jpg");
                return;
            }

            string kategoriler = string.Join("\n", veri.Select(k => $"• {EtiketAdlari.Getir(k.Key)}: {k.Value.Count} görsel"));
            var cevap = MessageBox.Show(this,
                $"Şu kategorilerle model eğitilecek:\n\n{kategoriler}\n\n" +
                "Eğitim bilgisayara göre birkaç dakika sürebilir. Başlatılsın mı?",
                "Modeli Eğit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes) return;

            MesgulAyarla(true);
            egitimBaslangic = DateTime.Now;
            DurumGoster("● Model eğitiliyor... 0 sn", Vurgu);
            tmrEgitim.Start();
            try
            {
                var bilgi = await Task.Run(() => siniflandirici.Egit(veriKlasoru));
                tmrEgitim.Stop();
                ModelDurumunuYaz();
                MessageBox.Show(this,
                    "Model eğitildi ve kaydedildi.\n\n" +
                    $"Doğruluk (ayrılan %20 test verisinde): %{bilgi.Dogruluk * 100:0.0}\n" +
                    $"Görüntü sayısı: {bilgi.GoruntuSayisi}\n" +
                    $"Süre: {bilgi.SureSaniye} sn",
                    "Eğitim Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                tmrEgitim.Stop();
                ModelDurumunuYaz();
                Hata("Eğitim Başarısız", ex.Message);
            }
            finally
            {
                tmrEgitim.Stop();
                MesgulAyarla(false);
            }
        }

        // =====================================================
        //  SONUÇLARI KAYDETME
        // =====================================================
        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            if (sonuclar.Count == 0)
            {
                Hata("Kayıt Yok", "Kaydedilecek tahmin sonucu yok.");
                return;
            }

            using var dlg = new SaveFileDialog
            {
                Title = "Tahmin sonuçlarını kaydet",
                Filter = "CSV dosyası (Excel) (*.csv)|*.csv|Metin dosyası (*.txt)|*.txt",
                FileName = $"tahmin-sonuclari-{DateTime.Now:yyyyMMdd-HHmm}.csv"
            };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                IReadOnlyList<string> etiketler = siniflandirici.Etiketler.Count > 0
                    ? siniflandirici.Etiketler
                    : sonuclar.SelectMany(s => s.TumSkorlar.Select(x => x.Etiket)).Distinct().ToList();

                SonucKaydedici.Kaydet(dlg.FileName, sonuclar, etiketler);
                MessageBox.Show(this, $"{sonuclar.Count} sonuç kaydedildi:\n{dlg.FileName}",
                    "Kaydedildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Hata("Kaydedilemedi", ex.Message);
            }
        }

        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (mesgul && MessageBox.Show(this, "Bir işlem sürüyor. Yine de çıkılsın mı?", "Çıkış",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
            {
                e.Cancel = true;
                return;
            }
            tmrEgitim.Stop();
            picGoruntu.Image?.Dispose();
        }
    }
}