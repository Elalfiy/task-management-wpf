using System;
using System.Data.Entity;
using System.Data.Entity.Migrations;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Assessment
{
    /// <summary>
    /// Interaction logic for UserManagement.xaml
    /// </summary>
    public partial class UserManagement : Page
    {
        TaskEntities db = new TaskEntities();
        public UserManagement()
        {
            InitializeComponent();
            TaskDG.ItemsSource = db.Tasks.Include(x => x.User)
            .Select(x => new { x.User.Email, x.TaskID, x.Title, x.Description_, x.Status_ }).ToList();
        }

        private void Add(object sender, RoutedEventArgs e)
        {
            try
            {

                var user = db.Users.FirstOrDefault(x => x.Email == emailtext.Text);
                if (user == null)
                {
                    MessageBox.Show("Enter invald eamil");

                }

                if (titletext.Text == "" || descriptiontext.Text == "" || emailtext.Text == "")
                {
                    MessageBox.Show("all fields  requir");
                    return;
                }

                Task task = new Task
                {
                    Title = titletext.Text,
                    Description_ = descriptiontext.Text,
                    Status_ = "Pending",
                    TaskUserID = user.UserID
                };

                db.Tasks.Add(task);
                db.SaveChanges();

                TaskDG.ItemsSource = db.Tasks.Include(x => x.User)
                    .Select(x => new { x.User.Email, x.TaskID, x.Title, x.Description_, x.Status_ })
                    .ToList();

                MessageBox.Show("Added Succe");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Edit(object sender, RoutedEventArgs e)
        {
            try
            {


                var id = int.Parse(taskidtext.Text);
                var task = db.Tasks.FirstOrDefault(x => x.TaskID == id);
                if (taskidtext.Text == "")
                {
                    MessageBox.Show("enter task ID.");
                }
                if (task == null)
                {
                    MessageBox.Show("task not found.");
                }


                task.Title = titletext.Text;
                task.Description_ = descriptiontext.Text;
                task.Status_ = combo.Text;


                var user = db.Users.FirstOrDefault(x => x.Email == emailtext.Text);
                if (user != null)
                {
                    task.TaskUserID = user.UserID;
                }
                else
                {
                    MessageBox.Show("User with the new email not found.");
                    return;
                }


                db.Tasks.AddOrUpdate(task);
                db.SaveChanges();

                TaskDG.ItemsSource = db.Tasks.Include(x => x.User)
                    .Select(x => new { x.User.Email, x.TaskID, x.Title, x.Description_, x.Status_ })
                    .ToList();

                MessageBox.Show("updated Succes");

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Delete(object sender, RoutedEventArgs e)
        {
            try
            {

                var id = int.Parse(taskidtext.Text);
                var task = db.Tasks.FirstOrDefault(x => x.TaskID == id);

                if (taskidtext.Text == "")
                {
                    MessageBox.Show("Enter Task ID.");
                }

                if (task == null)
                {
                    MessageBox.Show("Task not found.");
                }


                db.Tasks.Remove(task);
                db.SaveChanges();

                TaskDG.ItemsSource = db.Tasks.Include(x => x.User)
                    .Select(x => new { x.User.Email, x.TaskID, x.Title, x.Description_, x.Status_ })
                    .ToList();



                MessageBox.Show("Deleted Success");
            }


            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void combo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

            if (combo.SelectedItem != null)
            {

                string selectedStatus = (combo.SelectedItem as ComboBoxItem).Content.ToString();


                var filteredTasks = db.Tasks.Include(x => x.User)
                    .Where(x => x.Status_ == selectedStatus)
                    .Select(x => new { x.User.Email, x.TaskID, x.Title, x.Description_, x.Status_ })
                    .ToList();

                TaskDG.ItemsSource = filteredTasks;


                if (filteredTasks.Count == 0)
                {
                    MessageBox.Show("No tasks found for the selected status.");
                }
            }
            else
            {

                MessageBox.Show("Please select a status.");
            }
        }
    }
}
