using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using demObuv.viewPages;

namespace demObuv.mainPages
{
    /// <summary>
    /// Логика взаимодействия для authPages.xaml
    /// </summary>
    public partial class authPages : Page
    {
        public authPages()
        {
            InitializeComponent();
        }

        private void voiteBtn(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new regPages());
        }

        private void authBtn(object sender, RoutedEventArgs e)
        {
            var context = Service.Helper.GetContext();
            var user = context.Polzovatel.Where(x => x.Login == tbLogin.Text.Trim() && x.Parol == tbParol.Text.Trim()).FirstOrDefault();
            var role = context.Roli;
            if(user == null)
            {
                MessageBox.Show("Логин или пароль неправильный или поле для входа пустые!");
            }
            else if (user.rolId == 1)
            {
                NavigationService.Navigate(new viewTovariPages(user));
            }
            else if (user.rolId == 2)
            {
                NavigationService.Navigate(new moderPages(user));
            }
            else
            {
                NavigationService.Navigate(new PolzovatelPages(user));
            }
        }

        private void gostBtn(object sender, RoutedEventArgs e)
        {

        }
    }
}
