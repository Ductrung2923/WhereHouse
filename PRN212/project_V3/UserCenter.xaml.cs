using project_V3.Models;
using System.Linq;
using System.Windows;

namespace project_V3
{
    /// <summary>
    /// Interaction logic for UserCenter.xaml
    /// </summary>
    public partial class UserCenter : Window
    {
        private readonly SwpV12Context _context;

        public UserCenter()
        {
            InitializeComponent();
            _context = new SwpV12Context(); 
            LoadData();
        }

        private void LoadData()
        {
            try
            {
               
                var partners = _context.Partners
                    .Select(p => new
                    {
                        p.PartnerId,
                        p.PartnerName,
                        p.ContactName,
                        p.Email,
                        p.PhoneNumber,
                        p.Address
                    })
                    .ToList();

                
                listOutbound.ItemsSource = partners;
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }
    }
}
