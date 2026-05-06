using demObuv.Models;
using demObuv.viewPages;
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

namespace demObuv.crudPages
{
    /// <summary>
    /// Логика взаимодействия для addTovariPages.xaml
    /// </summary>
    public partial class addTovariPages : Page
    {
        public addTovariPages()
        {
            InitializeComponent();
            load_data();
        }

        private void load_data()
        {
            var context = Service.Helper.GetContext();
            cbKategoriya.ItemsSource = context.KategoriyaTovara.ToList();
            cbPostvka.ItemsSource = context.Postavshik.ToList();
            cbProizvoditel.ItemsSource = context.Proizvoditel.ToList();

        }

        private void addBtn(object sender, RoutedEventArgs e)
        {
            var contex = Service.Helper.GetContext();
            var tovar = new Tovari
            {
                NazvanieTovara = tbNazvanie.Text,
                Articul = tbArtikl.Text,
                EdenicaIzmereniaya = tbIzmerenie.Text,
                Cena = decimal.Parse(tbCena.Text),
                Skidka = int.Parse(tbSkidka.Text),
                KolichestvoNaSklade = int.Parse(tbKolichestvo.Text),
                OpisanieTovara = tbOpisnie.Text,
                Foto = "D:\\source\\demObuv\\demObuv\\img\\picture.png",
                KategoriyaTovara = cbKategoriya.SelectedIndex+1,
                PostavshikId = cbPostvka.SelectedIndex+1,
                ProizvoditelId = cbProizvoditel.SelectedIndex+1,
            };
            if (tovar == null)
            {
                MessageBox.Show("Не все поля заполнены или проблема с данными");
            }
            else
            {
                contex.Tovari.Add(tovar);
                contex.SaveChanges();
                MessageBox.Show("Товар добалвен");
                NavigationService.Navigate(new viewTovariPages(null));
            }

        }
    }
}
