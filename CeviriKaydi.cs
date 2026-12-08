using System;

namespace TranslatorApp
{
    public class CeviriKaydi
    {
        public DateTime Tarih { get; set; } = DateTime.Now;
        public string KaynakDilKodu { get; set; } = string.Empty;
        public string HedefDilKodu { get; set; } = string.Empty;
        public string KaynakMetin { get; set; } = string.Empty;
        public string CevrilenMetin { get; set; } = string.Empty;

        public override string ToString()
        {
            string kisaKaynak = KaynakMetin.Replace("\r", " ").Replace("\n", " ");
            string kisaHedef = CevrilenMetin.Replace("\r", " ").Replace("\n", " ");

            if (kisaKaynak.Length > 35) kisaKaynak = kisaKaynak.Substring(0, 35) + "...";
            if (kisaHedef.Length > 35) kisaHedef = kisaHedef.Substring(0, 35) + "...";

            return $"[{Tarih:HH:mm:ss}] {KaynakDilKodu.ToUpperInvariant()}->{HedefDilKodu.ToUpperInvariant()} | {kisaKaynak} => {kisaHedef}";
        }
    }
}
