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
using demObuv.crudPages;
using System.CodeDom;

namespace demObuv.viewPages
{
    /// <summary>
    /// Логика взаимодействия для viewTovariPages.xaml
    /// </summary>
    public partial class viewTovariPages : Page
    {
        private readonly Polzovatel _currentUser;

        public viewTovariPages(Polzovatel user)
        {
            InitializeComponent();
            _currentUser = user;
            tbMyName.Text = GetUserDisplayName(user);
            loadTovari();
        }

        private static string GetUserDisplayName(Polzovatel user) //ну это какая то параша можно легче
        {
            if (user == null)
            {
                return "Гость";
            }

            var fioParts = new[] { user.Familiya, user.Imya, user.Otchestvo }
                .Where(part => !string.IsNullOrWhiteSpace(part));
            var fio = string.Join(" ", fioParts);
            return string.IsNullOrWhiteSpace(fio) ? "Гость" : fio;
        }


        private void loadTovari()
        {
            var context = Service.Helper.GetContext();
            var tovari = context.Tovari.Include("Postavshik").Include("Proizvoditel").ToList();
            tovarList.ItemsSource = tovari;
        }

        private void addBtn(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new addTovariPages());
        }

        private void delBtn(object sender, RoutedEventArgs e)
        {
            var context = Service.Helper.GetContext();
            var selectedTovar = tovarList.SelectedItem as Tovari;
            if(selectedTovar == null)
            {
                MessageBox.Show("Нужно выбрать товар для удаления!");
            }
            else
            {
                context.Tovari.Remove(selectedTovar);
                context.SaveChanges();
                MessageBox.Show("Товар удален!");
                NavigationService.Navigate(new viewTovariPages(_currentUser));
            }
        }

        private void setBtn(object sender, RoutedEventArgs e)
        {
            var selectedTovar = tovarList.SelectedItem as Tovari;
            if( selectedTovar == null)
            {
                MessageBox.Show("Для изменения нужно выбрать товар");
            }
            else
            {
                NavigationService.Navigate(new setTovariPages(selectedTovar));
            }
        }

        private void zakaziBtn(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new viewZakaziPages());
        }

        private void applyFilterAndSort(object sender, SelectionChangedEventArgs e)
        {

        }

        private void searchView(object sender, TextChangedEventArgs e)
        {
            var context = Service.Helper.GetContext();
            var searchText = SearchBox.Text.Trim().ToLower();
            var filter = context.Tovari.Where(x => string.IsNullOrEmpty(searchText) ||
            x.NazvanieTovara.ToLower().Contains(searchText) ||
            x.KategoriyaTovara1.NazvanieCategorii.ToLower().Contains(searchText) ||
            x.Proizvoditel.NazvanieProizvoditelya.ToLower().Contains(searchText)).ToList();
            tovarList.ItemsSource = filter;
        }

        private void filterOnTovari(object sender, SelectionChangedEventArgs e)
        {
           
        }

        private void SortOnCens(object sender, SelectionChangedEventArgs e)
        {
            var currentList = tovarList.ItemsSource as List<Tovari>;
            if (currentList == null) return;

            if(SortCombo.SelectedIndex == 0)
                tovarList.ItemsSource = currentList.OrderBy(x => x.Cena).ToList();
            else if( SortCombo.SelectedIndex == 1)
                tovarList.ItemsSource = currentList.OrderByDescending(x =>x.Cena).ToList();
        }
    }
}
