using Microsoft.EntityFrameworkCore;
using project_V3.Models;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace project_V3
{
    public partial class ConfirmOutbound : Window
    {
        private readonly SwpV12Context _context;

        public ConfirmOutbound()
        {
            InitializeComponent();
            _context = new SwpV12Context();
            LoadData();
            ListOutboundCPXDataGrid.SelectionChanged += OutboundDataGrid_SelectionChanged;
        }

        private void LoadData()
        {
            try
            {
                var data = _context.Orders
                    .Include(o => o.Product)
                    .Where(o => o.OrderType == "Xuất kho" && o.OrderStatus == "Chờ phê duyệt")
                    .Select(o => new
                    {
                        o.OrderId,
                        o.PartnerId,
                        o.ProductId,
                        ProductName = o.Product != null ? o.Product.ProductName : string.Empty,
                        Description = o.Product != null ? o.Product.Description : string.Empty,
                        Quantity = o.Product != null ? o.Product.Quantity : 0,
                        UnitPrice = o.Product != null ? o.Product.UnitPrice : 0,
                        o.OrderType,
                        o.OrderStatus,
                        o.CreatedAt,
                        o.UpdatedAt,
                        o.ZoneId
                    })
                    .ToList();

                ListOutboundCPXDataGrid.ItemsSource = data;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void OutboundDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedItem = ListOutboundCPXDataGrid.SelectedItem;
            if (selectedItem != null)
            {
                dynamic row = selectedItem;

                ProductNameTextBox.Text = row.ProductName?.ToString() ?? string.Empty;
                DescriptionTextBox.Text = row.Description?.ToString() ?? string.Empty;
                QuantityTextBox.Text = row.Quantity?.ToString() ?? string.Empty;
                UnitPriceTextBox.Text = row.UnitPrice?.ToString() ?? string.Empty;
                IDParrtTextBox.Text = row.PartnerId?.ToString() ?? string.Empty;
                IDProductTextBox.Text = row.ProductId?.ToString() ?? string.Empty;
                ZoneTextBox.Text = row.ZoneId?.ToString() ?? string.Empty;
            }
            else
            {
                ProductNameTextBox.Clear();
                DescriptionTextBox.Clear();
                QuantityTextBox.Clear();
                UnitPriceTextBox.Clear();
                IDParrtTextBox.Clear();
                IDProductTextBox.Clear();
                ZoneTextBox.Clear();
            }
        }

        private void UpdateOrderStatus(int productID, string newOrderStatus)
        {
            try
            {
                var orders = _context.Orders
                    .Where(o => o.ProductId == productID)
                    .ToList();

                foreach (var order in orders)
                {
                    order.OrderStatus = newOrderStatus;
                }

                _context.SaveChanges();

                MessageBox.Show("Order status updated successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(IDProductTextBox.Text, out int productID))
            {
                string newOrderStatus = "Đã Phê duyệt";
                UpdateOrderStatus(productID, newOrderStatus);
                LoadData();
                IDParrtTextBox.Clear();
                IDProductTextBox.Clear();
                ZoneTextBox.Clear();
            }
            else
            {
                MessageBox.Show("Invalid Product ID");
            }
        }
    }
}
