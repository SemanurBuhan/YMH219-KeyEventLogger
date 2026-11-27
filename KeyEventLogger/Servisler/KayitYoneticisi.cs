using System;
using System.Collections.Generic;
using System.Linq;

namespace KeyEventLogger
{
    public class KayitYoneticisi
    {
        private readonly List<TusKaydi> kayitlar = new List<TusKaydi>();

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

        public void Baslat()
        {
            if (KayitAcik) return;
            KayitAcik = true;
            DurumDegisti?.Invoke(this, EventArgs.Empty);
        }

        public void Durdur()
        {
            if (!KayitAcik) return;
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
        }
    }
}
