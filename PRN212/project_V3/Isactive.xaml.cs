using project_V3.Models;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace project_V3
{
    /// <summary>
    /// Interaction logic for Isactive.xaml
    /// </summary>
    public partial class Isactive : Window
    {
        private readonly SwpV12Context _context;

        public Isactive()
        {
            InitializeComponent();
            _context = new SwpV12Context();
            LoadData();
            isactivetaGrid.SelectionChanged += IsactivetaGrid_SelectionChanged;
        }

        private void LoadData()
        {
            try
            {
                var inactiveAccounts = _context.Accounts
                    .Where(a => a.IsActive == false)
                    .Select(a => new
                    {
                        a.UserId,
                        a.Username,
                        a.Email,
                        a.PhoneNumber,
                        PartnerID = a.PartnerId,
                        PartnerName = a.Partner != null ? a.Partner.PartnerName : "",
                        ContactName = a.Partner != null ? a.Partner.ContactName : "",
                        Address = a.Partner != null ? a.Partner.Address : ""
                    })
                    .ToList();

                isactivetaGrid.ItemsSource = inactiveAccounts;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}");
            }
        }

        private void IsactivetaGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (isactivetaGrid.SelectedItem is null)
            {
                ClearForm();
                return;
            }

            dynamic selected = isactivetaGrid.SelectedItem;

            UserIDTextBox.Text = selected.UserId.ToString();
            EmailTextBox.Text = selected.Email;
            AddreessTextBox.Text = selected.Address;
            PartnerNameTextBox.Text = selected.PartnerName;
            ContactNameTextBox.Text = selected.ContactName;
            UserNameTextBox.Text = selected.Username;
            NumberPhoneTextBox.Text = selected.PhoneNumber;
        }

        private void ClearForm()
        {
            UserIDTextBox.Text = "";
            EmailTextBox.Text = "";
            AddreessTextBox.Text = "";
            PartnerNameTextBox.Text = "";
            ContactNameTextBox.Text = "";
            UserNameTextBox.Text = "";
            NumberPhoneTextBox.Text = "";
        }

        private void UpdateAccountStatus(int userId)
        {
            try
            {
                var account = _context.Accounts.FirstOrDefault(a => a.UserId == userId);
                if (account != null)
                {
                    account.IsActive = true;
                    _context.SaveChanges();
                    MessageBox.Show("Duyệt Account thành công");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật trạng thái tài khoản: " + ex.Message);
            }
        }

        private void DeleteAccountStatus(int userId)
        {
            try
            {
                var account = _context.Accounts.FirstOrDefault(a => a.UserId == userId);
                if (account != null)
                {
                    _context.Accounts.Remove(account);
                    _context.SaveChanges();
                    MessageBox.Show("Từ chối Account thành công");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa tài khoản: " + ex.Message);
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(UserIDTextBox.Text, out int userId))
            {
                UpdateAccountStatus(userId);
                LoadData();
                ClearForm();
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(UserIDTextBox.Text, out int userId))
            {
                DeleteAccountStatus(userId);
                LoadData();
                ClearForm();
            }
        }
    }
}
