using System;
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

        public AnaForm()
        {
            InitializeComponent();

            KeyDown += AnaForm_KeyDown;
            KeyUp += AnaForm_KeyUp;
            KeyPress += AnaForm_KeyPress;

            btnBaslat.Click += BtnBaslat_Click;
            btnDurdur.Click += BtnDurdur_Click;
            btnTemizle.Click += BtnTemizle_Click;
            btnKaydet.Click += BtnKaydet_Click;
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
            lstKayitlar.Items.Clear();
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

        private void TmrYanip_Tick(object sender, EventArgs e)
        {
            lblDurum.BackColor = lblDurum.BackColor == KayitRengi ? KayitRengiSoluk : KayitRengi;
        }

        private void KayitYoneticisi_KayitEklendi(object sender, TusKaydi kayit)
        {
            lstKayitlar.Items.Add(kayit);
            lstKayitlar.TopIndex = lstKayitlar.Items.Count - 1;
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
            tmrYanip.Enabled = acik;

            lblDurum.Text = acik ? "● KAYIT AÇIK" : "■ KAYIT KAPALI";
            lblDurum.BackColor = acik ? KayitRengi : Color.Gray;

            DurumCubugunuGuncelle();
        }

        private void DurumCubugunuGuncelle()
        {
            string durum = kayitYoneticisi.KayitAcik ? "Kayıt yapılıyor" : "Kayıt durduruldu";
            lblDurumCubugu.Text = string.Format("{0}  |  Listede {1} kayıt var", durum, lstKayitlar.Items.Count);
        }
    }
}
