using project_V3.Models;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace project_V3
{
    /// <summary>
    /// Interaction logic for updateZoneIn.xaml
    /// </summary>
    public partial class updateZoneIn : Window
    {
        private readonly SwpV12Context _context;

        public updateZoneIn()
        {
            InitializeComponent();
            _context = new SwpV12Context();

            LoadData();
            LoadWarehouseZones();
            ListInboundCPXDataGrid.SelectionChanged += OutboundDataGrid_SelectionChanged;
        }

        private void LoadData()
        {
            try
            {
                var orders = _context.Orders
                    .Where(o => o.OrderType == "Nhập kho" && o.OrderStatus == "Chờ phê duyệt")
                    .Select(o => new
                    {
                        o.OrderId,
                        o.PartnerId,
                        o.ProductId,
                        ProductName = o.Product.ProductName,
                        o.Product.Description,
                        o.Product.Quantity,
                        o.Product.UnitPrice,
                        o.OrderType,
                        o.OrderStatus,
                        o.CreatedAt,
                        o.UpdatedAt,
                        o.ZoneId
                    })
                    .ToList();

                ListInboundCPXDataGrid.ItemsSource = orders;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void OutboundDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ListInboundCPXDataGrid.SelectedItem != null)
            {
                dynamic selectedRow = ListInboundCPXDataGrid.SelectedItem;

                ProductNameTextBox.Text = selectedRow.ProductName ?? string.Empty;
                DescriptionTextBox.Text = selectedRow.Description ?? string.Empty;
                QuantityTextBox.Text = selectedRow.Quantity?.ToString() ?? string.Empty;
                UnitPriceTextBox.Text = selectedRow.UnitPrice?.ToString() ?? string.Empty;
                IDParrtTextBox.Text = selectedRow.PartnerId?.ToString() ?? string.Empty;
                IDProductTextBox.Text = selectedRow.ProductId?.ToString() ?? string.Empty;
            }
            else
            {
                ProductNameTextBox.Clear();
                DescriptionTextBox.Clear();
                QuantityTextBox.Clear();
                UnitPriceTextBox.Clear();
                IDParrtTextBox.Clear();
                IDProductTextBox.Clear();
            }
        }

        private void LoadWarehouseZones()
        {
            try
            {
                var zones = _context.WarehouseZones
                    .Select(z => new { ZoneId = (int?)z.ZoneId, z.ZoneName })
                    .ToList();

                zones.Insert(0, new { ZoneId = (int?)null, ZoneName = "Select Zone" });

                ZoneComboBox.ItemsSource = zones;
                ZoneComboBox.DisplayMemberPath = "ZoneName";
                ZoneComboBox.SelectedValuePath = "ZoneId";
                ZoneComboBox.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void UpdateZoneAndStatus(int productID, string orderStatus, int? zoneID)
        {
            try
            {
                var order = _context.Orders.SingleOrDefault(o => o.ProductId == productID);
                if (order != null)
                {
                    order.OrderStatus = orderStatus;
                    order.ZoneId = orderStatus == "Đã Hủy" ? null : zoneID;

                    _context.SaveChanges();
                    MessageBox.Show("Order updated successfully.");
                    LoadData();
                }
                else
                {
                    MessageBox.Show("No order found with the specified ProductID.");
                }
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
                string orderStatus = ((ComboBoxItem)ConfirmComboBox.SelectedItem)?.Content.ToString();
                int? zoneID = ZoneComboBox.SelectedValue as int?;

                if (!string.IsNullOrEmpty(orderStatus))
                {
                    UpdateZoneAndStatus(productID, orderStatus, zoneID);
                }
                else
                {
                    MessageBox.Show("Please select an order status.");
                }
            }
            else
            {
                MessageBox.Show("Invalid ProductID.");
            }
        }
    }
}
