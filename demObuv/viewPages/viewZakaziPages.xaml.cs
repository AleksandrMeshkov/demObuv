using demObuv.Models;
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

namespace demObuv.viewPages
{
    /// <summary>
    /// Логика взаимодействия для viewZakaziPages.xaml
    /// </summary>
    public partial class viewZakaziPages : Page
    {
        public viewZakaziPages()
        {
            InitializeComponent();
            load_zakazi();
        }

        private void load_zakazi()
        {
            var context = Service.Helper.GetContext();
            var zakazi = context.Zakazi.Include("Polzovatel").Include("PunktVidachi1").Include("StatusZakaza1").Include("Tovari");
            zakaziList.ItemsSource = zakazi.ToList();
        }
    }
}
