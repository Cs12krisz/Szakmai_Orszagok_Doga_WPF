using Microsoft.Win32;
using Orszagok_doga.Models;
using System;
using System.Collections.Generic;
using System.IO;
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
using System.Windows.Shapes;

namespace Orszagok_doga
{
    /// <summary>
    /// Interaction logic for EuropaiOrszagok.xaml
    /// </summary>
    public partial class EuropaiOrszagok : Window
    {
        List<Orszag> _orszagok = null;
        public EuropaiOrszagok()
        {
            InitializeComponent();
        }

        public EuropaiOrszagok(object orszagok)
        {
            InitializeComponent();
            _orszagok = orszagok as List<Orszag>;
            lbxEuropaiak.ItemsSource = _orszagok.Where(o => o.Kontinens == "Európa");

        }

        private void lbxEuropaiak_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {

            SaveFileDialog saveFileDialog = new SaveFileDialog();
                if (saveFileDialog.ShowDialog() == true)
                {
                    StreamWriter streamWriter = new StreamWriter(saveFileDialog.FileName);
                    foreach (var item in lbxEuropaiak.ItemsSource)
                    {
                        streamWriter.WriteLine(item);
                    }
                    streamWriter.Close();
                }
            
        }

        private void lbxEuropaiak_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
           
        }
    }
}
