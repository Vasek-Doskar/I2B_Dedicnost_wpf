namespace I2B_Dedicnost_wpf.Models
{
    public class Zvire
    {
        protected int _hmotnost = 3;
        public string Jmeno { get; set; }
        public int Vek {  get; set; }
        public Barva Barva { get; set; }

        public string Druh => GetType().Name;

        public int Hmotnost => _hmotnost; // { get {return _hmotnost}; }

        public virtual string VydejZvuk()
        {
            return string.Empty;
        }

        public bool Nakrm(int hmotnost_jidla)
        {
            if (hmotnost_jidla > 0 && hmotnost_jidla < _hmotnost)
            {
                _hmotnost += hmotnost_jidla;
                return true;
            }
            return false;
        }

        public override string ToString()
        {
            return $"Zvíře typu {GetType().Name}, jménem {Jmeno} s váhou {Hmotnost} a věkem {Vek} let.";
        }

    }
}
