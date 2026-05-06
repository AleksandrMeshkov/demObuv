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
using demObuv.mainPages;
using demObuv.viewPages;

namespace demObuv.crudPages
{
    /// <summary>
    /// Логика взаимодействия для setTovariPages.xaml
    /// </summary>
    public partial class setTovariPages : Page
    {
        private readonly Tovari selectedTovar;
        public setTovariPages(Tovari tovar)
        {
            InitializeComponent();
            selectedTovar = tovar;
            load_tovar();
        }

        private void load_tovar()
        {
            var context = Service.Helper.GetContext();
            cbProizvoditel.ItemsSource = context.Proizvoditel.ToList();
            cbKategoriya.ItemsSource = context.KategoriyaTovara.ToList();
            cbPostvka.ItemsSource = context.Postavshik.ToList();

            tbArtikl.Text = selectedTovar.Articul.ToString();
            tbCena.Text = selectedTovar.Cena.ToString();
            tbIzmerenie.Text = selectedTovar.EdenicaIzmereniaya.ToString();
            tbKolichestvo.Text = selectedTovar.KolichestvoNaSklade.ToString();
            tbNazvanie.Text = selectedTovar.NazvanieTovara.ToString();
            tbOpisnie.Text = selectedTovar.OpisanieTovara.ToString();
            tbSkidka.Text = selectedTovar.Skidka.ToString();

            cbProizvoditel.SelectedValue = selectedTovar.ProizvoditelId;
            cbKategoriya.SelectedValue = selectedTovar.KategoriyaTovara;
            cbPostvka.SelectedValue = selectedTovar.PostavshikId;
        }

        private void addBtn(object sender, RoutedEventArgs e)
        {
            var context = Service.Helper.GetContext();
            var tovar = context.Tovari.FirstOrDefault(t => t.TovariId == selectedTovar.TovariId);
            tovar.Articul = tbArtikl.Text;
            tovar.Cena = decimal.Parse(tbCena.Text);
            tovar.EdenicaIzmereniaya = tbIzmerenie.Text;
            tovar.KolichestvoNaSklade = int.Parse(tbKolichestvo.Text);
            tovar.NazvanieTovara = tbNazvanie.Text;
            tovar.OpisanieTovara = tbOpisnie.Text;
            tovar.Skidka = int.Parse(tbSkidka.Text);

            tovar.ProizvoditelId = (int)cbProizvoditel.SelectedValue;
            tovar.KategoriyaTovara = (int)cbKategoriya.SelectedValue;
            tovar.PostavshikId = (int)cbPostvka.SelectedValue;


            context.SaveChanges();
            MessageBox.Show("Данные сохранены");
            NavigationService.Navigate(new viewTovariPages(null));
        }
    }
}
