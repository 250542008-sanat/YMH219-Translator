namespace TranslatorApp
{
    public class DilSecenegi
    {
        public string Kod { get; }
        public string Ad { get; }

        public DilSecenegi(string kod, string ad)
        {
            Kod = kod;
            Ad = ad;
        }

        public override string ToString()
        {
            return $"{Ad} ({Kod.ToUpperInvariant()})";
        }
    }
}
