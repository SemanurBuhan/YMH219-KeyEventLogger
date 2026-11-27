# Key Event Logger ⌨️

Nesne Tabanlı Programlama dersi için yaptığım, klavyede basılan tuşları kaydeden bir Windows Forms uygulaması. Uygulamanın penceresi açıkken basılan tuşları, hangi saatte basıldığıyla birlikte listede gösteriyor. İstenirse bu kayıtlar .txt dosyası olarak kaydedilebiliyor.

> **Not:** Bu gerçek bir keylogger değil, ders için yapılmış eğitsel bir uygulama. Sadece kendi penceresi aktifken tuşları kaydediyor. Arka planda gizlice çalışmıyor, başka programlarda basılan tuşları görmüyor ve hiçbir yere veri göndermiyor.

## Ekran Görüntüleri

**Tuş kayıtları listesi**

<img src="screenshots/01-tus-kayitlari.png" width="700">

**Kayıt açıkken (istatistikler ve zaman filtresi)**

<img src="screenshots/02-kayit-acik.png" width="700">

## Kullanılan Teknolojiler

- C# ve .NET 10
- Windows Forms
- Visual Studio 2026
- Ek bir NuGet paketi kullanmadım.

## Nasıl Çalıştırılır?

1. Projeyi klonlayın:
   ```
   git clone https://github.com/SemanurBuhan/YMH219-KeyEventLogger.git
   ```
2. `KeyEventLogger.sln` dosyasını Visual Studio ile açın.
3. **F5** ile çalıştırın.

## Nasıl Kullanılır?

1. **Başlat** butonuna basın. Sağ üstteki gösterge kırmızı **KAYIT AÇIK** olur.
2. Yazma alanına bir şeyler yazın. Basılan her tuş saatiyle birlikte listeye eklenir.
3. Sol taraftan hangi olayların kaydedileceğini seçebilirsiniz:
   - **KeyDown:** tuşa basma
   - **KeyUp:** tuşu bırakma
   - **KeyPress:** yazılan karakter
4. **Durdur** ile kaydı durdurun, **Temizle** ile listeyi silin.
5. **TXT Olarak Kaydet** ile kayıtları bilgisayara kaydedin.

## Özellikler

- Basılan tuşlar saat (milisaniyeye kadar) ve tuş adıyla listede gösteriliyor. Shift veya Ctrl ile basılan tuşlarda bu da yanına yazılıyor.
- Başlat, Durdur ve Temizle butonları var.
- Kaydın açık mı kapalı mı olduğu sağ üstte görünüyor. Kayıt sırasında gösterge kırmızı yanıp sönüyor.
- Kayıtlar .txt dosyasına kaydedilebiliyor. Dosyanın başında kayıt tarihi ve toplam tuş sayısı da yazıyor.
- Hata kontrolleri var: Liste boşken kaydetmeye çalışınca uyarı çıkıyor, dosya kaydedilemezse program kapanmadan hata mesajı gösteriliyor.
- Ekstra olarak:
  - Toplam tuş sayısı, kayıt süresi ve en çok basılan 5 tuş gösteriliyor.
  - Kayıtlar saat aralığına göre filtrelenebiliyor.

## Kodun Yapısı

- **AnaForm:** Arayüz ve butonlar. Klavye olaylarını burada yakalıyorum.
- **Modeller/TusKaydi:** Her tuş kaydının bilgileri (saat, olay türü, tuş adı).
- **Modeller/OlayTuru:** KeyDown, KeyUp ve KeyPress seçenekleri.
- **Servisler/KayitYoneticisi:** Kayıtları tutuyor; başlatma, durdurma, istatistik ve filtreleme işlerini yapıyor.
- **Servisler/DosyaKaydedici:** Kayıtları .txt dosyasına yazıyor.

Derste gördüğümüz klavye olayları, dosya işlemleri ve hata yakalama (try-catch) konularını bu projede kullandım.

## Eksikler ve Geliştirilebilecekler

- Sadece Windows'ta çalışıyor.
- Kayıtlar program açık olduğu sürece tutuluyor. Kaydedilmeden program kapatılırsa kayıtlar siliniyor.
- Filtre sadece saate göre çalışıyor, tarih seçilemiyor.
- İleride eklemek istediklerim: kaydedilen dosyayı programda tekrar açabilme ve tuş istatistiklerini grafikle gösterme.

## Hazırlayan

- **Ad Soyad:** Semanur Buhan
- **Öğrenci No:** 250541007
- **Ders:** YMH219 Nesne Tabanlı Programlama
