using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace KeyEventLogger
{
    public static class DosyaKaydedici
    {
        public static void Kaydet(string dosyaYolu, IReadOnlyList<TusKaydi> kayitlar, int toplamTus)
        {
            using (var yazici = new StreamWriter(dosyaYolu, false, Encoding.UTF8))
            {
                yazici.WriteLine("Key Event Logger - Tuş Kayıtları");
                yazici.WriteLine("Kaydedilme zamanı : " + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"));
                yazici.WriteLine("Toplam kayıt      : " + kayitlar.Count);
                yazici.WriteLine("Toplam tuş basma  : " + toplamTus);
                yazici.WriteLine(new string('-', 50));

                foreach (TusKaydi kayit in kayitlar)
                    yazici.WriteLine(kayit.ToString());
            }
        }
    }
}
