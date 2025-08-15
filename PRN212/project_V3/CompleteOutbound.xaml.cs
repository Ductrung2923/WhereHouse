using Microsoft.EntityFrameworkCore;
using project_V3.Models;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace project_V3
{
    /// <summary>
    /// Interaction logic for CompleteOutbound.xaml
    /// </summary>
    public partial class CompleteOutbound : Window
    {
        public CompleteOutbound()
        {
            InitializeComponent();
            LoadData();
            ListOutboundCPXDataGrid.SelectionChanged += OutboundDataGrid_SelectionChanged;
        }

        private string partnerName;
        private string contactName;
        private string phoneNumber;
        private string address;
        private string CreatedAt;

        private void LoadData()
        {
            try
            {
                using (var context = new SwpV12Context())
                {
                    var data = context.Orders
                        .Include(o => o.Product)
                        .Include(o => o.Partner)
                        .Include(o => o.Zone)
                        .Where(o => o.OrderType == "Xuất kho" && o.OrderStatus == "Hoàn thành")
                        .ToList();

                    ListOutboundCPXDataGrid.ItemsSource = data;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void OutboundDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ListOutboundCPXDataGrid.SelectedItem is Order selectedOrder)
            {
                ProductNameTextBox.Text = selectedOrder.Product?.ProductName ?? string.Empty;
                DescriptionTextBox.Text = selectedOrder.Product?.Description ?? string.Empty;
                QuantityTextBox.Text = selectedOrder.Product?.Quantity.ToString() ?? string.Empty;
                UnitPriceTextBox.Text = selectedOrder.Product?.UnitPrice.ToString() ?? string.Empty;
                IDParrtTextBox.Text = selectedOrder.PartnerId.ToString();
                IDProductTextBox.Text = selectedOrder.ProductId?.ToString() ?? string.Empty;
                nameZoneTextBox.Text = selectedOrder.Zone?.ZoneName ?? string.Empty;

                CreatedAt = selectedOrder.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss");
                partnerName = selectedOrder.Partner?.PartnerName ?? string.Empty;
                contactName = selectedOrder.Partner?.ContactName ?? string.Empty;
                phoneNumber = selectedOrder.Partner?.PhoneNumber ?? string.Empty;
                address = selectedOrder.Partner?.Address ?? string.Empty;
            }
            else
            {
                ProductNameTextBox.Clear();
                DescriptionTextBox.Clear();
                QuantityTextBox.Clear();
                UnitPriceTextBox.Clear();
                IDParrtTextBox.Clear();
                IDProductTextBox.Clear();
                nameZoneTextBox.Clear();

                CreatedAt = string.Empty;
                partnerName = string.Empty;
                contactName = string.Empty;
                phoneNumber = string.Empty;
                address = string.Empty;
            }
        }

        private void ExportBillButton_Click(object sender, RoutedEventArgs e)
        {
            string productName = ProductNameTextBox.Text;
            string description = DescriptionTextBox.Text;
            string quantity = QuantityTextBox.Text;
            string unitPrice = UnitPriceTextBox.Text;
            string Zonename = nameZoneTextBox.Text;

            Bill bill = new Bill(productName, description, quantity, unitPrice,
                                 Zonename, partnerName, contactName, phoneNumber,
                                 address, CreatedAt);
            bill.Show();
        }
    }
}
