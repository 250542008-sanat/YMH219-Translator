
# YMH219-Translator

C# Windows Forms kullanılarak geliştirilmiş, dış bir çeviri web servisine (MyMemory API) `HttpClient` ile asenkron olarak bağlanan, JSON yanıtını `System.Text.Json` ile çözümleyen ve çeviri geçmişini yöneten çok dilli sözlük ve çeviri uygulaması.

## Kullanılan Teknolojiler ve API Bilgisi

- **C# / .NET Windows Forms**
- **System.Net.Http (`HttpClient`)** — Web API istekleri
- **Asenkron Programlama (`async` / `await`)** — Arayüzü bloklamadan istek yürütme
- **System.Text.Json (`JsonDocument`)** — API'den dönen JSON yanıtını çözümleme
- **Harici NuGet Paketi:** Yok (tüm bileşenler .NET standart kütüphanesi ile gelir)
- **Kullanılan Çeviri API'si:** [MyMemory Translation API](https://mymemory.translated.net/doc/spec.php) (ücretsiz, API anahtarı gerektirmez)

## Proje Mimarisi

- `DilSecenegi.cs`: Kaynak ve hedef dil seçimlerinde kullanılan dil kodu ve görünen ad modeli.
- `CeviriKaydi.cs`: Yapılan her çevirinin tarih, dil çifti, kaynak ve hedef metin bilgilerini tutan model.
- `CeviriServisi.cs`: `HttpClient` üzerinden MyMemory API'ye asenkron istek gönderen, JSON yanıtını çözümleyen ve ağ/zaman aşımı/girdi hatalarını yöneten servis sınıfı.
- `GecmisYoneticisi.cs`: Çeviri geçmişini bellekte listeleyen ve `.txt` dosyasına kaydeden yönetici sınıf.
- `Form1.cs`: Kullanıcı arayüzü, dil değiştirme, yüklenme göstergesi, pano kopyalama, geçmiş görüntüleme ve hata geri bildirimleri.

## Kurulum ve Çalıştırma Adımları

1. Depoyu bilgisayarınıza klonlayın:
   ```bash
   git clone [https://github.com/250542008-sanat/YMH219-Translator.git](https://github.com/250542008-sanat/YMH219-Translator.git)
   ```
2. `TranslatorApp.sln` dosyasını Visual Studio ile açın (veya proje klasöründe `dotnet run` çalıştırın).
3. `F5` tuşuna basarak uygulamayı başlatın (ek NuGet paketi veya API anahtarı yapılandırması gerekmez).
4. Kaynak ve hedef dili seçip metninizi yazın, ardından **Çevir** butonuna basın.

## Uygulamanın Temel Özellikleri

- **Asenkron Çok Dilli Çeviri:** 8 hazır dil (Türkçe, İngilizce, Almanca, Fransızca, İspanyolca, İtalyanca, Rusça, Arapça) arasında arayüz donmadan çeviri.
- **Tek Tıkla Dil Değiştirme (`⇄`) ve Panoya Kopyalama:** Seçili dilleri ve metinleri hızlıca yer değiştirme, sonucu tek tıkla kopyalama.
- **Çeviri Geçmişi ve Dosyaya Kaydetme:** Yapılan çevirileri listeleme, listeden tıklayarak tekrar görüntüleme ve `.txt` formatında dışa aktarma.
- **Çevrimdışı ve Hata Yönetimi:** İnternet kesintisi, zaman aşımı, boş metin, 500 karakter sınırı veya aynı dil seçimi gibi durumlarda uygulama çökmeden anlaşılır uyarılar verir.

## Ekran Görüntüleri

### Çeviri ve Geçmiş Örneği
<img width="1470" height="956" alt="Ekran Resmi 2026-12-08 19 55 05" src="https://github.com/user-attachments/assets/9f81c53f-6462-429f-a675-9180a9c5c2b0" />

<img width="1470" height="956" alt="Ekran Resmi 2026-12-08 19 55 44" src="https://github.com/user-attachments/assets/8d8ceedb-7d8f-481e-86ff-6cc72f9215ee" />

<img width="1470" height="956" alt="Ekran Resmi 2026-12-08 19 55 44" src="https://github.com/user-attachments/assets/2dfb1788-1c3a-4bf5-83fc-64f294767d50" />


### Çevrimdışı (Offline) Hata Yönetimi
<img width="1470" height="956" alt="Ekran Resmi 2026-12-08 20 16 03" src="https://github.com/user-attachments/assets/c1d8ace5-beab-474e-a880-98904faec83a" />


## Bilinen Sınırlamalar / Geliştirme Notları

- Ücretsiz MyMemory API kullanımı tek istekte 500 karakter ve günlük anonim istek kotasıyla sınırlıdır.
- Çeviri işlemi için aktif internet bağlantısı gereklidir; çevrimdışı modda yalnızca bilgilendirici hata mesajı gösterilir.

## Geliştirici

Mustafa Şahingöz - 250542008
