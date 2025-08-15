using project_V3.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace project_V3
{
    /// <summary>
    /// Interaction logic for Keeper.xaml
    /// </summary>
    public partial class Keeper : Window
    {
        private int _keeperId;
        private readonly SwpV12Context _context;

        public Keeper(int keeperId)
        {
            InitializeComponent();
            _keeperId = keeperId;
            _context = new SwpV12Context();

            LoadData();
            ListOutboundCPXDataGrid.SelectionChanged += OutboundDataGrid_SelectionChanged;
        }

        // ------------------ Load Data ------------------
        private void LoadData()
        {
            try
            {
                var zoneIds = GetZoneIdsForKeeper(_keeperId);

                var orders = _context.Orders
                    .Where(o => zoneIds.Contains(o.ZoneId ?? 0)
                                && new[] { "Đã phê duyệt", "Đang xử lý", "Hoàn thành" }.Contains(o.OrderStatus))
                    .Select(o => new
                    {
                        o.OrderId,
                        o.PartnerId,
                        o.ProductId,
                        ProductName = o.Product!.ProductName,
                        Description = o.Product.Description,
                        o.Product.Quantity,
                        o.Product.UnitPrice,
                        o.OrderType,
                        o.OrderStatus,
                        o.CreatedAt,
                        o.UpdatedAt,
                        o.ZoneId
                    })
                    .ToList();

                ListOutboundCPXDataGrid.ItemsSource = orders;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading orders: " + ex.Message);
            }
        }

        // ------------------ Get Zone IDs ------------------
        private List<int> GetZoneIdsForKeeper(int keeperId)
        {
            try
            {
                return _context.WarehouseZones
                               .Where(z => z.KeeperId == keeperId)
                               .Select(z => z.ZoneId)
                               .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lấy Zone IDs: " + ex.Message);
                return new List<int>();
            }
        }

        // ------------------ Selection Changed ------------------
        private void OutboundDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ListOutboundCPXDataGrid.SelectedItem == null || e.AddedItems.Count == 0)
            {
                ClearForm();
                return;
            }

            dynamic selectedRow = ListOutboundCPXDataGrid.SelectedItem;

            ProductNameTextBox.Text = selectedRow.ProductName ?? "";
            DescriptionTextBox.Text = selectedRow.Description ?? "";
            QuantityTextBox.Text = selectedRow.Quantity != null ? selectedRow.Quantity.ToString() : "";
            UnitPriceTextBox.Text = selectedRow.UnitPrice != null ? Convert.ToDecimal(selectedRow.UnitPrice).ToString("C") : "";

            IDParrtTextBox.Text = selectedRow.PartnerId?.ToString() ?? "";
            IDProductTextBox.Text = selectedRow.ProductId?.ToString() ?? "";
            ZoneTextBox.Text = selectedRow.ZoneId?.ToString() ?? "";
            StatusTextBox.Text = selectedRow.OrderStatus ?? "";
            TypeTextBox.Text = selectedRow.OrderType ?? "";
        }

        private void ClearForm()
        {
            ProductNameTextBox.Text = "";
            DescriptionTextBox.Text = "";
            QuantityTextBox.Text = "";
            UnitPriceTextBox.Text = "";
            IDParrtTextBox.Text = "";
            IDProductTextBox.Text = "";
            ZoneTextBox.Text = "";
            StatusTextBox.Text = "";
            TypeTextBox.Text = "";
        }

        // ------------------ Update Order Status ------------------
        private void UpdateOrderStatus(int productId, string newOrderStatus)
        {
            try
            {
                var order = _context.Orders.FirstOrDefault(o => o.ProductId == productId);
                if (order != null)
                {
                    order.OrderStatus = newOrderStatus;
                    _context.SaveChanges();
                    MessageBox.Show("Confirm status updated successfully.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating order status: " + ex.Message);
            }
        }

        // ------------------ Button Events ------------------
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(IDProductTextBox.Text, out int productId))
            {
                string newOrderStatus = ((ComboBoxItem)comboStatus.SelectedItem)?.Content.ToString() ?? "";
                UpdateOrderStatus(productId, newOrderStatus);
                LoadData();
                ClearForm();
            }
            else
            {
                MessageBox.Show("Invalid Product ID.");
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Close();
        }
    }
}
