using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace TranslatorApp
{
    public class GecmisYoneticisi
    {
        private readonly List<CeviriKaydi> _kayitlar = new List<CeviriKaydi>();

        public IReadOnlyList<CeviriKaydi> Kayitlar => _kayitlar.AsReadOnly();

        public void Ekle(CeviriKaydi kayit)
        {
            _kayitlar.Insert(0, kayit);
        }

        public void Temizle()
        {
            _kayitlar.Clear();
        }

        public void DosyayaKaydet(string dosyaYolu)
        {
            if (_kayitlar.Count == 0)
                throw new InvalidOperationException("Kaydedilecek çeviri geçmişi bulunmuyor.");

            var sb = new StringBuilder();
            sb.AppendLine("=== YMH219 Çeviri Geçmişi ===");
            sb.AppendLine($"Oluşturulma Tarihi: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
            sb.AppendLine(new string('-', 50));

            foreach (var kayit in _kayitlar)
            {
                sb.AppendLine($"Tarih : {kayit.Tarih:dd.MM.yyyy HH:mm:ss}");
                sb.AppendLine($"Yön   : {kayit.KaynakDilKodu.ToUpperInvariant()} -> {kayit.HedefDilKodu.ToUpperInvariant()}");
                sb.AppendLine($"Kaynak: {kayit.KaynakMetin}");
                sb.AppendLine($"Çeviri: {kayit.CevrilenMetin}");
                sb.AppendLine(new string('-', 50));
            }

            File.WriteAllText(dosyaYolu, sb.ToString(), Encoding.UTF8);
        }
    }
}
