using I2B_Dedicnost_wpf.Models;
using System.Collections.ObjectModel;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;


namespace I2B_Dedicnost_wpf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public ObservableCollection<Zvire> Zvirata { get; set; }
        public MainWindow()
        {
            Zvirata = new();
            InitializeComponent();
            DataContext = this;
            RoletkaBarev.ItemsSource = VratBarvy();

        }
        private IList<Barva> VratBarvy()
        {
            return typeof(Colors).GetProperties(BindingFlags.Public | BindingFlags.Static)
                .Where(p => p.PropertyType == typeof(Color))
                .Select(p => new Barva
                {
                    Nazev = p.Name,
                    Color = (Color)p.GetValue(null)
                })
                .OrderBy(p => p.Nazev)
                .ToList();
        }

        private void VycistitOkna()
        {
            RoletkaBarev.SelectedIndex = RoletkaDruh.SelectedIndex = -1;
            VstupJmeno.Text = VstupVek.Text = string.Empty;
        }

        private void Vytvorit(object sender, RoutedEventArgs e)
        {
            Zvire? z = VytvorZvire();
            if (z != null)
            {
                Zvirata.Add(VytvorZvire());
                VycistitOkna();
            }
        }

        private Zvire VytvorZvire()
        {
            try
            {
                string jmeno = VstupJmeno.Text;
                int vek = int.Parse(VstupVek.Text);

                if (vek <= 0 && vek > 20) throw new Exception("Věk není ve správném formátu");
                if (string.IsNullOrEmpty(jmeno)) throw new Exception("Jméno chybí");

                string druh = (RoletkaDruh.SelectedItem as ComboBoxItem).Content.ToString();
                Barva barva = RoletkaBarev.SelectedItem as Barva;

                return VytvorKonkretniZvire(jmeno, vek, druh, barva);
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
            return null;
        }

        private Zvire VytvorKonkretniZvire(string jmeno, int vek, string druh, Barva barva) => druh.Trim().ToLower() switch
        {
            "anakonda" => new Anakonda { Barva = barva, Jmeno = jmeno, Vek = vek },
            "krokodýl" => new Krokodyl { Barva = barva, Jmeno = jmeno, Vek = vek },
            "kočička" => new Kocicka { Barva = barva, Jmeno = jmeno, Vek = vek },
        };

        private void Odebrat(object sender, RoutedEventArgs e)
        {
            Zvire? vybrane = LW.SelectedItem as Zvire;
            if (vybrane != null)
            {
                Zvirata.Remove(vybrane);
            }
        }
    }
}