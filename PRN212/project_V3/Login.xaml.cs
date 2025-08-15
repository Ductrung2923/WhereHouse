using project_V3.Models;
using System;
using System.Linq;
using System.Windows;

namespace project_V3
{
    public partial class Login : Window
    {
        private readonly SwpV12Context _context;

        public Login()
        {
            InitializeComponent();
            _context = new SwpV12Context();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            SingUp singUp = new SingUp();
            singUp.Show();
            this.Close();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            string username = UsernameTextBox.Text;
            string password = PasswordBox.Password;

            if (AuthenticateUser(username, password, out string role, out int? partnerId, out int? keeperId))
            {
                NavigateToHomePage(role, partnerId, keeperId);
            }
            else
            {
                MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ------------------ Authenticate via EF ------------------
        private bool AuthenticateUser(string username, string password, out string role, out int? partnerId, out int? keeperId)
        {
            role = string.Empty;
            partnerId = null;
            keeperId = null;

            try
            {
                var account = _context.Accounts
                    .Where(a => a.Username == username && a.IsActive)
                    .Select(a => new
                    {
                        a.PasswordHash,
                        a.IsPartner,
                        a.IsCenter,
                        a.PartnerId,
                        KeeperId = a.UserId
                    })
                    .FirstOrDefault();

                if (account != null && VerifyPassword(password, account.PasswordHash))
                {
                    role = account.IsPartner ? "Partner" : (account.IsCenter ? "Center" : "Keeper");
                    partnerId = account.PartnerId;
                    keeperId = account.KeeperId;
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while authenticating: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            return false;
        }

        private bool VerifyPassword(string enteredPassword, string storedHash)
        {
            // Giữ nguyên logic hiện tại
            return enteredPassword == storedHash;
        }

        private void NavigateToHomePage(string role, int? partnerId, int? keeperId)
        {
            Window nextWindow = role switch
            {
                "Partner" => new HomePartner(partnerId),
                "Center" => new HomeCenter(),
                "Keeper" => new Keeper(keeperId ?? 0),
                _ => null
            };

            if (nextWindow != null)
            {
                nextWindow.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Unknown role", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
