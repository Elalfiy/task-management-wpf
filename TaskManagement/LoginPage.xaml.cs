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

                var user = db.Users.FirstOrDefault(x => x.Email == emailtext.Text);
            
                if (user == null)
                {

                    MessageBox.Show("email not found.");
                }
               

                if (user.Role_ == "Manager" && user.Password_ == password.Text)
                {
                    this.NavigationService.Navigate(new UserManagement());
                }
                if (user.Password_ != password.Text)
                {
                    MessageBox.Show("invaild pass ya 3m.");
                }

                else if (user.Role_ == "Employee")
                {
                    NavigationService.Navigate(new ViewTask(user.Name_));
                }

                if (emailtext.Text == "")
                {
                    MessageBox.Show("enter email ya handasa.");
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
