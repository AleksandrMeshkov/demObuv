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

namespace demObuv.mainPages
{
    /// <summary>
    /// Логика взаимодействия для PolzovatelPages.xaml
    /// </summary>
    public partial class PolzovatelPages : Page
    {
        private readonly Polzovatel _currentUser;
        public PolzovatelPages(Polzovatel user)
        {
            InitializeComponent();
            loadTovari();
            _currentUser = user;
            tbMyName.Text = GetUserDisplayName(user);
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

        private void loadTovari()
        {
            var context = Service.Helper.GetContext();
            var tovari = context.Tovari.Include("Postavshik").Include("Proizvoditel").ToList();
            tovarList.ItemsSource = tovari;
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
    }
}
