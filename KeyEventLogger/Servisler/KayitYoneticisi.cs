using System;
using System.Collections.Generic;
using System.Linq;

namespace KeyEventLogger
{
    public class KayitYoneticisi
    {
        private readonly List<TusKaydi> kayitlar = new List<TusKaydi>();
        private DateTime baslamaZamani;
        private TimeSpan birikenSure;

        public event EventHandler<TusKaydi> KayitEklendi;
        public event EventHandler DurumDegisti;

        public bool KayitAcik { get; private set; }

        public IReadOnlyList<TusKaydi> Kayitlar
        {
            get { return kayitlar; }
        }

        public int ToplamTus
        {
            get { return kayitlar.Count(k => k.Olay == OlayTuru.KeyDown); }
        }

        public TimeSpan KayitSuresi
        {
            get { return KayitAcik ? birikenSure + (DateTime.Now - baslamaZamani) : birikenSure; }
        }

        public void Baslat()
        {
            if (KayitAcik) return;
            KayitAcik = true;
            baslamaZamani = DateTime.Now;
            DurumDegisti?.Invoke(this, EventArgs.Empty);
        }

        public void Durdur()
        {
            if (!KayitAcik) return;
            birikenSure += DateTime.Now - baslamaZamani;
            KayitAcik = false;
            DurumDegisti?.Invoke(this, EventArgs.Empty);
        }

        public void Ekle(TusKaydi kayit)
        {
            if (!KayitAcik) return;
            kayitlar.Add(kayit);
            KayitEklendi?.Invoke(this, kayit);
        }

        public void Temizle()
        {
            kayitlar.Clear();
            birikenSure = TimeSpan.Zero;
            baslamaZamani = DateTime.Now;
        }

        public List<KeyValuePair<string, int>> EnSikTuslar(int adet)
        {
            return kayitlar
                .Where(k => k.Olay == OlayTuru.KeyDown)
                .GroupBy(k => k.TusAdi)
                .Select(g => new KeyValuePair<string, int>(g.Key, g.Count()))
                .OrderByDescending(x => x.Value)
                .ThenBy(x => x.Key)
                .Take(adet)
                .ToList();
        }

        public List<TusKaydi> Filtrele(TimeSpan baslangic, TimeSpan bitis)
        {
            return kayitlar.Where(k => ZamanAraligindaMi(k, baslangic, bitis)).ToList();
        }

        public static bool ZamanAraligindaMi(TusKaydi kayit, TimeSpan baslangic, TimeSpan bitis)
        {
            TimeSpan saat = kayit.Zaman.TimeOfDay;
            return saat >= baslangic && saat <= bitis;
        }
    }
}
