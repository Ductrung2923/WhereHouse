using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using project_V3.Models;
using Microsoft.EntityFrameworkCore;

namespace project_V3
{
    public partial class SingUp : Window
    {
        private readonly SwpV12Context _context;

        public SingUp()
        {
            InitializeComponent();
            _context = new SwpV12Context();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Login loginWindow = new Login();
            loginWindow.Show();
            this.Close();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            string username = UsernameTextBox.Text.Trim();
            string partnerName = NameTextBox.Text.Trim();
            string contactName = ContactNameTextBox.Text.Trim();
            string address = AddressTextBox.Text.Trim();
            string email = EmailTextBox.Text.Trim();
            string phone = PhoneNumberTextBox.Text.Trim();
            string password = PasswordBox.Password;
            string confirmPassword = ConfirmPasswordBox.Password;

            // Kiểm tra rỗng
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(partnerName) ||
                string.IsNullOrWhiteSpace(contactName) || string.IsNullOrWhiteSpace(address) ||
                string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(phone) ||
                string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(confirmPassword))
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin.");
                return;
            }

            // Kiểm tra email tồn tại
            if (_context.Accounts.Any(a => a.Email == email))
            {
                MessageBox.Show("Email đã tồn tại.");
                return;
            }

            // Kiểm tra định dạng số điện thoại
            if (!Regex.IsMatch(phone, @"^0\d{9}$"))
            {
                MessageBox.Show("Số điện thoại không đúng định dạng.");
                return;
            }

            // Kiểm tra mật khẩu
            if (password != confirmPassword)
            {
                MessageBox.Show("Mật khẩu không trùng khớp.");
                return;
            }

            // Kiểm tra username
            if (_context.Accounts.Any(a => a.Username == username))
            {
                MessageBox.Show("Tên đăng nhập đã tồn tại.");
                return;
            }

            SignUp(partnerName, contactName, email, phone, address, username, password);
        }

        private void SignUp(string partnerName, string contactName, string email, string phone, string address, string username, string password)
        {
            using var transaction = _context.Database.BeginTransaction();
            try
            {
                // Thêm Partner
                var partner = new Partner
                {
                    PartnerName = partnerName,
                    ContactName = contactName,
                    Email = email,
                    PhoneNumber = phone,
                    Address = address
                };
                _context.Partners.Add(partner);
                _context.SaveChanges();

                // Thêm Account
                var account = new Account
                {
                    Username = username,
                    PasswordHash = password,
                    Email = email,
                    PhoneNumber = phone,
                    IsPartner = true,
                    PartnerId = partner.PartnerId,
                    IsActive = false
                };
                _context.Accounts.Add(account);
                _context.SaveChanges();

                transaction.Commit();

                MessageBox.Show("*** Đăng ký thành công ***\nVui lòng chờ phê duyệt từ Center");
                ClearTextBoxes();
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                MessageBox.Show("Đăng ký thất bại: " + ex.Message);
            }
        }

        private void ClearTextBoxes()
        {
            UsernameTextBox.Clear();
            NameTextBox.Clear();
            ContactNameTextBox.Clear();
            AddressTextBox.Clear();
            EmailTextBox.Clear();
            PhoneNumberTextBox.Clear();
            PasswordBox.Clear();
            ConfirmPasswordBox.Clear();
        }
    }
}
