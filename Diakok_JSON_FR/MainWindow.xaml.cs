using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;
using System.Text.Json;
using System.Text.Encodings.Web;

namespace Diakok_JSON_FR
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Diak> diakok = new List<Diak>(); 

        public MainWindow()
        {
            InitializeComponent();
            Load();
        }

        private void Load()
        {
            try
            {
                string diakokString = File.ReadAllText("diakok.json");
                diakok = JsonSerializer.Deserialize<List<Diak>>(diakokString);
                dataGrid.ItemsSource = diakok;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba történt a diákok betöltésekor: " + ex.Message);
            }

        }

        private void hozzaadas(object sender, RoutedEventArgs e)
        {
            Diak uj = new Diak(new Nev(keresztnev.Text, vezeteknev.Text), 
                telefonszam.Text, 
                email.Text, 
                int.Parse(zsebpenz.Text), 
                TelefonTipus.Text);
            diakok.Add(uj);
            dataGrid.Items.Refresh();
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.Create(System.Text.Unicode.UnicodeRanges.All)
            };
            string fajlba = JsonSerializer.Serialize(diakok);
            File.WriteAllText("diakok.json", fajlba);
        }

        private void torles(object sender, RoutedEventArgs e)
        {
            var d = dataGrid.SelectedItem as Diak;
            diakok.Remove(d);
        }

        private void modosit(object sender, RoutedEventArgs e)
        {

        }

        private void kivalasztas(object sender, SelectionChangedEventArgs e)
        {
            if(dataGrid.SelectedItem is Diak d)
            {
                keresztnev.Text = d.név.keresztnév;
                vezeteknev.Text = d.név.vezeteknév;
                telefonszam.Text = d.telefonszám;
                email.Text = d.emailcím;
                zsebpenz.Text = d.zsebpénz.ToString();
                TelefonTipus.Text = d.telefonTípus;
            };
        }
    }
}
