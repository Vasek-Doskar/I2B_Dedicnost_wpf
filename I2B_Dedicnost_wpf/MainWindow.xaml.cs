using I2B_Dedicnost_wpf.Models;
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
        public MainWindow()
        {
            InitializeComponent();
            RoletkaBarev.ItemsSource = VratBarvy();
            
        }

        /// <summary>
        /// Získání kolekce systémových barev
        /// </summary>
        /// <returns>Vrací List přetypovaný na objekt Barva</returns>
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

        private void RoletkaBarev_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if(sender is ComboBox cb)
            {
                UkazkaBarev.Fill = (cb.SelectedItem as Barva).Brush;
            }
        }
    }
}