using System;
using System.Windows;

namespace StudentProfileApp
{
    public partial class ProfileWindow : Window
    {
        private readonly string _username;

        public ProfileWindow(string username)
        {
            InitializeComponent();
            _username = username;
        }

        private void ProfileWindow_Loaded(object sender, RoutedEventArgs e)
        {
            tbWelcome.Text = "Welcome, " + _username + "!";
            tbStatus.Text = "Logged in at " + DateTime.Now.ToString("hh:mm tt");
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Are you sure you want to log out?",
                "Logout", MessageBoxButton.YesNo);

            if (result == MessageBoxResult.Yes)
            {
                MainWindow mainWindow = new MainWindow();
                mainWindow.Show();
                this.Close();
            }
            else
            {
                tbStatus.Text = "Logout cancelled";
            }
        }
    }
}