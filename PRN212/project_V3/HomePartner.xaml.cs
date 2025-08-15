using project_V3.Models;
using System.Linq;
using System.Windows;
using Microsoft.EntityFrameworkCore;

namespace project_V3
{
    /// <summary>
    /// Interaction logic for HomePartner.xaml
    /// </summary>
    public partial class HomePartner : Window
    {
        private int? partnerId;
        private readonly SwpV12Context _context;

        public HomePartner(int? partnerId)
        {
            InitializeComponent();
            _context = new SwpV12Context();
            this.partnerId = partnerId;

            if (partnerId.HasValue)
            {
               
                int completedOrdersCount = GetCompletedInboundOrderCount(partnerId.Value);
                txtCompletedOrdersCount.Text = completedOrdersCount.ToString();

                var partnerDetails = GetPartnerDetails(partnerId.Value);
                if (partnerDetails != null)
                {
                    Namepartnertxt.Text = partnerDetails.PartnerName;
                    ContactNamepartnertxt.Text = partnerDetails.ContactName;
                    Emailtxt.Text = partnerDetails.Email;
                    Phonetxt.Text = partnerDetails.PhoneNumber;
                    Addresstxt.Text = partnerDetails.Address;
                }
            }
        }

       
        private Partner GetPartnerDetails(int partnerId)
        {
            try
            {
               
                var partner = _context.Partners
                    .FirstOrDefault(p => p.PartnerId == partnerId);

                return partner; // trả về Partner hoặc null
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Error retrieving partner details: " + ex.Message);
                return null;
            }
        }

       
        private int GetCompletedInboundOrderCount(int partnerId)
        {
            try
            {
                
                int count = _context.Orders
                    .Count(o => o.PartnerId == partnerId
                                && o.OrderType == "Nhập kho"
                                && o.OrderStatus == "Hoàn thành");
                return count;
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Error counting completed inbound orders: " + ex.Message);
                return 0;
            }
        }

        
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var inboundWindow = new InboundPart(partnerId);
            inboundWindow.Show();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            var outboundWindow = new OutboundPart(partnerId);
            outboundWindow.Show();
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            var listInboundWindow = new ListinboundPart(partnerId);
            listInboundWindow.Show();
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            var listOutboundWindow = new ListOutboundPart(partnerId);
            listOutboundWindow.Show();
        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            var loginWindow = new Login();
            loginWindow.Show();
            this.Close();
        }
    }
}
