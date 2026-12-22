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

namespace Assessment
{
    /// <summary>
    /// Interaction logic for LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        TaskEntities db = new TaskEntities();
        public LoginPage()
        {
            InitializeComponent();
        }
        private void Login(object sender, RoutedEventArgs e)
        {
            try
            {

                if (emailtext.Text == "")
                {
                    MessageBox.Show("enter the email");
                    return;
                }

                var user = db.Users.FirstOrDefault(x => x.Email == emailtext.Text);

                if (user == null)
                {
                    MessageBox.Show("email not found");
                    return;
                }

                if (user.Password_ != password.Text)
                {
                    MessageBox.Show("wrong password");
                    return;
                }

                // manager goes to the users page, employee to his tasks
                if (user.Role_ == "Manager")
                {
                    NavigationService.Navigate(new UserManagement());
                }
                else
                {
                    NavigationService.Navigate(new ViewTask(user.Name_));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void signup(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new forgetpassword(emailtext.Text));
        }
    }
}
