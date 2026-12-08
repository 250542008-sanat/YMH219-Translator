using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace TranslatorApp
{
    public partial class Form1 : Form
    {
        private readonly CeviriServisi _ceviriServisi = new CeviriServisi();
        private readonly GecmisYoneticisi _gecmisYoneticisi = new GecmisYoneticisi();

        private ComboBox _cmbKaynakDil = null!;
        private ComboBox _cmbHedefDil = null!;
        private Button _btnDegistir = null!;
        private Button _btnCevir = null!;
        private Button _btnTemizle = null!;
        private Button _btnKopyala = null!;
        private Button _btnGecmisKaydet = null!;
        private Button _btnGecmisTemizle = null!;
        private TextBox _txtKaynak = null!;
        private TextBox _txtHedef = null!;
        private ListBox _lstGecmis = null!;
        private Label _lblDurum = null!;
        private ProgressBar _pbYukleniyor = null!;

        public Form1()
        {
            InitializeComponent();
            ArayuzuOlustur();
            DilleriYukle();
        }

        private void ArayuzuOlustur()
        {
            Text = "YMH219 - Çok Dilli Sözlük ve Çeviri Uygulaması";
            ClientSize = new Size(840, 520);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.FromArgb(245, 247, 250);

            var lblKaynakDil = new Label
            {
                Text = "Kaynak Dil:",
                Location = new Point(20, 14),
                Size = new Size(150, 20),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };

            _cmbKaynakDil = new ComboBox
            {
                Location = new Point(20, 36),
                Size = new Size(210, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10f)
            };

            _btnDegistir = new Button
            {
                Text = "⇄",
                Location = new Point(242, 35),
                Size = new Size(46, 30),
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            _btnDegistir.Click += BtnDegistir_Click;

            var lblHedefDil = new Label
            {
                Text = "Hedef Dil:",
                Location = new Point(300, 14),
                Size = new Size(150, 20),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };

            _cmbHedefDil = new ComboBox
            {
                Location = new Point(300, 36),
                Size = new Size(210, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10f)
            };

            _btnCevir = new Button
            {
                Text = "Çevir",
                Location = new Point(530, 33),
                Size = new Size(145, 34),
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            _btnCevir.Click += BtnCevir_Click;

            _btnTemizle = new Button
            {
                Text = "Temizle",
                Location = new Point(685, 33),
                Size = new Size(135, 34),
                Font = new Font("Segoe UI", 10f),
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            _btnTemizle.Click += BtnTemizle_Click;

            var lblKaynakMetin = new Label
            {
                Text = "Çevrilecek Metin:",
                Location = new Point(20, 82),
                Size = new Size(200, 20),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };

            _txtKaynak = new TextBox
            {
                Location = new Point(20, 106),
                Size = new Size(390, 182),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Segoe UI", 10.5f),
                PlaceholderText = "Çevirmek istediğiniz metni buraya yazın..."
            };

            var lblHedefMetin = new Label
            {
                Text = "Çeviri Sonucu:",
                Location = new Point(430, 82),
                Size = new Size(200, 20),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };

            _btnKopyala = new Button
            {
                Text = "Sonucu Kopyala",
                Location = new Point(695, 76),
                Size = new Size(125, 25),
                Font = new Font("Segoe UI", 8.5f),
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            _btnKopyala.Click += BtnKopyala_Click;

            _txtHedef = new TextBox
            {
                Location = new Point(430, 106),
                Size = new Size(390, 182),
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 10.5f)
            };

            _lblDurum = new Label
            {
                Text = "Hazır. Metin girip Çevir butonuna basın.",
                Location = new Point(20, 300),
                Size = new Size(610, 24),
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(51, 65, 85)
            };

            _pbYukleniyor = new ProgressBar
            {
                Location = new Point(640, 302),
                Size = new Size(180, 18),
                Style = ProgressBarStyle.Marquee,
                MarqueeAnimationSpeed = 25,
                Visible = false
            };

            var lblGecmis = new Label
            {
                Text = "Çeviri Geçmişi (tıklayarak kutulara yükleyin):",
                Location = new Point(20, 338),
                Size = new Size(360, 22),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };

            _btnGecmisKaydet = new Button
            {
                Text = "Geçmişi Kaydet (.txt)",
                Location = new Point(520, 333),
                Size = new Size(155, 28),
                Font = new Font("Segoe UI", 9f),
                BackColor = Color.FromArgb(22, 163, 74),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            _btnGecmisKaydet.Click += BtnGecmisKaydet_Click;

            _btnGecmisTemizle = new Button
            {
                Text = "Geçmişi Temizle",
                Location = new Point(685, 333),
                Size = new Size(135, 28),
                Font = new Font("Segoe UI", 9f),
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            _btnGecmisTemizle.Click += BtnGecmisTemizle_Click;

            _lstGecmis = new ListBox
            {
                Location = new Point(20, 368),
                Size = new Size(800, 134),
                Font = new Font("Consolas", 9.5f)
            };
            _lstGecmis.SelectedIndexChanged += LstGecmis_SelectedIndexChanged;

            Controls.AddRange(new Control[]
            {
                lblKaynakDil, _cmbKaynakDil, _btnDegistir,
                lblHedefDil, _cmbHedefDil, _btnCevir, _btnTemizle,
                lblKaynakMetin, _txtKaynak, lblHedefMetin, _btnKopyala, _txtHedef,
                _lblDurum, _pbYukleniyor,
                lblGecmis, _btnGecmisKaydet, _btnGecmisTemizle, _lstGecmis
            });
        }

        private void DilleriYukle()
        {
            var diller = CeviriServisi.VarsayilanDilleriGetir();

            _cmbKaynakDil.Items.AddRange(diller.ToArray());
            _cmbHedefDil.Items.AddRange(diller.ToArray());

            _cmbKaynakDil.SelectedIndex = 0;
            _cmbHedefDil.SelectedIndex = 1;
        }

        private void BtnDegistir_Click(object? sender, EventArgs e)
        {
            int eskiKaynak = _cmbKaynakDil.SelectedIndex;
            _cmbKaynakDil.SelectedIndex = _cmbHedefDil.SelectedIndex;
            _cmbHedefDil.SelectedIndex = eskiKaynak;

            if (!string.IsNullOrWhiteSpace(_txtHedef.Text))
            {
                string gecici = _txtKaynak.Text;
                _txtKaynak.Text = _txtHedef.Text;
                _txtHedef.Text = gecici;
            }
        }

        private async void BtnCevir_Click(object? sender, EventArgs e)
        {
            if (_cmbKaynakDil.SelectedItem is not DilSecenegi kaynakDil ||
                _cmbHedefDil.SelectedItem is not DilSecenegi hedefDil)
            {
                MessageBox.Show("Lütfen kaynak ve hedef dili seçin.", "Eksik Seçim", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string kaynakMetin = _txtKaynak.Text.Trim();

            try
            {
                IslemDurumunuAyarla(true, "API'ye bağlanılıyor ve metin çevriliyor...");

                string sonuc = await _ceviriServisi.CevirAsync(kaynakMetin, kaynakDil.Kod, hedefDil.Kod);
                _txtHedef.Text = sonuc;

                var yeniKayit = new CeviriKaydi
                {
                    Tarih = DateTime.Now,
                    KaynakDilKodu = kaynakDil.Kod,
                    HedefDilKodu = hedefDil.Kod,
                    KaynakMetin = kaynakMetin,
                    CevrilenMetin = sonuc
                };

                _gecmisYoneticisi.Ekle(yeniKayit);
                GecmisListesiniYenile();

                _lblDurum.ForeColor = Color.FromArgb(22, 163, 74);
                _lblDurum.Text = $"Çeviri tamamlandı ({kaynakDil.Ad} -> {hedefDil.Ad}).";
            }
            catch (ArgumentException ex)
            {
                _lblDurum.ForeColor = Color.FromArgb(202, 138, 4);
                _lblDurum.Text = ex.Message;
                MessageBox.Show(ex.Message, "Girdi Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                _lblDurum.ForeColor = Color.FromArgb(220, 38, 38);
                _lblDurum.Text = "Hata: " + ex.Message;
                MessageBox.Show(ex.Message, "Çeviri / Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                IslemDurumunuAyarla(false, null);
            }
        }

        private void IslemDurumunuAyarla(bool calisiyor, string? mesaj)
        {
            _btnCevir.Enabled = !calisiyor;
            _btnDegistir.Enabled = !calisiyor;
            _cmbKaynakDil.Enabled = !calisiyor;
            _cmbHedefDil.Enabled = !calisiyor;
            _pbYukleniyor.Visible = calisiyor;

            if (mesaj != null)
            {
                _lblDurum.ForeColor = Color.FromArgb(37, 99, 235);
                _lblDurum.Text = mesaj;
            }
        }

        private void BtnTemizle_Click(object? sender, EventArgs e)
        {
            _txtKaynak.Clear();
            _txtHedef.Clear();
            _lblDurum.ForeColor = Color.FromArgb(51, 65, 85);
            _lblDurum.Text = "Alanlar temizlendi.";
        }

        private void BtnKopyala_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtHedef.Text))
            {
                MessageBox.Show("Kopyalanacak çeviri sonucu bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Clipboard.SetText(_txtHedef.Text);
            _lblDurum.ForeColor = Color.FromArgb(22, 163, 74);
            _lblDurum.Text = "Çeviri sonucu panoya kopyalandı.";
        }

        private void GecmisListesiniYenile()
        {
            _lstGecmis.Items.Clear();
            foreach (var kayit in _gecmisYoneticisi.Kayitlar)
            {
                _lstGecmis.Items.Add(kayit);
            }
        }

        private void LstGecmis_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_lstGecmis.SelectedItem is not CeviriKaydi secili)
                return;

            _txtKaynak.Text = secili.KaynakMetin;
            _txtHedef.Text = secili.CevrilenMetin;

            DilSeciminiAyarla(_cmbKaynakDil, secili.KaynakDilKodu);
            DilSeciminiAyarla(_cmbHedefDil, secili.HedefDilKodu);
        }

        private static void DilSeciminiAyarla(ComboBox combo, string dilKodu)
        {
            var eslesen = combo.Items.Cast<DilSecenegi>()
                .FirstOrDefault(d => string.Equals(d.Kod, dilKodu, StringComparison.OrdinalIgnoreCase));

            if (eslesen != null)
                combo.SelectedItem = eslesen;
        }

        private void BtnGecmisKaydet_Click(object? sender, EventArgs e)
        {
            if (_gecmisYoneticisi.Kayitlar.Count == 0)
            {
                MessageBox.Show("Kaydedilecek çeviri geçmişi henüz yok.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Title = "Çeviri Geçmişini Kaydet",
                Filter = "Metin Dosyası (*.txt)|*.txt",
                FileName = $"ceviri_gecmisi_{DateTime.Now:yyyyMMdd_HHmm}.txt"
            };

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                _gecmisYoneticisi.DosyayaKaydet(dialog.FileName);
                _lblDurum.ForeColor = Color.FromArgb(22, 163, 74);
                _lblDurum.Text = "Geçmiş dosyaya kaydedildi: " + dialog.FileName;
                MessageBox.Show("Çeviri geçmişi başarıyla kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dosya kaydedilirken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnGecmisTemizle_Click(object? sender, EventArgs e)
        {
            _gecmisYoneticisi.Temizle();
            GecmisListesiniYenile();
            _lblDurum.ForeColor = Color.FromArgb(51, 65, 85);
            _lblDurum.Text = "Çeviri geçmişi temizlendi.";
        }
    }
}
