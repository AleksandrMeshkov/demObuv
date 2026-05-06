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
    /// Логика взаимодействия для regPages.xaml
    /// </summary>
    public partial class regPages : Page
    {
        public regPages()
        {
            InitializeComponent();
        }

        private void gostBtn(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new PolzovatelPages(null));
        }

        private void regBtn(object sender, RoutedEventArgs e)
        {
            var context = Service.Helper.GetContext();
            var user = new Polzovatel
            {
                Imya = tbName.Text,
                Familiya = tbFamiliya.Text,
                Otchestvo = tbOtchestvo.Text,
                rolId = 3,
                Login = tbLogin.Text,
                Parol = tbParol.Text,
            };

            context.Polzovatel.Add(user);
            context.SaveChanges();
            MessageBox.Show("Вы зарегестрированы!");
            NavigationService.Navigate(new PolzovatelPages(user));
        }

        private void voiteBtn(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate( new authPages());
        }
    }
}
