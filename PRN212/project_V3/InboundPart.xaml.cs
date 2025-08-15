using project_V3.Models;
using System;
using System.Windows;

namespace project_V3
{
    /// <summary>
    /// Interaction logic for InboundPart.xaml
    /// </summary>
    public partial class InboundPart : Window
    {
        private int? partnerId;
        private readonly SwpV12Context _context;

        public InboundPart(int? partnerId)
        {
            InitializeComponent();
            _context = new SwpV12Context();
            this.partnerId = partnerId;

            if (partnerId.HasValue)
            {
                IDpartner.Text = partnerId.Value.ToString();
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (!partnerId.HasValue)
            {
                MessageBox.Show("Partner ID không hợp lệ.");
                return;
            }

            try
            {
                int Partner = partnerId.Value;
                string orderType = "Nhập kho";
                string orderStatus = "Chờ phê duyệt";

                string productName = txtProductName.Text;
                string description = txtDescription.Text;
                int quantity = int.Parse(txtQuantity.Text);
                decimal unitPrice = decimal.Parse(txtUnitPrice.Text); // fix: decimal

                // Gọi hai hàm Insert
                InsertOrders(Partner, orderType, orderStatus);
                InsertProduct(productName, description, quantity, unitPrice);

                MessageBox.Show("Order and product inserted successfully.");

                // Reset form
                txtProductName.Text = "";
                txtDescription.Text = "";
                txtQuantity.Text = "";
                txtUnitPrice.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inserting order/product: " + ex.Message);
            }
        }

        
        public void InsertOrders(int partnerID, string orderType, string orderStatus)
        {
            try
            {
                var order = new Order
                {
                    PartnerId = partnerID,
                    OrderType = orderType,
                    OrderStatus = orderStatus,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = null
                };
                _context.Orders.Add(order);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inserting orders: " + ex.Message);
            }
        }
        
        // ------------------ Insert Product ------------------
        public void InsertProduct(string productName, string description, int quantity, decimal unitPrice)
        {
            try
            {
                var product = new Product
                {
                    ProductName = productName,
                    Description = description,
                    Quantity = quantity,
                    UnitPrice = unitPrice
                };
                _context.Products.Add(product);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inserting product: " + ex.Message);
            }
        }
    }
}
