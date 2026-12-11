using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace StudentProfileApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void txtUsername_TextChanged(object sender, TextChangedEventArgs e)
        {
            CheckFields();
        }

        private void pwdPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            CheckFields();
        }

        private void CheckFields()
        {
            if (txtUsername.Text != "" && pwdPassword.Password != "")
            {
                btnLogin.IsEnabled = true;
            }
            else
            {
                btnLogin.IsEnabled = false;
            }
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (txtUsername.Text == "student" && pwdPassword.Password == "wpf2026")
            {
                ProfileWindow profileWindow = new ProfileWindow(txtUsername.Text);
                profileWindow.Show();
                this.Close();
            }
            else
            {
                tbLoginStatus.Text = "Invalid username or password.";
                tbLoginStatus.Foreground = Brushes.Red;
                pwdPassword.Clear();
                pwdPassword.Focus();
            }
        }
    }
}