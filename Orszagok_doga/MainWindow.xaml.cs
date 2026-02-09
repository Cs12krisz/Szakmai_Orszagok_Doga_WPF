using Microsoft.Win32;
using Orszagok_doga.Models;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Orszagok_doga
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Orszag> orszagok = new List<Orszag>();
        public MainWindow()
        {
            InitializeComponent();
            cmbErtek.ItemsSource = new string[2] { "Legkisebb", "Legnagyobb" };
        }

        private void miFile_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            if (openFileDialog.ShowDialog() == true)
            {
                List<string> sorok = new List<string>();
                foreach (var line in File.ReadAllLines(openFileDialog.FileName))
                {
                    if (!string.IsNullOrWhiteSpace(line))
                        sorok.Add(line.Trim());
                }

                for (int i = 0; i < sorok.Count; i += 3)
                {
                    var orszag = new Orszag()
                    {
                        Nev = sorok[i],
                        Nepesseg = int.Parse(sorok[i + 1]),
                        Kontinens = sorok[i + 2]
                    };

                    orszagok.Add(orszag);
                }

                lbxOrszagok.ItemsSource = orszagok;

            }
        }

        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            lbxOrszagok.ItemsSource = orszagok.Where(o => o.Nepesseg > 1000);
        }

        private void RadioButton_Checked_1(object sender, RoutedEventArgs e)
        {
            lbxOrszagok.ItemsSource = orszagok.Where(o => o.Nepesseg <= 1000);
        }

        private void btnKiiratas_Click(object sender, RoutedEventArgs e)
        {
            switch (cmbErtek.Text)
            {
                case "Legnagyobb":
                    var legnagyobb = orszagok.MaxBy(o => o.Nepesseg);
                    lbxOrszagok.ItemsSource = new string[] { $"{legnagyobb.Nev} {legnagyobb.Nepesseg}" };
                    break;
                case "Legkisebb":
                    var legkisebb = orszagok.MinBy(o => o.Nepesseg);
                    lbxOrszagok.ItemsSource = new string[] { $"{legkisebb.Nev} {legkisebb.Nepesseg}"  };
                    break;
            }
        }

        private void btnAtlagNep_Click(object sender, RoutedEventArgs e)
        {
            var atlag = orszagok.Average(o => o.Nepesseg) * 1000;
            MessageBox.Show($"Átlag népesség: {atlag}");
        }

        private void btnKilepes_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            EuropaiOrszagok europaiOrszagok = new EuropaiOrszagok(orszagok);
            europaiOrszagok.ShowDialog();
        }
    }
}