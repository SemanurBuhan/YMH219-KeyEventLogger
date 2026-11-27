using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace KeyEventLogger
{
    public partial class AnaForm : Form
    {
        private static readonly Color KayitRengi = Color.FromArgb(220, 53, 69);
        private static readonly Color KayitRengiSoluk = Color.FromArgb(150, 30, 45);

        private readonly KayitYoneticisi kayitYoneticisi = new KayitYoneticisi();
        private bool filtreAktif;
        private TimeSpan filtreBaslangic;
        private TimeSpan filtreBitis;

        public AnaForm()
        {
            InitializeComponent();

            dtpBaslangic.Value = DateTime.Today;
            dtpBitis.Value = DateTime.Today.AddDays(1).AddSeconds(-1);

            KeyDown += AnaForm_KeyDown;
            KeyUp += AnaForm_KeyUp;
            KeyPress += AnaForm_KeyPress;

            btnBaslat.Click += BtnBaslat_Click;
            btnDurdur.Click += BtnDurdur_Click;
            btnTemizle.Click += BtnTemizle_Click;
            btnKaydet.Click += BtnKaydet_Click;
            btnFiltrele.Click += BtnFiltrele_Click;
            btnTumunuGoster.Click += BtnTumunuGoster_Click;
            tmrSure.Tick += TmrSure_Tick;
            tmrYanip.Tick += TmrYanip_Tick;

            kayitYoneticisi.KayitEklendi += KayitYoneticisi_KayitEklendi;
            kayitYoneticisi.DurumDegisti += KayitYoneticisi_DurumDegisti;

            DurumuGoster();
        }

        private void AnaForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (chkKeyDown.Checked)
                kayitYoneticisi.Ekle(TusKaydi.TusOlayindan(OlayTuru.KeyDown, e));
        }

        private void AnaForm_KeyUp(object sender, KeyEventArgs e)
        {
            if (chkKeyUp.Checked)
                kayitYoneticisi.Ekle(TusKaydi.TusOlayindan(OlayTuru.KeyUp, e));
        }

        private void AnaForm_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (chkKeyPress.Checked)
                kayitYoneticisi.Ekle(TusKaydi.KarakterOlayindan(e.KeyChar));
        }

        private void BtnBaslat_Click(object sender, EventArgs e)
        {
            kayitYoneticisi.Baslat();
            txtYazma.Focus();
        }

        private void BtnDurdur_Click(object sender, EventArgs e)
        {
            kayitYoneticisi.Durdur();
        }

        private void BtnTemizle_Click(object sender, EventArgs e)
        {
            kayitYoneticisi.Temizle();
            txtYazma.Clear();
            ListeyiYenile();
            IstatistikleriGuncelle();
            lblDurumCubugu.Text = "Kayıtlar temizlendi.";
            txtYazma.Focus();
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            if (kayitYoneticisi.Kayitlar.Count == 0)
            {
                MessageBox.Show("Kaydedilecek tuş kaydı yok.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dlgKaydet.FileName = "tus_kayitlari_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt";
            if (dlgKaydet.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                DosyaKaydedici.Kaydet(dlgKaydet.FileName, kayitYoneticisi.Kayitlar, kayitYoneticisi.ToplamTus);
                lblDurumCubugu.Text = "Kayıtlar kaydedildi: " + dlgKaydet.FileName;
                MessageBox.Show(kayitYoneticisi.Kayitlar.Count + " kayıt dosyaya kaydedildi.", "Kaydedildi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (IOException ex)
            {
                MessageBox.Show("Dosya kaydedilemedi:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("Bu klasöre kaydetme izniniz yok. Başka bir klasör seçin.", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnFiltrele_Click(object sender, EventArgs e)
        {
            filtreBaslangic = dtpBaslangic.Value.TimeOfDay;
            filtreBitis = dtpBitis.Value.TimeOfDay;

            if (filtreBaslangic > filtreBitis)
            {
                MessageBox.Show("Başlangıç saati bitiş saatinden sonra olamaz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            filtreAktif = true;
            ListeyiYenile();
        }

        private void BtnTumunuGoster_Click(object sender, EventArgs e)
        {
            filtreAktif = false;
            ListeyiYenile();
        }

        private void TmrSure_Tick(object sender, EventArgs e)
        {
            lblSure.Text = "Kayıt süresi: " + kayitYoneticisi.KayitSuresi.ToString(@"hh\:mm\:ss");
        }

        private void TmrYanip_Tick(object sender, EventArgs e)
        {
            lblDurum.BackColor = lblDurum.BackColor == KayitRengi ? KayitRengiSoluk : KayitRengi;
        }

        private void KayitYoneticisi_KayitEklendi(object sender, TusKaydi kayit)
        {
            if (!filtreAktif || KayitYoneticisi.ZamanAraligindaMi(kayit, filtreBaslangic, filtreBitis))
            {
                lstKayitlar.Items.Add(kayit);
                lstKayitlar.TopIndex = lstKayitlar.Items.Count - 1;
            }
            IstatistikleriGuncelle();
            DurumCubugunuGuncelle();
        }

        private void KayitYoneticisi_DurumDegisti(object sender, EventArgs e)
        {
            DurumuGoster();
        }

        private void DurumuGoster()
        {
            bool acik = kayitYoneticisi.KayitAcik;

            btnBaslat.Enabled = !acik;
            btnDurdur.Enabled = acik;
            tmrSure.Enabled = acik;
            tmrYanip.Enabled = acik;

            lblDurum.Text = acik ? "● KAYIT AÇIK" : "■ KAYIT KAPALI";
            lblDurum.BackColor = acik ? KayitRengi : Color.Gray;

            DurumCubugunuGuncelle();
        }

        private void ListeyiYenile()
        {
            IEnumerable<TusKaydi> gosterilecek = filtreAktif
                ? kayitYoneticisi.Filtrele(filtreBaslangic, filtreBitis)
                : (IEnumerable<TusKaydi>)kayitYoneticisi.Kayitlar;

            lstKayitlar.BeginUpdate();
            lstKayitlar.Items.Clear();
            foreach (TusKaydi kayit in gosterilecek)
                lstKayitlar.Items.Add(kayit);
            lstKayitlar.EndUpdate();

            if (lstKayitlar.Items.Count > 0)
                lstKayitlar.TopIndex = lstKayitlar.Items.Count - 1;

            DurumCubugunuGuncelle();
        }

        private void IstatistikleriGuncelle()
        {
            lblToplam.Text = "Toplam tuş: " + kayitYoneticisi.ToplamTus;
            lblSure.Text = "Kayıt süresi: " + kayitYoneticisi.KayitSuresi.ToString(@"hh\:mm\:ss");

            lstEnSik.BeginUpdate();
            lstEnSik.Items.Clear();
            int sira = 1;
            foreach (KeyValuePair<string, int> tus in kayitYoneticisi.EnSikTuslar(5))
            {
                lstEnSik.Items.Add(string.Format("{0}. {1,-10} {2,3} kez", sira, tus.Key, tus.Value));
                sira++;
            }
            lstEnSik.EndUpdate();
        }

        private void DurumCubugunuGuncelle()
        {
            string durum = kayitYoneticisi.KayitAcik ? "Kayıt yapılıyor" : "Kayıt durduruldu";
            string filtre = filtreAktif
                ? string.Format("  |  Filtre: {0:hh\\:mm\\:ss} - {1:hh\\:mm\\:ss}", filtreBaslangic, filtreBitis)
                : "";
            lblDurumCubugu.Text = string.Format("{0}  |  Listede {1} kayıt var{2}", durum, lstKayitlar.Items.Count, filtre);
        }
    }
}
