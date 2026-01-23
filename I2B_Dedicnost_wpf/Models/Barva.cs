using System.Windows.Media;


namespace I2B_Dedicnost_wpf.Models
{
    public class Barva
    {
        public string Nazev { get; set; }
        public Color Color { get; set; }
        public Brush Brush => new SolidColorBrush(Color);

        public override string? ToString()
        {
            return Nazev;
        }
    }
}
