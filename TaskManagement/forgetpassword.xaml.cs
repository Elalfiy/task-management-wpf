using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations;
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
    /// Interaction logic for forgetpassword.xaml
    /// </summary>
    public partial class forgetpassword : Page
    {
        private string email;

        TaskEntities db = new TaskEntities();   
        public forgetpassword(string email)
        {
            InitializeComponent();

            this .email = email;    
        }

        private void Login(object sender, RoutedEventArgs e)
        {

            var user=db.Users.FirstOrDefault(x => x.Email == email);  

            if (user == null) {


                MessageBox.Show("this email not found");
                return;

            
            }

             if (newPasswordBox.Text != confirmPasswordBox.Text)
                {
                    MessageBox.Show("Passwords do not match.");
                    return;
             }

               
                user.Password_ = newPasswordBox.Text;
                db.Users.AddOrUpdate(user); 
                db.SaveChanges(); 

            MessageBox.Show("update scuss");
            NavigationService.Navigate(new LoginPage());


        }
    }
}
