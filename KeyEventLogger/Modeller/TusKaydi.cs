using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace KeyEventLogger
{
    public class TusKaydi
    {
        private static readonly Dictionary<Keys, string> OzelAdlar = new Dictionary<Keys, string>
        {
            { Keys.Space, "Boşluk" },
            { Keys.Enter, "Enter" },
            { Keys.Back, "Geri Sil" },
            { Keys.Tab, "Tab" },
            { Keys.Escape, "Esc" },
            { Keys.ShiftKey, "Shift" },
            { Keys.ControlKey, "Ctrl" },
            { Keys.Menu, "Alt" },
            { Keys.Capital, "Caps Lock" },
            { Keys.Delete, "Delete" },
            { Keys.Left, "Sol Ok" },
            { Keys.Right, "Sağ Ok" },
            { Keys.Up, "Yukarı Ok" },
            { Keys.Down, "Aşağı Ok" },
            { Keys.OemPeriod, "Nokta" },
            { Keys.Oemcomma, "Virgül" }
        };

        public DateTime Zaman { get; private set; }
        public OlayTuru Olay { get; private set; }
        public string TusAdi { get; private set; }
        public string Ekler { get; private set; }

        public TusKaydi(DateTime zaman, OlayTuru olay, string tusAdi, string ekler)
        {
            Zaman = zaman;
            Olay = olay;
            TusAdi = tusAdi;
            Ekler = ekler ?? "";
        }

        public static TusKaydi TusOlayindan(OlayTuru olay, KeyEventArgs e)
        {
            string ekler = "";
            bool degistiriciTus = e.KeyCode == Keys.ShiftKey || e.KeyCode == Keys.ControlKey || e.KeyCode == Keys.Menu;
            if (!degistiriciTus)
            {
                var liste = new List<string>();
                if (e.Control) liste.Add("Ctrl");
                if (e.Alt) liste.Add("Alt");
                if (e.Shift) liste.Add("Shift");
                ekler = string.Join("+", liste);
            }
            return new TusKaydi(DateTime.Now, olay, TusAdiBul(e.KeyCode), ekler);
        }

        public static TusKaydi KarakterOlayindan(char karakter)
        {
            return new TusKaydi(DateTime.Now, OlayTuru.KeyPress, KarakterAdi(karakter), "");
        }

        private static string TusAdiBul(Keys tus)
        {
            string ad;
            if (OzelAdlar.TryGetValue(tus, out ad)) return ad;
            if (tus >= Keys.D0 && tus <= Keys.D9) return ((int)(tus - Keys.D0)).ToString();
            if (tus >= Keys.NumPad0 && tus <= Keys.NumPad9) return "Num " + (int)(tus - Keys.NumPad0);
            return tus.ToString();
        }

        private static string KarakterAdi(char karakter)
        {
            if (karakter == ' ') return "' ' (boşluk)";
            if (karakter == '\r') return "Enter";
            if (karakter == '\b') return "Geri Sil";
            if (char.IsControl(karakter)) return "Kontrol karakteri (" + (int)karakter + ")";
            return "'" + karakter + "'";
        }

        public override string ToString()
        {
            string ek = Ekler.Length > 0 ? "  (" + Ekler + ")" : "";
            return string.Format("[{0:HH:mm:ss.fff}]  {1,-8}  {2}{3}", Zaman, Olay, TusAdi, ek);
        }
    }
}
